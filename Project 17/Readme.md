# Projeto 17 — Chamador de Pessoas: guichê, painel de TV e app Android sobre um protocolo UDP congelado

Um chamador para guichês de atendimento: cada guichê cadastra as pessoas que atende (normal ou preferencial), clica no nome e a rede inteira mostra e fala a chamada em um painel de TV. São **três programas Windows (Guichê, Painel e Configuração), um atualizador, um app Android do Guichê e a tela de layout no painel administrativo**, todos conversando por datagramas UDP na rede local. O resultado: **670 testes automatizados em C# e 467 em Java, entrega de chamada confirmada pelo painel, licença por chave assinada com RSA e atualização automática com verificação de SHA-256 e volta à versão anterior se a troca falhar.**

> **O protocolo é contrato.** O player instalado nos terminais lê o mesmo formato `pwd_*` do chamador de senha original e não pode ser atualizado. Tudo que este projeto acrescentou (`pwd_ack`, `pwd_audio`, `pwd_sinal`, `pwd_rotulo`) são comandos que o player simplesmente **ignora sem erro**; o `config.xml` dos guichês também ficou congelado, e as opções novas moram em arquivos ao lado dele.
>
> **UDP perde pacote, então o estado viaja com toda chamada.** Nenhum programa guarda "o que o outro sabe": o Guichê reenvia voz, alerta e rótulo antes de cada chamada, e o Painel confirma o que recebeu. Um painel que reiniciou se corrige sozinho na chamada seguinte.

## O problema

O chamador de senha original só sabia chamar números. O novo precisava chamar **pessoas pelo nome**, em várias telas, sem servidor central, sem fila compartilhada e com três exigências que puxavam em direções opostas:

- **Não sabia se alguém recebeu** — UDP não confirma entrega. O operador clicava, a TV da recepção podia estar desligada ou em outra rede, e nada na tela do guichê dizia isso.
- **Formato dos arquivos e das mensagens era intocável** — o player legado interpreta os datagramas por posição de campo (e o `pwd_reload` tem a ordem dos campos **invertida** em relação ao `pwd_spec`). Qualquer comando novo tinha de ser inofensivo para quem não o conhece.
- **Sem licença não havia como cobrar nem revogar** — o executável é copiado de máquina em máquina. A ativação precisava ser presa ao dispositivo, verificável **sem internet** depois de ativada e impossível de forjar editando um arquivo.
- **Atualizar um programa em uso** — o Windows não deixa trocar um `.exe` aberto, e uma troca interrompida pela metade deixa o guichê sem programa.
- **Duas plataformas, uma regra** — o Android precisava falar o mesmo protocolo byte a byte, sem copiar bugs nem divergir.
- **Aparência da chamada precisava ser decisão do cliente** — cores, fonte e se a chamada **sobrepõe a mídia** da TV ou toca sozinha, escolhidas no painel administrativo e gravadas por layout.

## A solução

| Peça | Onde | O que faz |
|---|---|---|
| **1. `MensagemPwd`** | `Core/Protocolo` | Um único lugar monta e lê todo datagrama: UTF-16 sem BOM, separador `;`, `;` dentro de campo vira espaço, comando desconhecido é ignorado. Os campos são lidos por **índice** (`TentarLer(mensagem, comando, indiceValor, indiceGuiche)`), o que absorve a inversão do `pwd_reload` em uma linha, sem `if` espalhado. |
| **2. Confirmação de entrega** | `ConfirmadorDeEntrega`, `RespondedorDeConfirmacao` | O Painel responde `pwd_ack` ao **IP de origem**, depois de um atraso aleatório de 0 a 150 ms (vários painéis não respondem no mesmo instante). O Guichê espera 1,5 s, reenvia **direto só a quem faltou** (ou por broadcast se ninguém é conhecido) e mostra "Entregue a N Painéis.", "Painel X não confirmou." ou "Nenhum Painel confirmou". O relógio e a espera são injetados, então os testes não dormem. |
| **3. Estado viaja com a chamada** | `ChamadorService` | Antes de cada `pwd_spec` ou `pwd_reload` saem `pwd_rotulo`, `pwd_audio` e `pwd_sinal`. A escolha do operador (voz, alerta, "Guichê/Sala/Mesa") mora em arquivos XML próprios (`audio.xml`, `rotulo.xml`, `paineis.xml`); o `config.xml` congelado não muda. Ausente ou ilegível, vale o padrão. |
| **4. Alerta sonoro gerado em código** | `SinalSonoro`, `ReprodutorDoSinal` | Dois tons (660 Hz e 523,25 Hz, 300 ms cada) montados como WAV **em memória**, sem arquivo de áudio no pacote. `AvisoFalado` numera cada anúncio com `Interlocked`/`Volatile` para descartar a fala velha quando duas chamadas chegam seguidas. |
| **5. Licença por chave** | `ServicoDeLicenca`, `VerificadorRsa`, `FormatoDaLicenca`, `IdentificadorDeMaquinaWindows` | O cliente digita uma chave; o servidor devolve um XML **assinado com RSA** contendo o identificador da máquina. O programa guarda a licença e, a cada abertura, confere a assinatura com a **chave pública embutida**, a máquina e a validade, sem internet. Qualquer exceção na leitura vira `SemLicenca` (falha fechada). |
| **6. Atualização automática** | `ServicoDeAtualizacao`, `MontadorDeAtualizacao`, `Atualizador` | O app lê um manifesto, compara versões, baixa o pacote e **confere o SHA-256 antes de aplicar** (pacote adulterado é descartado). Um `Atualizador.exe` separado espera o processo fechar, troca os arquivos guardando uma cópia de cada um, **restaura o anterior se algo falhar** e reabre o programa. |
| **7. Itens preservados** | `ItensPreservados` | A troca nunca encosta em `config.xml`, `fila.xml`, `guiche.xml`, `audio.xml`, `paineis.xml`, `atualizacao.xml`, `licenca.xml` nem na pasta `historico`. O operador não perde fila, licença nem configuração ao atualizar. |
| **8. App Android** | `Android/` | Mesma arquitetura em Java sem biblioteca de mock: `MontadorPwd` e `LeitorPwd` espelham o `MensagemPwd`, e os testes comparam os **bytes** do datagrama com o que o Windows envia. |
| **9. Layout no painel administrativo** | `ADM2/`, `SQL/` | O campo `SobreporMidia` (chamada a cada sinal sobre a mídia, ou toque individual) atravessa a tela Angular, o DTO, o serviço e a entidade até uma coluna `bit` criada por um script SQL **idempotente** (`COL_LENGTH ... IS NULL`) com `DEFAULT (0)`, sem `UPDATE`, e com script de desfazer. |

