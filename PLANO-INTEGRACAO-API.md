# Plano: o app puxar os dados da API

Data: 03/12/2026. Situação em 04/12/2026: **implementado em parte** (pedido do responsável).

| Etapa (§7) | Situação |
|---|---|
| 0 Preparação | trabalho já estava commitado; Docker não foi subido |
| 1 CI | workflow reativado, com build Release; **não executado** (nada foi enviado ao GitHub) |
| 2 Acesso | A1 a A5 corrigidos (A5 sem teste automático, fica no App); **A6 e o roteiro na API real pendentes** |
| 3 Base de leitura | feita (`docs/adr/0007`) |
| 4 a 8 Saldo, Estoque, Tesouraria, Folha, Contas a pagar, Fluxo, Início | adaptadores feitos e testados com servidor falso; **números não conferidos contra a web local** |
| 9 Android | APK compila no container (`docker/android/README.md`, 04/12/2026); **nunca executado em aparelho** |
| 10 Demais telas | Carteira, Por obra e Medições a receber com página e adaptador (04/12/2026); falta validar na API local |

As seções 3, 8 e 10 descrevem o estado **anterior** à implementação. Mudança de backend: nenhuma para ler e
gravar; para o pedido de entrar uma vez só (04/12/2026) há uma proposta em `docs/backend-pendencias.md`.

Quem for implementar: leia antes o `AGENTS.md` (vale acima deste plano) e a especificação de cada tela em
`docs/telas/`. Se o código divergir deste plano, siga o código e corrija o plano.

## 1. Resumo

- **Nenhuma mudança de backend é necessária** para ler e gravar. O app usa as mesmas rotas da web.
- Acesso (login, `/eu`, senha, sair), cabeçalhos, cookie e tradução de erros **já estão escritos**, testados
  só contra servidor falso. Nunca rodaram contra a API real.
- As demais leituras e escritas são classes `*NaoIntegrado` que devolvem erro.
- O cache de consultas existe, mas **ninguém o usa para ler**.
- Os dois ambientes diferem para o app praticamente só no endereço (`-p:ApiUrl=`).
- A CI do app está **inteira comentada**.

## 2. Os ambientes

| | Simulado | Desenvolvimento (Docker) | Produção |
|---|---|---|---|
| Como o app escolhe | Debug sem `ApiUrl` | `-p:ApiUrl=http://localhost:8080` (Debug) | `-p:ApiUrl=https://gestao.construtoraalicerce.cloud` |
| Dados | fictícios, em memória | backup real restaurado (foto no tempo) | reais, ao vivo |
| Transporte | nenhum | HTTP, `COOKIE_SEGURO=0` | HTTPS com HSTS |
| Caminho | — | Nginx `:8080` → `api:8110` → SQL Server em container | Nginx → `127.0.0.1:8110` (systemd, 2 workers) → SQL Server na VPS |
| Limite de login | — | só o da API (10/min por IP; bloqueio após 5 erros, 15 min) | também no Nginx (10/min; o `429` vem em HTML) |
| "Atualizar agora" | simulado | registra o pedido, nada executa | executado pelo cron da VPS |
| Escritas de teste | livre | permitido | **proibido** |

### 2.1 Desenvolvimento (`v2-alicerce/compose.yaml`)

Ordem de subida: `db` (SQL Server 2022) → `db-init` (restaura o `.bak` se o banco não existir, cria
`bi_app`, aplica migrações) → `api` (uvicorn com recarga) → `web-build` (compila o front) → `web` (Nginx).

- Só o Nginx (`127.0.0.1:8080`) e o banco (`127.0.0.1:1433`) são publicados. **A API (8110) não é
  acessível de fora**: o app sempre passa pelo Nginx.
- Corpo: 2 MB (12 MB em `/api/fluxo/exportar`); timeout 60 s (120 s na exportação).
- A API recarrega sozinha ao salvar `backend/`.
- O `compose.yaml` monta a cópia de trabalho: **a API local é a da branch que estiver aberta** em
  `v2-alicerce`. Em 03/12/2026 é `arthur`, igual a `origin/master`. Confira antes de comparar números.

