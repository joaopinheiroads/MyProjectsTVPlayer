# Projeto 19 — Conversor de Mídia: presets 4K e atualização que chega na primeira abertura

Manutenção do aplicativo desktop que converte vídeos para o formato certo de cada tela (WinForms em .NET Framework 4.8, com ffmpeg, ffprobe e HandBrake por trás). O resultado: **o 4K horizontal e vertical virou item de lista em vez de digitação de pixels, a tela "Sobre" passou a mostrar a versão que o ClickOnce realmente instalou, e a versão nova passou a rodar já na abertura em que é baixada.**

> **O tema comum é o número que diverge.** A versão exibida na tela, a versão que o ClickOnce compara, o nome da pasta publicada e a versão escrita dentro do manifesto são quatro números mantidos à mão — e em quatro situações diferentes eles discordaram, sem nenhum erro na tela.
>
> **O instalador é contrato.** O ClickOnce só atualiza para uma versão **maior** e não existe "voltar para a anterior". Um erro de publicação não se desfaz: corrige-se publicando um número novo. Por isso, antes de subir qualquer pasta, a versão é conferida **dentro** do arquivo `.application`, não no nome da pasta.

## O problema

O Conversor é distribuído por ClickOnce: o servidor guarda um arquivo `.application` na raiz e uma pasta por versão. Quatro defeitos tinham a mesma natureza — **dois lugares guardavam a mesma informação**:

- **Resolução digitada à mão** — para uma tela 4K, o usuário escolhia "Customizado" e digitava `3840` e `2160` (ou o inverso, na vertical). Sem teto, digitar um valor absurdo mandava o HandBrake tentar um vídeo impossível.
- **Versão errada na tela "Sobre"** — a versão 1.0.1.28 foi publicada e a tela mostrou 1.0.1.27. O ClickOnce estava certo; a tela lia o `FileVersion` do `AssemblyInfo.cs`, outro número, atualizado à mão e esquecido.
- **Versão nova só na abertura seguinte** — o `UpdateMode` era `Background`: o aplicativo abria na versão velha, baixava a nova em segundo plano e só a rodava na vez seguinte. O usuário via a versão antiga, fechava e abria de novo para pegar a atual.
- **`ffprobe.exe` fora da pasta de saída** — o `.csproj` listava o arquivo como `Content`, mas sem `CopyToOutputDirectory`. Listar não é copiar: o build passava, o programa abria, e a leitura dos metadados do vídeo falharia na primeira conversão.
- **Publicações com a versão errada por dentro** — as pastas `_31` e `_32` foram geradas com versão 30 e 32 dentro dos manifestos, e uma "30" saiu com o `.exe` idêntico ao da 29 (mesmo MD5) porque o Visual Studio não recompilou.

## A solução

| Correção | Onde | O que muda |
|---|---|---|
| **1. `PresetResolucao`** | `Resolucao/PresetResolucao.cs` | Lista imutável (`IReadOnlyList`) de presets: HD, FHD e **4K**, cada um em horizontal e vertical. O nome, a largura e a altura moram no mesmo objeto; `Vertical` é calculado (`Altura > Largura`), não digitado. Preset novo entra como **dado** na lista (OCP), sem `switch` na tela. |
| **2. `LimitesResolucao`** | `Resolucao/LimitesResolucao.cs` | `MAXIMO_CUSTOMIZADO_POR_LADO = 6000`. Um único `const` nomeado, usado na validação da largura e da altura e na mensagem ao usuário. |
| **3. Tela "Sobre"** | `FrmSobre.cs` | `ObterVersaoInstalada()` pergunta ao ClickOnce primeiro (`ApplicationDeployment.IsNetworkDeployed` e `CurrentDeployment.CurrentVersion`) e só cai no `FileVersion` do `.exe` fora do ClickOnce, como rodando pelo Visual Studio. Fonte única: o número exibido é o mesmo que decide a atualização. |
| **4. `UpdateMode` Foreground** | `Publicacao/TrechoDoCsproj.xml` | `Background` virou `Foreground`: o `.application` passa a sair com `beforeApplicationStartup`, e a atualização acontece **antes** de o aplicativo abrir. |
| **5. `ffprobe.exe` copiado** | `Publicacao/TrechoDoCsproj.xml` | `<Content Include="ffprobe.exe">` ganhou o metadado `CopyToOutputDirectory=Always`, igual ao `ffmpeg.exe` e ao `handbrake.exe`. |
| **6. Roteiro de publicação** | este README | Limpar, recompilar em Release, apagar a pasta de saída, conferir a versão dentro do `.application` e do `.exe.manifest` e o MD5 do `.exe.deploy` contra o anterior; subir a pasta `_N` **antes** do `.application`. |

