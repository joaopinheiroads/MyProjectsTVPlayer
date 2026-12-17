# Projeto 16 — Site de academia: SEO, deploy automático e três modelos de novo layout

Manutenção de um site institucional estático (HTML, CSS e um script PHP de contato) de uma academia de artes marciais: SEO local, redirecionamento permanente para um único endereço, cache que sempre revalida, deploy automático por SFTP a cada push e três propostas de layout publicadas lado a lado para o gestor escolher. O resultado: **o site passou a responder em um endereço só, ganhou página própria para o público infantil, publica sozinho ao fazer push e tem três modelos novos no ar sem tocar na versão em produção.**

> **A troca de layout é só visual.** Formulário, redirecionamento de campanha, tela de carregamento, Google Analytics e metadados de SEO continuam exatamente como estavam. Por isso cada modelo é uma página e uma folha de estilo próprias, com `noindex`, e o `index.html` em produção não muda até alguém aprovar.

## O problema

- **Quatro endereços para o mesmo site** — `http`, `https`, com `www` e sem `www` respondiam, dividindo a indexação do buscador.
- **Deploy manual** — cada ajuste exigia subir arquivo por arquivo para a hospedagem.
- **Segredos no lugar errado** — as credenciais de e-mail do formulário de contato estavam no código.
- **Busca local fraca** — nenhuma página falava do público infantil, e o título não usava o termo que as pessoas pesquisam.
- **Cache que escondia a correção** — o navegador guardava HTML e XML antigos, e um ajuste publicado demorava a aparecer para o visitante.
- **Um botão de campanha que pedia dois cliques** — o redirecionamento sazonal interceptava o primeiro.
- **Decisão de layout sem nada para comparar** — o gestor precisava ver propostas no ar, no celular dele, não em imagem.

## A solução

| Mudança | Onde | O que muda |
|---|---|---|
| **Endereço único** | `.htaccess` | Redirecionamento `301` de `http` e de `www` para `https` sem `www`. Começou como `302` de teste para não gravar um erro permanente no cache do navegador, e só virou `301` depois de conferido. |
| **Deploy por SFTP** | `.github/workflows/deploy.yml` | Push na `main` publica na hospedagem. Gatilho manual com opção de **simular** (`dry-run`) antes de mexer no servidor. Trocou de FTPS para SFTP. |
| **Credenciais fora do código** | `.env` + `.gitignore` | Servidor, usuário e senha de SMTP saíram do script e vão num arquivo ignorado pelo git. Um `.env.example` mostra só os nomes das chaves. |
| **Arquivos sensíveis bloqueados** | `.htaccess` | Acesso web negado ao carregador do `.env`, ao script de diagnóstico e aos backups compactados. |
| **SEO local** | páginas `.html`, `sitemap.xml` | Título e descrição com o termo pesquisado, `ld+json`, `og:` e `canonical`, mais uma página dedicada ao público infantil. |
| **Revalidação de cache** | `.htaccess` | HTML, XML e TXT com `Cache-Control: no-cache`, que obriga a revalidar a cada visita. |
| **Botão de campanha com um clique** | JavaScript da página de campanha | O redirecionamento sazonal roda uma vez por sessão e pula robôs, e o botão responde no primeiro toque. |
| **Três modelos de layout** | `modelos.html` + `modelos-css/` | Cada modelo é uma página e um CSS separados, todos com `noindex` e uma barra "Modelo N de 3" para navegar entre eles. |

### Princípios que guiaram as decisões

- **Reversível primeiro** — redirecionamento nasce `302` e só vira `301` depois de provado; deploy tem simulação.
- **Conteúdo só real** — os modelos usam os horários, o endereço e o telefone que o site já publica. Nada foi inventado para preencher o desenho.
- **Proposta no ar, produção intacta** — modelo novo é arquivo novo; o `index.html` só muda quando o gestor escolher.
- **Segredo nunca no repositório** — nem a credencial, nem o log de produção, nem os backups.

## Os três modelos

| Modelo | Ideia |
|---|---|
| Vermelho e preto | Paleta vermelha e preta |
| Azul | Paleta azul |
| Diagonal | Seções cortadas em diagonal |

Os CSS estão em `modelos-css/`. As páginas HTML ficam fora do repositório porque trazem a marca e os dados de contato do cliente.

## Próximo passo

Esperar o gestor escolher. Ao aplicar o modelo aprovado: trocar só HTML e CSS de layout, manter tudo o que está na nota acima e depois apagar a barra de modelos, a página `modelos.html` e os modelos descartados.

## Stack

HTML5 · CSS3 · JavaScript · PHP (PHPMailer, `.env`) · Apache (`.htaccess`) · GitHub Actions · SFTP · Locaweb