### Princípios que guiaram as decisões

- **Contrato congelado, comando novo e ignorável** — nenhuma mudança exigiu atualizar o player. A ordem no fio (rótulo, voz, sinal, chamada) é documentada para quem for implementar o outro lado.
- **Camadas e dublês escritos à mão** — `Core` não faz IO (rede, arquivo e relógio entram por interface); `Infra` implementa; os apps WPF só ligam as peças. Nada de biblioteca de mock: `EnviadorEmMemoria`, `EsperaScriptada` e `DublesDeLicenca` bastam.
- **Falhar fechado** — licença ilegível é "sem licença"; pacote com hash diferente é descartado; troca de arquivos com falha volta ao estado anterior.
- **Opção nova vira dado** — o `Null Object` (`SemRepositorioDeAudio`, `SemRepositorioDeRotulo`...) deixa o `Core` rodar sem o arquivo, sem `if (repositorio != null)` pelo código.
- **Alvo antigo, teste moderno** — `Core` e `Infra` compilam em `net45;net10.0`: os terminais rodam o .NET Framework 4.5 e só os projetos de teste usam o .NET moderno.

## Resultado

| | Antes | Depois |
|---|---|---|
| Saber se a chamada chegou | nada na tela | resultado por painel, com reenvio direcionado a quem faltou |
| Voz, alerta e texto do local | fixos no painel | escolhidos no guichê e enviados a cada chamada |
| Mudar o formato do arquivo/mensagem | exigiria atualizar o player | **zero** mudança no `config.xml` e nos comandos que o player lê |
| Copiar o programa para outra máquina | funcionava | exige chave; licença presa ao dispositivo, assinada e conferida offline |
| Atualização | cópia manual de arquivos | automática, com SHA-256 e volta à versão anterior |
| Perda de fila/configuração ao atualizar | risco | itens preservados por regra testada |
| Plataformas | só Windows | Windows e Android no mesmo protocolo |
| Testes automatizados | — | **670** em C# (Core 448, Infra 179, Atualizador 43) e **467** em Java |

### Como foi provado

- **Bytes do protocolo documentados em teste** (`MensagemPwdBytesDocumentadosTests`): o teste compara o datagrama montado com os bytes exatos descritos no documento do protocolo, então a documentação não envelhece em silêncio. O Android confere o mesmo formato.
- **Rede real**: Guichê com broadcast da placa real e Painel em **outro computador** da mesma rede `/24`; confirmação de entrega testada ponta a ponta em loopback com Guichê e Painel reais.
- **Testes com relógio e espera falsos** (`ConfirmadorDeEntregaTests`): "o painel que faltou recebe reenvio direto", "resposta de outra pessoa ou de outro guichê não conta", "painel não visto além da validade deixa de ser esperado" — sem `Thread.Sleep`.
- **Segurança**: testes de assinatura adulterada, de licença de outra máquina e de licença expirada (`ServicoDeLicencaTests`, `VerificadorRsaTests`).
- **Atualizador**: troca com **arquivo travado** no meio, conferindo que os anteriores são restaurados e os criados removidos; zip inválido deixa a pasta intacta (`TrocaDeArquivosTests`, `FluxoDoAtualizadorTests`).
- **Android**: celular e tablet em emuladores API 21, 28 e 34 (fila, mover mantendo a seleção, remover, limpar, rotação); ativação e atualização no API 34. Os emuladores não recebem UDP do host, então o broadcast em aparelho físico foi deixado como etapa de validação à parte.
- **Painel administrativo**: o campo rodou no ADM em modo de depuração e gravou e leu de volta; o script SQL é idempotente por desenho (`COL_LENGTH`) e tem o desfazer ao lado.

## O que há nesta pasta

Uma seleção do código mais representativo, sem binários, chaves nem arquivos de licença:

```
ChamadorPessoas/
  Core/        protocolo, confirmação, licença, atualização, alerta sonoro (regra, sem IO)
  Infra/       UDP, RSA, SHA-256, cliente HTTP de ativação, montagem da atualização
  Atualizador/ troca de arquivos com volta à versão anterior
  Painel/      fala e reprodução do alerta
  Tests/       xUnit: Core.Tests, Infra.Tests, Atualizador.Tests
  Android/     protocolo, serviço, confirmação, RSA e SHA-256 em Java
ADM2/          DTO, serviço e tela Angular do campo SobreporMidia
SQL/           tabelas de licença e coluna SobreporMidia, com os scripts de desfazer
```

**Stack:** C# · WPF · .NET Framework 4.5 (+ net10.0 nos testes) · UDP · RSA/SHA-256 · XML · xUnit · Java (Android) · Angular · Entity Framework 6 · SQL Server