```powershell
# em ..\v2-alicerce, com o Docker Desktop aberto
docker compose up -d            # primeira vez: docker compose up -d --build
curl.exe http://localhost:8080/api/saude      # esperado: {"ok":true}
docker compose stop             # ao terminar (a máquina tem pouca memória)

# em ..\v2-gestao-mobile
dotnet build src/Alicerce.Gestao.App -f net11.0-windows10.0.19041.0 -t:Run -p:ApiUrl=http://localhost:8080
```

Acesso por aparelho:

| Onde roda o app | `ApiUrl` | Observação |
|---|---|---|
| Windows | `http://localhost:8080` | |
| Emulador Android | `http://10.0.2.2:8080` | |
| Celular físico por USB | `http://localhost:8080` | com `adb reverse tcp:8080 tcp:8080`; não exige abrir a porta na rede |

`OpcoesDaApi` já aceita HTTP somente para `localhost`, `127.0.0.1` e `10.0.2.2`, e só em Debug.

Regras: não ler nem copiar `.env` e `docker/backups/`; o banco local tem **dados reais** (LGPD), então
nenhuma resposta dele vai para teste, fixture, log, captura ou git. O login usa um usuário existente no
banco restaurado: **o responsável digita a credencial**; o agente não a grava em lugar algum.

### 2.2 Produção (`v2-alicerce/.github/workflows/deploy.yml`)

Push na `master` → Actions compila o front → envia `backend/app`, `backend/scripts`, `db`, `deploy` e
`frontend/dist` por SSH → troca os arquivos → aplica migrações → reinicia o serviço → testa `/api/saude`;
se falhar, restaura o código (não o banco). Docker não vai para a VPS.

Consequências para o app:

1. **O contrato pode mudar a qualquer push**, sem teste de API no pipeline, e o app instalado continua o
   antigo. Os DTOs devem ignorar campos novos e **falhar com erro claro** quando faltar um esperado (§5.3).
2. Não há versão de API nem OpenAPI. A versão mínima do app segue em `docs/backend-pendencias.md`.
3. O app Release não precisa de segredo nenhum: só o endereço público, dado na compilação.
4. Cada login grava sessão e auditoria (IP, `User-Agent`); muitas leituras gravam evento `LEITURA`.
   Validar leitura em produção só com autorização do responsável.

### 2.3 CI do app (`.github/workflows/ci.yml`)

Todas as linhas estão comentadas, então não há verificação automática. O gatilho escrito é `main`, mas o
trabalho acontece em `dev` e a `main` remota só tem o commit inicial. Não foi possível ver o histórico de
execuções (`gh` não está instalado).

Proposta:

- Reativar o workflow com `push` em `dev` e `main`, mais `pull_request`.
- Manter os passos atuais (testes, build Windows, SDK Android, build Android, formatação).
- Acrescentar um build **Release** com `-p:ApiUrl=https://api.invalid`, só para pegar erro de trimming/AOT e
  garantir que o modo simulado fica de fora. Esse artefato não é publicado.
- **A CI não consegue subir o backend real**: o banco depende de um `.bak` com dados reais (as views `dw.*`
  vêm de fora do repositório). Na CI, a integração é coberta por servidor falso e JSON sintético; o teste
  contra a API real é local e manual.
- Entrega (assinatura, Google Play) fica para a Fase 10.

## 3. Estado atual no app

### 3.1 Pronto

| Peça | Arquivo |
|---|---|
| Escolha simulado × API | `App/Composicao/FonteDeDados.cs` |
| Exigência de `ApiUrl` em Release | `Alicerce.Gestao.App.csproj` (`ExigirApiUrl`) |
| Cookie `gestao_sid`, `X-Gestao`, `User-Agent`, sem `Origin`, `401` encerra a sessão | `Infrastructure/Api/SessaoHttpHandler.cs` |
| GET/escrita, descompressão, desserialização fora da UI, sem repetição | `Infrastructure/Api/ClienteApi.cs`, `Autenticacao/RegistroDaApi.cs` |
| `detail` em texto ou lista; 401/403/409/422/423/429 | `Infrastructure/Api/TradutorDeErros.cs` |
| Login, `/eu`, troca de senha, sair | `Infrastructure/Autenticacao/AutenticacaoApi.cs` |
| Token no `SecureStorage` | `App/Plataforma/ArmazenamentoSeguroDeToken.cs` |
| Cache em memória e tabela `DEPENDENCIAS` | `Application/Cache/` |
| Android: `INTERNET`, `allowBackup="false"` | `Platforms/Android/AndroidManifest.xml` |

