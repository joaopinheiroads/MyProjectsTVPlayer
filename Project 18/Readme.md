# Projeto 18 — Árvore Notícias/RSS no Adm: agrupar as fontes sem recompilar o painel

Reorganização da árvore de mídias do painel legado (ASP.NET Web Forms) para que **UOL, CNN, Metrópoles, IG, Jovem Pan e Canaltech apareçam agrupados numa única pasta "Notícias/RSS"**, feita quase toda por `ALTER` de stored procedures com travas e rollback. No caminho, um erro de banco que derrubava a abertura de qualquer programação foi rastreado até a causa: **um ID de pasta com 12 caracteres estourando uma coluna fixa**.

> **A árvore do painel não é código, é o resultado de procedures.** Cada nó (pasta ou item) é uma linha devolvida por uma `SELECT ... UNION ALL`: `ID`, `ParentID`, `Nome`, `Tipo`, `Icone`. Mudar a árvore é mudar a consulta — por isso o trabalho cabe em scripts SQL, e cada passo ganha um rollback.
>
> **Continua o Projeto 12**, que já tinha levado o Canaltech para a árvore sem recompilar a DLL. Aqui a mesma técnica (`OBJECT_DEFINITION` + `REPLACE`) é aplicada em escala, e só a última peça — o ícone do tipo novo — precisou de uma linha de C#.

## O problema

As fontes de notícia estavam espalhadas: o UOL tinha pasta, o resto ficava solto em "RSS Padrão" ou misturado na pasta de plugins. Entraram 27 itens novos (CNN e Metrópoles) que ainda não podiam ser vistos por todos, porque o player instalado nos terminais **ainda não reconhecia os IDs novos**.

- **Exposição controlada** — os itens novos só podiam aparecer para o usuário administrador, até o player novo chegar. A trava tinha de ficar dentro da procedure, não na tela.
- **Pastas novas quebravam tudo** — ao criar a pasta `F_Metropoles`, **toda** programação passou a dar *Server Error* ao abrir. Sem detalhe na tela (`customErrors` ligado), com três hipóteses erradas testadas antes da certa.
- **Item salvo que sumia** — o item do tipo novo era gravado, mas ao reabrir a programação **não voltava**: a procedure de leitura não conhecia o tipo.
- **Tipo gravado errado** — mesmo com `Tipo = 27` na árvore, o banco gravava `1`. O painel não usa a coluna `Tipo`; usa outra coisa.
- **Ícone em branco** — o getter de ícone devolvia vazio para o tipo desconhecido, sem erro nenhum.
- **Fontes em três lugares** — UOL e IG eram pastas da procedure de RSS; Jovem Pan e Canaltech eram plugins na procedure de plugins; os nomes das categorias vinham sem a marca ("Esportes", "Notícias"), indistinguíveis dentro de uma pasta única.

## A solução