### As seis linhas que o Visual Studio reescreve

Ao abrir ou publicar, o Visual Studio regrava no `.csproj` seis propriedades que **não** devem entrar no commit:

| Propriedade | Vira | Por que não commitar |
|---|---|---|
| `PublishUrl` | pasta local da máquina de quem publicou | caminho pessoal |
| `ProductName` do .NET 4.8 | "x86 and x64" vira "x86 e x64" | só muda o idioma da máquina |
| `IsWebBootstrapper` | `true` vira `false` | muda o tipo de instalação |
| `InstallFrom` | `Web` vira `Disk` | idem |
| `InstallUrl` | some | é gravado no `.application` e não pode mudar |
| `CreateWebPageOnPublish` | some | idem |

A rotina é `svn diff` antes de cada commit e reverter essas seis, mantendo só `ApplicationRevision` e `ApplicationVersion`. Se só elas mudaram, `svn revert` resolve.

### Princípios que guiaram as decisões

- **Uma fonte para cada informação** — a versão exibida é a versão que o ClickOnce compara; a alternativa de manter o `AssemblyInfo.cs` em dia à mão foi descartada porque o esquecimento era exatamente o defeito.
- **Dado, não código** — preset de resolução é item de lista; o teto é constante nomeada. Nenhum `if` por tamanho de tela.
- **Proteger a chamada que só existe em um ambiente** — `ApplicationDeployment.CurrentDeployment` lança `InvalidDeploymentException` fora do ClickOnce; o `if (IsNetworkDeployed)` é o que impede a tela quebrar ao rodar pelo Visual Studio.
- **Não confiar no nome** — o nome da pasta publicada não prova nada; o que vale é o número dentro do manifesto e o MD5 do executável.
- **Erro de publicação não volta** — corrige-se com número novo, nunca com a tentativa de reaproveitar um já publicado.

## Resultado

| | Antes | Depois |
|---|---|---|
| Resolução 4K | "Customizado" e digitar `3840x2160` | dois itens: **4K Horizontal** e **4K Vertical** |
| Teto do Customizado | nenhum | 6000 por lado, com aviso |
| Versão na tela "Sobre" | `1.0.1.27` (publicado 28) | a do ClickOnce, igual à que decide a atualização |
| Versão nova chega | na abertura **seguinte** | na própria abertura (a partir da publicação com `Foreground`) |
| `ffprobe.exe` na pasta de saída | ausente | copiado em todo build |
| Publicações 31 e 32 | versão errada por dentro | descartadas; a **1.0.1.33** no ar, conferida |
| Commit do `.csproj` | arrastava as seis linhas do Visual Studio | só `ApplicationVersion` e `ApplicationRevision` |

### Como foi provado

- **Build Release** com o MSBuild do Visual Studio: 0 erros, depois de cada mudança.
- **Atualização:** a máquina na 29 (instalada ainda com `Background`) abriu duas vezes e chegou na 30 — esperado, porque a regra de atualização é a da versão **instalada**, não a da nova. Da 30 em diante a atualização ocorre antes de abrir; a publicação seguinte, **1.0.1.33**, foi testada e funcionou.
- **Conferência das pastas publicadas:** mesma lista de arquivos da versão anterior (com o `ffprobe.exe.deploy` a partir da 30), `version` igual dentro do `.application` e do `.exe.manifest`, MD5 do `.exe.deploy` diferente do anterior. Foi essa conferência que pegou as pastas `_31` e `_32`, que ninguém havia baixado.
- **Tela "Sobre":** o `if` de `IsNetworkDeployed` foi pensado para o ClickOnce; rodando pelo Visual Studio cai no `FileVersion`, e a instalação real foi conferida contra a versão publicada.
- **Revisão no SVN:** as mudanças de código e a de versão foram em commits separados, sem arquivos `.user` e sem as seis linhas do Visual Studio.

## O que há nesta pasta

```
ConversorDeMidia/
  Conversor/        ffmpeg, ffprobe e HandBrake atrás de uma interface (IConverterInterface)
  Resolucao/        PresetResolucao e LimitesResolucao
  FrmSobre.cs       a tela que lê a versão do ClickOnce
  Publicacao/       trecho do .csproj com UpdateMode, versão e Content do ffprobe
```

Binários (ffmpeg, ffprobe, HandBrake), imagens, ícones, formulário de login e configuração do servidor de publicação **não** foram copiados.