### 3.2 Lacunas

1. `CacheDeConsultas.BuscarAsync` e `TentarLer` não são chamados fora dos testes; o evento `Invalidado` não
   tem assinante. Só `AposEscrita` está ligado.
2. `InicioViewModel` não herda de `TelaViewModel`: não trata `RespostaAntigaException` e só aceita sucesso
   ou falha total, enquanto a web mostra falha **por consulta**.
3. Autenticação: há situações de sessão ainda não tratadas (§4.2).
4. Não há download de arquivo no `ClienteApi` (necessário só na Fase 8).
5. Sem porta nenhuma: `/api/saude/leitura` (selo "ERP lido"), `/api/saldo/evolucao`, `/api/resultado`,
   `/api/compras/*`, `/api/acompanhamento/relatorio`, `/api/admin*`, `/api/conferencia/*`, `/api/base/*`,
   exportações e `PUT /api/contratos/{id}/aditivos/{aditivo}`.

## 4. Autenticação

A mesma da web: sessão no servidor, identificada pelo cookie `gestao_sid`. Não há JWT, chave de app nem
segredo embutido, e nada muda entre os ambientes além do endereço.

### 4.1 Fluxo

| Momento | Chamada | No app |
|---|---|---|
| Abrir sem token | nenhuma | tela de entrada |
| Abrir com token | `GET /api/auth/eu` | `RestaurarSessao`; falha de rede mantém o token e oferece repetir |
| Entrar | `POST /api/auth/entrar` | o handler tira o token do `Set-Cookie` e grava no `SecureStorage`; a senha não é guardada |
| Senha provisória | `etapa = trocar_senha` → `POST /api/auth/senha` | bloqueia o resto; o servidor derruba as outras sessões |
| Cada requisição | cookie; `X-Gestao: 1` nas escritas | `SessaoHttpHandler`; só envia o token ao endereço da API |
| Validade | 12 h, renovada pelo uso (no máximo a cada 5 min) | o app não calcula expiração |
| `401` fora de `/api/auth/` | | apaga token e cache, volta à entrada |
| Sair | `POST /api/auth/sair` | o aparelho esquece a sessão mesmo se a chamada falhar (no servidor ela dura até vencer) |

Erros do login: `401` credencial, `423` conta bloqueada (5 erros, 15 min), `429` limite por IP (em produção
também no Nginx, com corpo HTML). Senha nova: mínimo 12, com maiúscula, minúscula e número.

Permissões, `superadmin` e `escopo` vêm do servidor, que confere de novo em toda chamada.

### 4.2 Pontos a corrigir ou decidir (achados no código; nenhum reproduzido em execução)

| # | Situação | Proposta |
|---|---|---|
| A1 | O estado do usuário só é lido ao entrar ou abrir o app. A web faz o mesmo ao carregar a página, mas o app pode ficar dias em segundo plano com menu desatualizado | revalidar `/api/auth/eu` ao voltar ao primeiro plano; falha de rede não desloga. Se as permissões mudaram, o menu é remontado: avisar sobre digitação pendente |
| A2 | `403 "Sem permissão"` no meio da sessão (permissões do perfil editadas; trocar o usuário de perfil já derruba as sessões) mostra o erro, mas o menu continua igual | num `403`, revalidar `/eu` uma vez, sem repetir a chamada original |
| A3 | `POST /api/auth/senha` responde `401` tanto para senha atual errada quanto para sessão vencida, e o handler não encerra sessão em `/api/auth/` | depois desse `401`, consultar `/eu`: se também der `401`, voltar à entrada |
| A4 | Um `401` atrasado, de requisição feita com o token anterior, apagaria o token de um login novo | só expirar se o token enviado ainda for o guardado |
| A5 | `ArmazenamentoSeguroDeToken` não trata exceção do `SecureStorage` (pode ocorrer no Android com chave perdida) | tratar como "sem sessão", apagando a entrada, sem registrar o valor |
| A6 | `SecureStorage` no Windows sem empacotamento nunca foi validado com a API | verificar na etapa 2; sem alternativa em texto puro |
| A7 | Conteúdo visível na lista de apps recentes (`AGENTS.md` §10) | `MainActivity` não trata; fazer na etapa 9 |