| Correção | Onde | O que muda |
|---|---|---|
| **1. Liberar só para o administrador** | `SPGetProgramacaoRSSFolder` (02) | O filtro `VideoID NOT BETWEEN ... OR @usuarioID = @ADMINISTRADOR` esconde os 27 itens de quem não é administrador. Trocar a liberação depois é tirar uma linha. |
| **2. Pasta sem `FROM`** | `SPGetProgramacaoRSSFolder` (03) | Uma pasta é só um `SELECT` de constantes com `WHERE @usuarioID = @ADMINISTRADOR`. Sem tabela, sem JOIN: pasta nova não depende de cadastro. O `ParentID` dos itens passa a ser decidido por um `CASE` sobre a faixa de `VideoID`. |
| **3. ID de pasta curto** | `SPGetProgramacaoRSSFolder` (03) | `F_Metropoles` (12 caracteres) virou `F_Metro`. Os IDs das pastas passam por uma coluna de tamanho fixo (cerca de 9 caracteres); o nome na tela pode ser longo, o **ID não**. |
| **4. Prefixo do ID = `TipoMidiaID`** | `SPGetProgramacaoRSSFolder` (04) | O painel grava como `TipoMidiaID` o **prefixo do ID do nó** (`1_`, `8_`, `18_`...), não a coluna `Tipo`. Os itens novos passaram a ter ID `27_<VideoID>`. |
| **5. Bloco do tipo 27 na leitura** | `SPSelectProgramacaoVideosByProgramacaoID` (05) | A procedure devolve um bloco `SELECT` por `TipoMidiaID`; o 27 não tinha. O script injeta um `UNION ALL` antes do `ORDER BY Ordem`. Travas: o texto-âncora tem de aparecer **exatamente uma vez** e o bloco não pode já existir. |
| **6. Ícone do tipo 27** | `cVideoProg.Icone` (C#) | `case 27:` junto do 2 e do 5 no `switch`. É a única mudança fora do banco: **uma linha**, commit isolado. |
| **7. Agrupar IG, Jovem Pan e Canaltech** | `SPGetProgramacaoRSSFolder` (06), `SPGetProgramacaoPluginFolder` (08, 09) | IG vira pasta; Jovem Pan e Canaltech trocam `'F_1678'` (Plugins) por `'F_1700'` com um `CASE ... ID IN (14, 18)` — a lista cresce como **dado**, não como `if` novo. |
| **8. Nome com a marca** | `SPGetProgramacaoPluginFolder` (10) | `CASE WHEN Nome LIKE 'Canaltech%' THEN Nome ELSE 'Canaltech ' + Nome END`. É idempotente: rodar duas vezes não duplica o prefixo. |
| **9. Renomear a pasta** | `RepositorioFileSystem` (07) | `UPDATE` dentro de transação com `@@ROWCOUNT <> 1` → `ROLLBACK` + `THROW`. |

### O padrão dos scripts de `ALTER` por substituição

Quando a procedure é grande e só uma linha muda, o script **não reescreve a procedure inteira**: ele lê o texto vivo, troca o trecho e recompila.

1. `OBJECT_DEFINITION(OBJECT_ID(...))` lê o texto que **está em produção**, não o do kit.
2. Conta as ocorrências da âncora com `(LEN(@def) - LEN(REPLACE(@def, @ancora, ''))) / LEN(@ancora)`.
3. Se não for **exatamente 1**, `THROW` e nada é alterado.
4. `REPLACE` ou `STUFF` troca o trecho; `STUFF(@def, 1, CHARINDEX('PROCEDURE', @def) - 1, 'ALTER ')` transforma o `CREATE` em `ALTER`.
5. `sp_executesql` aplica; um `SELECT` final confere se o texto novo está lá.

Cada script tem um par `b` que faz o caminho inverso com a mesma trava.

### Princípios que guiaram as decisões

- **O texto vivo manda, não o arquivo.** O script de uma procedure reescrita à mão ficou defasado em relação à produção (o IG já estava restrito lá e não no kit). A base de qualquer `ALTER` é `OBJECT_DEFINITION`.
- **Uma mudança por vez, com rollback pronto.** Depois do incidente, cada correção foi aplicada e conferida sozinha, nunca em lote.
- **Medir a hipótese, não acreditar nela.** Nome da pasta, tipo 27, Jovem Pan: todas pareciam culpadas e nenhuma era. A causa saiu do **log de eventos do Windows**.
- **Fechar na trava, falhar alto.** `THROW` com número de erro por script: se o texto da procedure não é o esperado, nada muda.
- **Mudar o mínimo no C#.** O painel roda uma DLL compilada; a mudança de código foi de uma linha, e a DLL só foi trocada depois de conferir o `MD5` do arquivo no `bin`.

## Resultado

| | Antes | Depois |
|---|---|---|
| Fontes de notícia na árvore | UOL em pasta, o resto solto ou em Plugins | **uma pasta "Notícias/RSS"** com UOL, CNN, Metrópoles, IG, Jovem Pan e Canaltech |
| Itens CNN/Metrópoles | invisíveis | 27 itens em duas pastas, **só para o administrador** |
| Abrir qualquer programação | `Server Error` após criar `F_Metropoles` | abre normalmente com `F_Metro` |
| Item do tipo novo ao reabrir | sumia | volta, lido pelo bloco do 27 |
| `TipoMidiaID` gravado | `1` (errado) | `27`, via prefixo do ID |
| Ícone do tipo 27 | vazio | RSS, com `case 27` |
| Nome das categorias na pasta | "Esportes", "Notícias" | "Jovem Pan Esportes", "Canaltech Notícias" |
| Recompilação do painel para agrupar | — | **nenhuma** (só uma linha de C# para o ícone) |
| Rollback | — | um script por passo, com a mesma trava |

### Como foi provado

- **Matriz de visibilidade:** `EXEC` da procedure como administrador e como usuário comum. O administrador vê as pastas novas, o comum só as antigas.
- **Bissecção do erro:** quatro reversões individuais (nome, Jovem Pan, agrupamento sem tipo 27, agrupamento com tipo 27) até achar o único que reabria. Em seguida o **log de eventos do Windows** mostrou `SqlException: String or binary data would be truncated` — e o ID de 12 caracteres.
- **Gravação:** depois do prefixo `27_`, a linha de `ProgramacaoVideos` saiu com `TipoMidiaID = 27`; antes saía com `1`, mesmo com `Tipo = 27` na árvore.
- **Reabertura:** com o script 05 aplicado, o item do tipo 27 reapareceu na programação salva.
- **Ícone:** conferido o `MD5` da DLL no `bin` do site (a primeira troca falhou porque a DLL foi para a raiz, não para `bin\`) e o item novo apareceu com o ícone de RSS na tela.
- **Antes de compilar:** `svn update` obrigatório — o servidor roda uma DLL compilada fora, e um build sobre cópia desatualizada desfaria a revisão de outra pessoa.

### Pendente

O player instalado ainda não reconhece os IDs do tipo 27 e mostraria região preta num terminal real; por isso os itens seguem restritos. Para liberar a todos, basta remover a condição `OR @usuarioID = @ADMINISTRADOR` do filtro e das pastas — o desenho já prevê isso.