`403 "Troca de senha pendente"` no meio da sessão é improvável: ao redefinir a senha o servidor apaga as
sessões (chega `401`). A2 cobre o caso residual.

Biometria fica fora desta versão (`AGENTS.md` §16).

## 5. Desenho da integração

### 5.1 Onde fica cada coisa

Nada muda em Domain, nas portas nem nas telas, salvo o indicado em §6. Por área, em
`Infrastructure/<Área>/`:

- `<Nome>Dto.cs` (um tipo por arquivo) com `[JsonPropertyName]` igual à rota;
- `Json<Área>.cs`: `JsonSerializerContext` com source generator;
- `<Nome>Api.cs`: implementa a(s) porta(s), monta o caminho e mapeia DTO → Domain;
- registro no método do grupo já existente (`Api/Grupos/ApiTesouraria.cs` etc.). Saldo, estoque, folha,
  fluxo e painel inicial estão soltos em `RegistroDaApi.cs`: movê-los para grupos;
- apagar a classe `*NaoIntegrado` correspondente e, no fim, `AindaNaoIntegrado`.

### 5.2 Leitura com cache (fazer antes de qualquer tela)

Criar em `ClienteApi` um `LerAsync<TDto>(caminho, tipo, cancelamento)`:

- passa por `cache.BuscarAsync`, com o **caminho completo, com query**, como chave;
- **falha não pode ser guardada**: a origem lança uma exceção interna com a `Falha`, e `LerAsync` a
  converte em `Resultado.Erro`;
- a ida compartilhada não usa o token de quem chamou (o cache já separa a desistência de cada um); o
  limite é o `HttpClient.Timeout`;
- em `RespostaAntigaException` com a mesma sessão (uma escrita invalidou durante o voo), refazer o GET uma
  vez. Sem isso a tela pode ficar vazia, porque `TelaViewModel` engole a exceção e nada dispara nova busca.
  Com troca de sessão, propagar;
- `/api/auth/*` continua em `ObterAsync`, sem cache.

Isso entrega deduplicação (`/api/tesouraria` serve Início e Tesouraria; `/api/painel/contratos` serve
Início, Carteira e Por obra) e descarte de resposta antiga. Os ViewModels já ficam vivos durante a sessão
(`PrincipalViewModel._telas`) e recarregam ao serem ativados, mantendo o dado na tela. Falta só "pintar na
hora o dado que **outra** tela já buscou": ver decisão D2.

### 5.3 Regras de mapeamento

- **Campo faltando não pode virar zero.** Por padrão o `System.Text.Json` preenche o ausente com default, o
  que produz número errado sem aviso. Ligar `RespectRequiredConstructorParameters` e
  `RespectNullableAnnotations` nos contextos (opcional = parâmetro com default).
- `ClienteApi` só captura `JsonException`. Erro de mapeamento (índice de array, data, chave) deve virar a
  mesma falha "resposta inesperada", nunca exceção solta na tela.
- Dinheiro: ler direto como `decimal`, sem passar por `double`. Branco (`null`) é diferente de zero.
- Datas: `yyyy-MM-dd` → `DateOnly`; meses `yyyy-MM` → dia 1.
- Instantes: `salvo_em`, `quando` do histórico e `erp_lido_em` terminam em `Z`; `erp_lido`/`erp_atualizado`
  trazem deslocamento; `robo_visto_em` e `quando` dos eventos do acompanhamento são hora de Fortaleza
  **sem** fuso (`DateTime`).
- Várias respostas usam **arrays posicionais** (tesouraria, folha, fluxo) e o fluxo usa índices para
  `obras`, `grupos` e `subs`. Validar o tamanho de cada linha.
- Nomes de campo não são uniformes: `/api/medicoes/{id}` devolve as colunas do banco em PascalCase
  (`Obra_Id`, `NumeroBM`, `ComposicaoServicos`…); `/api/saldo/evolucao` mistura `Data` e `sc`; a Tesouraria
  usa `Empresa`/`SaldoEmConta` em `contas` e minúsculas no resto.
- Respostas que são **array na raiz**: `/api/saldo/contas`, `/api/saldo/historico`,
  `/api/contratos/centros`, `/api/medicoes/conferencia`, `/api/acompanhamento/recebimentos/{id}` e
  `/notas/{id}`.
- Permissões e `pode_editar` vêm do servidor. Nada de recalcular regra do servidor.

### 5.4 Reaproveitamento

`tests/Alicerce.Gestao.Presentation.Tests/ParidadeDa*Tests.cs` já têm um método `Ler(JsonElement)` que
converte **o formato real da API** em `DadosDaTesouraria`, `DadosDaFolha`, `DadosDasContasAPagar` e
`DadosDoFluxo`, e `tests/Dados/*.json` tem as amostras sintéticas. Usar como referência dos DTOs, mover a
conversão para a Infrastructure e fazer os testes de paridade passarem **pelo mapeador de produção**. Assim
há um só mapeamento, testado contra os números da web.

## 6. Contratos por porta

Telas com página hoje: Saldo, Estoque, Tesouraria, Folha, Contas a pagar, Fluxo de caixa (e as portas do
Início).

### 6.1 Telas com página

| Porta | Rota | Permissão (servidor) | Atenção |
|---|---|---|---|
| `ILeitorDeSaldo.ObterDiaAsync` | `GET /api/saldo?data=` | `saldo` VER | `data` é **obrigatória**; a porta aceita nulo = hoje: calcular com `TimeProvider` + `FusoDaEmpresa` (a resposta não traz `hoje`) |
| `ILeitorDeSaldo.ObterHistoricoAsync` | `GET /api/saldo/historico?dias=30` | `saldo` VER | máximo 300 eventos |
| `IGravadorDeSaldo` | `PUT /api/saldo` | `saldo` LANCAR | chaves `lce lcg uce ucg apb apl sc`; **omitir `observacao`** mantém a gravada; omitir ajuste ativo = remover (403 sem Super Admin; `GravacaoDoDia.Montar` já cuida); resposta `{ok,novas,alteradas}` |
| `ICadastroDeContasBancarias` | `GET`/`POST /api/saldo/contas`, `PUT /api/saldo/contas/{id}` | VER / LANCAR | 409 duplicada; desativar só Super Admin; `POST` devolve só o id e `PUT` só `{ok,alterada}`, mas a porta devolve `ContaCadastrada`: reler a lista |
| `ILeitorDeEstoque` | `GET /api/estoque?mes=yyyy-MM` | `saldo` VER | |
| `IGravadorDeEstoque` | `PUT /api/estoque` | `saldo` LANCAR | `{mes,linhas:[{obra_id,valor,observacao}]}`; ids repetidos = 400; **aqui observação ausente apaga** (diferente do saldo): enviar sempre a atual |
| `ILeitorDaTesouraria` | `GET /api/tesouraria` | `tesouraria` | `titulos` em arrays; `centro_contrato` é objeto |
| `ILeitorDaFolha` | `GET /api/folha` | `folha` | `d13` é objeto ano → `[antes, nov–dez]` |
| `ILeitorDasContasAPagar` | `GET /api/contaspagar` | `contaspagar` | resposta grande (~0,7 MB); conferir desempenho |
| `ILeitorDoFluxoDeCaixa` | `GET /api/fluxo` | `fluxocaixa` | a maior resposta (desde 2025); medir tempo e memória, sobretudo no Android |
| `ILeitorDoPainelInicial` | `GET /api/painel/inicio` + `/api/painel/contratos` + `/api/tesouraria` | ver abaixo | composição, não é uma rota só |

**Painel inicial** (origem: `frontend/src/paginas/Inicio.tsx`):

- Financeiro: de `/api/tesouraria`, **só se o usuário tem `tesouraria`** (posição, falta de caixa, semana e
  meses; usar o cálculo já portado em `Domain/Financeiro/Tesouraria`, conferindo `resumoTesouraria`).
- Contratos: de `/api/painel/contratos` (aceita `carteira`, `porobra` ou `inicio`), com as regras de
  `contratos/modelo.ts` (`ModeloDeContratos`).
- Compras e data de hoje: de `/api/painel/inicio` (exige `inicio`); `compras_atrasados` já vem como texto e
  `compras_erro` sinaliza falha só de Compras.
- Cada parte falha sozinha: ajustar `PainelInicial` e `InicioViewModel` para parte ausente ou com erro.
- `faturamento_ano`, `saldo_ultimo`, `conferencia` e `obras_sem_centro` alimentam o cabeçalho e "Lançar
  dados", que ainda não existem no app.

### 6.2 Portas com camadas internas, sem página (integrar junto com cada tela)

| Porta | Rota |
|---|---|
| `ILeitorDoPainelDeContratos` | `GET /api/painel/contratos` |
| `ILeitorDoAcompanhamento` | `GET /api/acompanhamento` |
| `ILeitorDeDocumentosDaMedicao` | `GET /api/acompanhamento/recebimentos/{id}`, `/notas/{id}` (`areceber` ou `porobra`) |
| `ILeitorDaAtualizacaoDoErp` / `IPedidoDeAtualizacaoDoErp` | `GET` / `POST /api/atualizacao` (corpo `{}`; pedir só ADMIN) |
| `ILeitorDeApoioDeMedicoes` | `GET /api/medicoes/apoio` (`medicoes` ou `obras`) |
| `ILeitorDeMedicoes` | `GET /api/medicoes`, `/api/medicoes/{id}` |
| `ICalculadoraDeRetencao` | `POST /api/medicoes/calcular` (não invalida cache) |
| `IGravadorDeMedicao` | `POST /api/medicoes`, `PUT /api/medicoes/{id}` (409 = BM repetido) |
| `IIgnoradorDeObraDoRobo` | `POST /api/medicoes/robo-obra/{codigo}/ignorar` |
| `IConferenciaDaMigracao` | `GET /api/medicoes/conferencia`, `POST /api/medicoes/conferencia/{id}` |
| `IGravadorDeObra` | `POST /api/medicoes/obras`, `PUT /api/medicoes/obras/{id}` |
| `ILeitorDeCentrosDeCusto` | `GET /api/contratos/centros` (exige **LANCAR** em `contratos` ou `obras`) |
| `ILeitorDeContratos` | `GET /api/contratos`, `/api/contratos/{id}` |
| `IGravadorDeContrato` | `POST /api/contratos`, `PUT /api/contratos/{id}` (campos em `DadosContrato`, `rotas/contratos.py`) |
| `IGravadorDeAditivo` | `POST /api/contratos/{id}/aditivos`, `POST .../aditivos/{aditivo}/remover` |
| `IGravadorDeVinculos` | `PUT /api/contratos/{id}/centros` (`{sks}`), `/cidades` (`{cidades}`): sempre a lista completa |

`ILeitorDoMapaDoCeara` é embutido no app e não muda.

Atenção: gravar obra pode vincular centro ao contrato, mas `DEPENDENCIAS` de `/api/medicoes` não invalida
`/api/contratos`. Manter igual à web.

## 7. Etapas de implementação

Uma etapa por vez, na branch `dev`. Cada uma termina com testes, build, formatação e conferência de
números.

| # | Etapa | Entrega | Pronto quando |
|---|---|---|---|
| 0 | Preparação | trabalho pendente em `dev` commitado (**a pedido do responsável**; há muitos arquivos modificados e novos, não descartar nada); Docker no ar | `/api/saude` responde |
| 1 | CI | workflow reativado (§2.3) | verde no GitHub |
| 2 | Validar o acesso na API real | login, restaurar, trocar senha, sair, erro de senha, bloqueio; corrigir A1 a A6 (§4.2), cada um começando por um teste que falha | roteiro de `docs/telas/acesso.md` cumprido e atualizado |
| 3 | Base de leitura | `LerAsync`, opções de JSON, falha de mapeamento (§5.2, §5.3) | testes com servidor falso: dedup, falha não guardada, invalidação em voo, campo ausente |
| 4 | Saldo bancário | leitura, gravação, contas, histórico | gravar no app aparece na web local e vice-versa; invalidação observada |
| 5 | Estoque | leitura e gravação | idem, incluindo observação preservada e escopo `LISTA` |
| 6 | Tesouraria | mapeador a partir de §5.4 | números iguais aos da web local, mesmo usuário e dia |
| 7 | Folha, Contas a pagar, Fluxo | uma por vez | idem; tempo de carga anotado |
| 8 | Início | composição e falha parcial | portas iguais às da web; perfis sem cada permissão |
| 9 | Android | exige Android SDK e JDK (**pedir autorização**) | itens de `docs/android-pendencias.md`; HTTP em `10.0.2.2` com `SocketsHttpHandler`; HTTPS em Release |
| 10 | Demais telas | cada adaptador de §6.2 junto com a página | conforme o roteiro do `AGENTS.md` |

Documentação a atualizar no caminho: `AGENTS.md` (roteiro), `docs/telas/*.md`, `docs/adr/0005` (nota de que
a API passa a ser atendida), um ADR novo para a leitura com cache, `docs/android-pendencias.md`.

### Testes obrigatórios por adaptador

- Servidor falso: caminho, query, método, corpo enviado e cabeçalhos.
- JSON **sintético** no formato da rota, incluindo nulos, lista vazia, campo ausente e campo a mais.
- `401`, `403`, falha de rede; nas escritas, `400`/`409`/`422` com a mensagem do servidor.
- Liskov: o adaptador da API e o simulado respondem igual a vazio, erro e cancelamento.
- Conferir que cada permissão e rota citada aqui bate com o `exigir(...)` atual.

### Conferência de números

Mesmo banco local, mesmo usuário, web (`http://localhost:8080`) ao lado do app. Comparar totais, cartões,
gráficos e pelo menos uma lista detalhada. Registrar só "confere / não confere" e a regra envolvida, sem
valores reais.

## 8. Riscos

| Risco | Mitigação |
|---|---|
| Push no backend quebra o app instalado | DTO estrito no obrigatório, tolerante a novidade; erro claro; avaliar versão mínima |
| Número errado silencioso no mapeamento | §5.3 e paridade pelo mapeador real |
| Respostas grandes em aparelho fraco | desserializar fora da UI, medir na etapa 7, `CollectionView` |
| Vazamento de dado real do banco local | só amostras sintéticas no repositório; sem log de corpo |
| Backup local antigo faz "hoje" parecer vazio | lançar um dia pela web local ou renovar o backup (responsável) |

## 9. Decisões para o responsável

| # | Pergunta | Recomendação |
|---|---|---|
| D1 | O `AGENTS.md` pede tudo no Windows sem API antes de integrar. Integrar agora as telas que já têm página? | sim, e registrar a mudança de ordem no `AGENTS.md` |
| D2 | Pintar na hora o dado que outra tela já buscou (como a web) exige uma consulta síncrona ao guardado nas portas de leitura. Fazer agora? | depois da etapa 8, se a espera incomodar; até lá o §6.4 do `AGENTS.md` fica cumprido em parte |
| D3 | CI em `dev` e `main`? | sim |
| D4 | Autoriza instalar Android SDK e JDK na etapa 9? | autorizar quando chegar lá |
| D5 | Validar leitura contra produção antes de publicar? | só leitura, com usuário próprio, no fim e com autorização expressa |
| D6 | Quem fornece o usuário do banco local, e há perfis variados (sem `tesouraria`, escopo `LISTA`, não Super Admin)? | criar usuários de teste só no ambiente local |

## 10. O que foi e o que não foi verificado

- **Lido:** `compose.yaml`, `docker/`, `deploy/` (Nginx e serviço), os dois workflows, autenticação e
  configuração do backend, o cliente `api.ts`, a camada HTTP/cache do app e as rotas de tesouraria, saldo,
  estoque, folha, fluxo, contas a pagar, painel, acompanhamento, atualização, medições e contratos (parte
  delas por trechos).
- **Não executado:** o Docker Desktop estava desligado, então nenhuma chamada foi feita à API; não rodei
  build nem testes; não vi execuções no GitHub Actions; não li `.env` nem backups.
- **Não conferido em detalhe:** `resultado`, `compras`, `admin`, `filtros`, `conferencia`, `basedados`,
  relatório de medições; a
  correspondência campo a campo dos modelos de §6.2; se a tela de saldo deve exibir a `observacao` por
  conta, que a API devolve e `ContaDoDia` não tem.
