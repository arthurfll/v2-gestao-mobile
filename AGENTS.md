# AGENTS.md — Alicerce Gestão Mobile

Guia obrigatório para qualquer agente (ou pessoa) que trabalhe neste repositório. Leia inteiro antes
de alterar código. Se uma tarefa exigir contrariar uma regra daqui, pare e pergunte ao responsável.

## 1. O produto

Aplicativo nativo para **Android e iOS**, em **.NET MAUI**, que entrega no celular a mesma gestão da
interface web **Alicerce Gestão** (`gestao.construtoraalicerce.cloud`): financeiro, contratos, compras,
lançamentos, administração e conferência de dados de uma construtora.

- O app é um **novo cliente da API existente**. Backend (FastAPI), banco (SQL Server) e pipeline do ERP
  continuam como estão. O app nunca acessa o banco diretamente.
- A web é a **referência funcional**: mesmos números, mesmas regras, mesmas permissões. O desenho das
  telas é adaptado ao celular, não copiado pixel a pixel.
- A interface é em **português do Brasil**.
- **Nesta primeira fase o app é somente leitura** (pedido do responsável, 04/12/2026; `docs/adr/0008`).

### Plataformas na fase atual

| Plataforma | Situação | Uso |
|---|---|---|
| Windows | ativa | **somente desenvolvimento e teste** nas primeiras fases; não é produto |
| Android | ativa | produto desta etapa; passa a ser testada depois das primeiras fases |
| iOS | **adiada** | objetivo do produto; não compilar, testar nem publicar por enquanto |

Adiar o iOS não autoriza escrever código preso a Android ou Windows: o específico de plataforma fica em
adaptadores e em `Platforms/`, para que o iOS entre depois sem reescrita.

## 2. Projeto de referência: `../v2-alicerce`

Caminho: `C:\Users\arthu\Projetos\v2-alicerce`.

| Preciso saber… | Onde olhar |
|---|---|
| Menu, rotas e permissões por tela | `frontend/src/App.tsx` |
| Chamadas HTTP, cache e invalidação | `frontend/src/api.ts` |
| Sessão e níveis de acesso | `frontend/src/sessao.tsx` |
| Formatação de moeda, número e data | `frontend/src/formato.ts` |
| Cores e componentes visuais | `frontend/src/estilo.css` e os `.css` de cada tela |
| Telas e regras calculadas no cliente | `frontend/src/paginas/**` |
| Geração de PDF | `frontend/src/paginas/relatorio/` e os `relatorio*.ts` |
| Contrato da API | `backend/app/rotas/*.py` |
| Autenticação e permissões | `backend/app/seguranca.py`, `backend/app/rotas/auth.py` |
| Fuso horário | `backend/app/tempo.py` |
| Ambiente local com Docker | `docker/README.md`, `compose.yaml` |
| Casos de teste reaproveitáveis | `frontend/testes/`, `backend/testes/` |

Regras sobre esse projeto:

- **Somente leitura.** Não edite, não faça commit, não faça push. Um push na `master` publica direto em
  produção.
- Se o app precisar de mudança no backend, descreva-a em `docs/backend-pendencias.md` e peça aprovação.
- **Não leia nem copie** `.env`, arquivos em `docker/backups/` ou qualquer dado real.
- O código é a fonte da verdade. Se este documento divergir dele, siga o código e corrija este documento.
- A API não publica OpenAPI (`openapi_url=None`). Os contratos são tirados das rotas, uma a uma.

## 3. Stack e decisões

| Item | Decisão |
|---|---|
| Plataforma | .NET 11 / .NET MAUI (`net11.0-android`, `net11.0-windows10.0.19041.0`). `net11.0-ios` só quando o iOS for retomado |
| Mínimos | Android 7.0 (API 24); Windows 10 build 19041. Confirmar nas notas da versão GA na Fase 0 |
| UI | XAML nativo + MVVM. **Sem WebView, sem Blazor Hybrid** para reproduzir telas da web |
| MVVM | `CommunityToolkit.Mvvm` |
| Utilitários de UI | `CommunityToolkit.Maui` |
| Navegação | Própria (`PrincipalPage` + `PrincipalViewModel`), sem Shell (`docs/adr/0006`); troca de raiz atrás de `INavegacao` |
| HTTP e JSON | `HttpClientFactory` + `System.Text.Json` com source generators |
| Injeção de dependência | `Microsoft.Extensions.DependencyInjection` |
| Gráficos | Definir na Fase 0 (ADR): `GraphicsView`/`IDrawable` próprio ou biblioteca de licença livre |
| Testes | xUnit; testes de arquitetura com NetArchTest ou ArchUnitNET |

- Versões de pacotes centralizadas em `Directory.Packages.props`.
- `Nullable` ligado e avisos tratados como erro em `Directory.Build.props`.
- Código deve ser compatível com trimming/AOT: sem reflexão dinâmica, com bindings compilados
  (`x:DataType`) em todas as páginas e templates.
- Pacote novo só com licença compatível com uso comercial, manutenção ativa e justificativa no PR.
  Biblioteca paga ou de licença condicional exige aprovação.

## 4. Arquitetura

Camadas com dependências apontando para dentro:

```
v2-gestao-mobile/
├── Alicerce.Gestao.slnx
├── Directory.Build.props / Directory.Packages.props / global.json
├── src/
│   ├── Alicerce.Gestao.Domain/          # entidades, value objects, regras puras
│   ├── Alicerce.Gestao.Application/     # casos de uso e portas (interfaces)
│   ├── Alicerce.Gestao.Infrastructure/  # API, DTOs, cache, exportações, PDF
│   ├── Alicerce.Gestao.Presentation/    # ViewModels e estado de tela
│   └── Alicerce.Gestao.App/             # MAUI: Views, estilos, Platforms/, composição
├── tests/
│   ├── Alicerce.Gestao.Domain.Tests/
│   ├── Alicerce.Gestao.Application.Tests/
│   ├── Alicerce.Gestao.Infrastructure.Tests/
│   ├── Alicerce.Gestao.Presentation.Tests/
│   └── Alicerce.Gestao.Architecture.Tests/
└── docs/
    ├── adr/                             # uma decisão por arquivo
    ├── telas/                           # especificação de cada tela portada
    └── backend-pendencias.md
```

| Camada | Pode referenciar | Não pode |
|---|---|---|
| Domain | nada além da BCL | MAUI, HTTP, JSON, pacotes de terceiros |
| Application | Domain | MAUI, HTTP concreto, detalhes de plataforma |
| Infrastructure | Application, Domain | MAUI, ViewModels |
| Presentation | Application, Domain | MAUI (`Microsoft.Maui.*`), Infrastructure |
| App | todas | conter regra de negócio |

- `Domain`, `Application`, `Infrastructure` e `Presentation` usam `net11.0` puro, para os testes rodarem
  sem emulador.
- Adaptadores que precisam do aparelho (SecureStorage, Share, biometria, conectividade) implementam
  portas da `Application` e ficam em `App`.
- `MauiProgram.cs` é a única raiz de composição. Cada área registra o que é seu em um método de extensão
  (`AddFinanceiro()`, `AddContratos()`…).
- Dentro de cada camada, organize **por área** (`Autenticacao/`, `Financeiro/Tesouraria/`,
  `Contratos/Carteira/`), não por tipo de arquivo.

## 5. SOLID neste projeto

Não é decoração: cada princípio vira uma regra verificável em revisão.

**S — Responsabilidade única.** Cada classe tem um motivo para mudar.
- View: layout e bindings. Code-behind só com comportamento puramente visual.
- ViewModel: estado e comandos de uma tela. Não monta URL, não faz cálculo de negócio.
- Caso de uso: uma ação (`ObterTesouraria`, `SalvarSaldoDoDia`).
- Cálculos (projeção de caixa, agrupamento de contas a pagar) são classes próprias no Domain.
- Não porte um `desenho.ts` como uma classe só: ele mistura cálculo e desenho. Separe os dois.

**O — Aberto/fechado.** Estender sem reescrever.
- Área nova entra registrando módulo, rota e item de menu, sem editar um `switch` central.
- Cenários, filtros, relatórios e gráficos novos são novas implementações de uma interface.

**L — Substituição de Liskov.** Toda implementação honra o contrato.
- O repositório falso dos testes e o da API se comportam igual diante de vazio, erro e cancelamento.
- Proibido `NotImplementedException` em implementação registrada.

**I — Segregação de interfaces.** Interfaces pequenas, do ponto de vista de quem usa.
- `ILeitorSaldo` e `IGravadorSaldo`, em vez de um `IApiService` com todas as rotas.
- Quem só lê não recebe métodos de escrita.

**D — Inversão de dependência.** Regra depende de abstração.
- Dependências entram pelo construtor. Sem `new` de serviço, sem service locator, sem singleton estático.
- Relógio é injetado (`TimeProvider`); nunca `DateTime.Now` solto.
- `SecureStorage.Default`, `Shell.Current` e afins só aparecem dentro de adaptadores.

Não crie abstração sem uso real: interface existe quando há fronteira (rede, aparelho, tempo), mais de
uma implementação ou necessidade de teste.

## 6. Integração com a API

Confirme cada item no código do backend antes de implementar.

### 6.1 Sessão
- `POST /api/auth/entrar` `{email, senha}` devolve o cookie `gestao_sid` e o estado:
  `etapa` (`ok` | `trocar_senha`), `nome`, `email`, `perfil`, `superadmin`, `permissoes`, `escopo`
  (`TODAS` | `LISTA`).
- `GET /api/auth/eu` restaura o estado ao abrir o app; `POST /api/auth/senha` troca a senha;
  `POST /api/auth/sair` encerra.
- O cliente gerencia o cookie em um `DelegatingHandler` (cookies automáticos do handler desligados) e
  guarda o token **somente** no `SecureStorage`.
- A sessão vale 12 h e é renovada no servidor pelo uso. Não calcule expiração no aparelho: um `401`
  fora de `/api/auth/` limpa sessão e cache e volta ao login.

### 6.2 Requisições
- Toda escrita (`POST`, `PUT`, `PATCH`, `DELETE`) em `/api/` leva `X-Gestao: 1`. **Não envie `Origin`.**
- Envie um `User-Agent` que identifique app, versão e plataforma (fica registrado na sessão).
- Erros vêm em `detail` (texto, ou lista de validação). Mostre a mensagem do servidor.
- Trate `401`, `403`, `409`, `422`, `423` (conta bloqueada), `429` (limite de login), falha de rede e
  timeout. Nunca repita login ou escrita automaticamente.
- Corpo limitado a 2 MB pelo Nginx (12 MB só em `/api/fluxo/exportar`).
- Respostas são comprimidas e algumas são grandes (contas a pagar ~0,7 MB sem compressão):
  desserialize fora da thread de UI e virtualize listas.

### 6.3 Permissões
- Níveis por tela: `NAO` < `VER` < `LANCAR`. As chaves estão em `TELAS`, em `seguranca.py`.
- Menu e botões seguem as permissões recebidas. O servidor continua sendo quem decide.
- `superadmin` vem do servidor. Nunca compare e-mail ou deduza no app.
- Sem `dadospessoais`, o servidor mascara CPF e soma a folha. Não tente reconstruir esses dados.

### 6.4 Cache
Reproduza o comportamento de `api.ts`:
- Memória apenas, por sessão (a chave inclui usuário, perfil, permissões e escopo).
- Logout, expiração ou troca de usuário/permissão limpam tudo e descartam respostas em voo.
- Mostra o dado guardado e atualiza em segundo plano; chamadas iguais simultâneas são deduplicadas.
- Após uma escrita, invalida as consultas dependentes conforme a tabela `DEPENDENCIAS`.
- Falha ao atualizar não apaga o que está na tela: avisa e oferece "Tentar de novo".
- A API responde `Cache-Control: no-store`: **nenhum dado de negócio é gravado em disco**.

### 6.5 Fora do app
`/api/robo/*` é do robô e usa chave própria. O app não chama essas rotas nem embute chave alguma.

## 7. Mapa de telas

Origem: `GRUPOS` em `App.tsx`. A coluna "Permissão" é a chave usada no menu.

| Área | Tela web | Rota da API | Permissão |
|---|---|---|---|
| Início | Visão geral | `/api/painel/inicio` | `inicio` |
| Financeiro | Tesouraria | `/api/tesouraria` | `tesouraria` |
| Financeiro | Fluxo de caixa | `/api/fluxo` | `fluxocaixa` |
| Financeiro | Contas a pagar | `/api/contaspagar` | `contaspagar` |
| Financeiro | Folha e estrutura | `/api/folha` | `folha` |
| Contratos | Carteira (com mapa do CE) | `/api/painel/contratos` | `carteira` |
| Contratos | Medições a receber | `/api/acompanhamento`, `/api/atualizacao` | `areceber` |
| Contratos | Relatório de medições | `/api/acompanhamento/relatorio` | `areceber` |
| Contratos | Por obra | `/api/painel/contratos`, `/api/acompanhamento/*` | `porobra` |
| Contratos | Resultado | `/api/resultado` | `resultado` |
| Compras | Visão geral, ficha de insumo e de obra | `/api/compras/*` | `compras` |
| Lançamentos | Saldo bancário | `/api/saldo` | `saldo` |
| Lançamentos | Estoque das obras | `/api/estoque` | `saldo` |
| Lançamentos | Medições e Obras | `/api/medicoes/*` | `medicoes`, `obras` |
| Lançamentos | Contratos | `/api/contratos` | `contratos` |
| Administração | Usuários, perfis, histórico | `/api/admin` | `usuarios` = `LANCAR` |
| Administração | Filtros e regras | `/api/admin/filtros` | idem, só perfil `ADMIN` |
| Conferência | Saúde, regras, dicionário, gaveta "Conferir" | `/api/conferencia/*` | só `ADMIN` |
| Conferência | Base de dados | `/api/base/*` | só `ADMIN` |
| Todas as análises | Selo "ERP lido" | `/api/saude/leitura` | sessão |

As permissões de menu e de rota nem sempre coincidem (há rotas que aceitam mais de uma chave). Confira
o `exigir(...)` de cada rota. A gravação de usuários e perfis é exclusiva do `superadmin`.

## 8. Fidelidade dos números

Um número diferente do da web é defeito grave.

- Dinheiro é `decimal` no Domain, nunca `double`. Arredondamento explícito, com a mesma regra da origem.
- Cultura `pt-BR` explícita na formatação e na leitura de valores. Replique `lerNumero` (aceita
  `1.234,56`, `1234.56`, `358.000`, `R$ 10`).
- Campo em branco (não lançado) é diferente de zero.
- "Hoje" segue `America/Fortaleza`; prefira o `hoje` devolvido pela API. Datas puras são `DateOnly`;
  instantes em UTC são convertidos só na exibição.
- Regra que o servidor calcula **não** é recalculada no app.
- Regra que hoje vive no navegador (projeção da Tesouraria, agrupamentos e prioridades de Contas a
  pagar, filtros do relatório de medições, modelos de Contratos e Compras) vai para o Domain, com testes
  de paridade: mesma entrada, mesma saída do TypeScript. Comece pelos casos de `frontend/testes/`.
- Preserve os comentários que registram decisões da empresa (datas, nomes, motivos) junto da regra
  portada, citando o arquivo de origem.

## 9. Interface mobile

- **O app usa o mesmo estilo da web** (pedido do responsável, 03/12/2026). Antes de desenhar uma tela,
  leia o CSS dela em `v2-alicerce` e reproduza cores, bordas, raios, hierarquia de texto e destaques.
  Tokens (`--ink`, `--brand`, `--good`, `--bad`, `--warn`…) são recursos em `Resources/Styles`; nenhuma
  cor solta nas páginas. Reutilize `Componentes/` (`Cabecalho`, `Marca`, `LinhaDeMenu`) e os estilos
  nomeados (`Cartao`, `CartaoDeLista`, `CartaoDeAcesso`, `AvisoDeErro`, `FaixaLancamento`…) antes de criar
  outros. Controles nativos do Windows são ajustados em `Platforms/Windows/App.xaml`.
- **Somente tema claro** (decisão da empresa). Force o tema claro nas duas plataformas.
- Navegação (pedido do responsável): barra inferior **Financeiro · Contratos · ▲ · Compras · Mais**, com o
  triângulo da marca no centro levando à home; as páginas da área aberta ficam numa barra no topo. As duas
  barras usam **ícone com o nome embaixo**. Lançamentos mantêm o destaque âmbar e Administração o roxo.
  Página nova precisa do par de ícones `Resources/Images/sub_<rota>.svg` e `_ativa.svg` (`/` vira `_`).
- A home replica as três portas da web (Financeiro, Contratos, Compras), com as mesmas fotos, empilhadas.
- Tabelas largas viram listas ou cartões, com detalhe ao tocar. Nenhum dado some sem caminho para vê-lo.
- O que na web é *hover* ou `title` vira toque (folha inferior ou popover).
- Toda tela trata: carregando, atualizando, vazio, erro com repetição, sem permissão e sem conexão.
- Listas usam `CollectionView`, nunca `StackLayout` com milhares de itens.
- Filtros, aba, busca e rolagem sobrevivem a uma atualização de dados.
- Acessibilidade: alvos de toque ≥ 44 pt / 48 dp, `SemanticProperties` em ícones e gráficos, suporte a
  fonte ampliada, informação nunca só pela cor.
- Respeite áreas seguras, teclado virtual, botão voltar do Android e tablets.
- O desenho é **para celular mesmo quando testado no Windows**: em Debug, abra a janela em tamanho de
  telefone (cerca de 390 × 844) e confira também uma largura de tablet. Nenhuma ação pode depender de
  mouse, *hover*, clique direito ou atalho de teclado.
- Exportação XLSX: baixe o arquivo do servidor e abra o compartilhamento do sistema.
- PDF: gere no app em C#, tendo `relatorio/pdf.ts` e `layout.ts` como referência.
- Lançamentos com alteração não salva pedem confirmação antes de sair da tela.

## 10. Segurança e privacidade

Os dados são financeiros, de folha e pessoais (LGPD).

- HTTPS obrigatório em Release. Nunca desative a validação de certificado.
- HTTP local só em Debug, restrito aos endereços de desenvolvimento.
- Token apenas no `SecureStorage`. Senha nunca é armazenada nem registrada.
- Configure o backup do Android para não levar o armazenamento seguro.
- Logs sem token, senha, CPF, valores ou corpo de resposta.
- Sem telemetria, analytics ou relatório de falhas de terceiros sem aprovação.
- Arquivos exportados vão para o diretório temporário e são apagados depois.
- Oculte o conteúdo na pré-visualização de apps recentes.
- Segredos, keystores, certificados e perfis de provisionamento não entram no git.
- Testes e capturas usam **dados sintéticos**.

## 11. Ambiente e comandos

A máquina de desenvolvimento é Windows com SDK .NET 11 e o workload `maui` instalado, **sem Android SDK
nem JDK**: o alvo Android compila no container de `compose.yaml` (pedido do responsável, 04/12/2026;
`docker/android/README.md`), que gera o APK em `artifacts/apk/`. Peça autorização antes de
instalar ferramentas. A máquina tem pouca memória livre: não deixe containers rodando sem uso.

```powershell
dotnet workload list                                               # o MAUI já está instalado?
dotnet restore
dotnet build src/Alicerce.Gestao.App -f net11.0-windows10.0.19041.0 -t:Run   # teste das primeiras fases
docker compose run --rm apk                                        # compila o Android e gera o APK
dotnet build src/Alicerce.Gestao.App -f net11.0-android            # onde houver Android SDK e JDK
dotnet build src/Alicerce.Gestao.App -f net11.0-android -t:Run     # emulador ou aparelho
dotnet test Alicerce.Gestao.Testes.slnf                            # camadas sem MAUI
dotnet format Alicerce.Gestao.slnx --verify-no-changes
```

- **Windows:** configure o app sem empacotamento (`WindowsPackageType=None`) para rodar direto. Na
  Fase 1, confirme que o `SecureStorage` funciona nesse modo; não troque por armazenamento em texto puro.
- **Passar no Windows não prova que funciona no Android.** Ciclo de vida, `SecureStorage`, rede, botão
  voltar, teclado, compartilhamento de arquivos e desempenho precisam ser verificados no Android quando
  ele entrar nos testes. Até lá, registre esses itens em `docs/android-pendencias.md`.
- **iOS:** fora da fase atual. Quando for retomado, exigirá um Mac com Xcode (pareado ou CI com macOS).
- API local: `docker compose up -d` em `../v2-alicerce`, e `docker compose stop` ao terminar. O
  responsável autorizou subir os containers quando necessário (03/12/2026); `.env` e backup já existem e
  não devem ser lidos. Web e API ficam em `http://localhost:8080`, endereço usado pelo app no
  Windows; no emulador Android, `http://10.0.2.2:8080`.
- Nunca teste escritas contra produção. Use ambiente local ou um servidor falso.
- A URL da API é dada na compilação: `-p:ApiUrl=<endereço>`. Debug sem ela roda no **modo simulado**
  (contas fictícias listadas na tela de entrada); Release sem ela não compila.

## 12. Código

- Termos do negócio em português, como na origem (`Medicao`, `Boqueirao`, `Retencao`, `ContaBancaria`),
  sem acentos em identificadores. Sufixos técnicos em inglês (`ViewModel`, `Handler`, `Repository`).
- Um tipo público por arquivo; `namespace` acompanha a pasta.
- I/O é `async`, recebe `CancellationToken` e não usa `.Result`, `.Wait()` nem `async void` (exceto
  manipulador de evento).
- DTOs da API ficam na Infrastructure e são mapeados para o Domain; não chegam às Views.
- Exceções de rede são traduzidas na Infrastructure para um resultado de erro que a tela entende.
- Comentários explicam o porquê.
- Sem código morto, `TODO` sem registro ou dado falso fora dos testes e do modo simulado
  (`Infrastructure/Simulacao`, só em Debug; `docs/adr/0005`).

## 13. Testes

| Camada | O que testar |
|---|---|
| Domain | regras e cálculos, incluindo paridade com a web e bordas de data e arredondamento |
| Application | casos de uso, permissões, cache e invalidação |
| Infrastructure | serialização com amostras sintéticas, cabeçalhos, cookie, erros HTTP |
| Presentation | estados e comandos dos ViewModels |
| Architecture | regras de dependência da seção 4 |

Correção de defeito começa por um teste que falha. Teste não depende de rede, relógio real ou ordem.

## 14. Fluxo de trabalho do agente

1. Leia este arquivo, os ADRs e a especificação da tela.
2. Estude a origem em `v2-alicerce`: a página, o cálculo, o CSS, a rota e seus testes.
3. Antes de codar uma tela, escreva `docs/telas/<tela>.md`: dados, permissões, regras, estados, desenho
   no celular e o que muda em relação à web.
4. Implemente de dentro para fora: Domain → Application → Infrastructure → Presentation → App.
5. Rode testes, build e formatação; abra a tela na plataforma de teste da fase (Windows nas primeiras,
   depois Android) e compare os números com a web usando os mesmos dados.
6. Atualize a documentação e o roteiro (seção 15).
7. Relate com franqueza o que foi verificado, o que não foi e o que ficou pendente.

Regras gerais:

- Uma fase ou tela por vez; mudanças pequenas e revisáveis.
- Trabalhe na branch `dev`, inclusive os agentes (pedido do responsável, 03/12/2026): cópias isoladas partem
  dela e o resultado volta para ela. Commit e push só quando pedidos.
- Pergunte antes de: mudar o backend, adicionar dependência relevante, instalar ferramentas, alterar
  decisão da seção 3 ou publicar em loja.
- Não invente rota, campo ou regra. Se não está no código de origem, pergunte.

### Definição de pronto

- [ ] Compila sem avisos para Windows e Android.
- [ ] Verificada na plataforma de teste da fase (seção 15).
- [ ] Testes passam, incluindo os de arquitetura.
- [ ] Permissões e todos os estados de tela tratados.
- [ ] Números conferidos contra a web.
- [ ] Regras de SOLID, segurança e interface atendidas.
- [ ] Especificação, ADRs e roteiro atualizados.

## 15. Roteiro

Marque a fase só quando cumprir a definição de pronto.

**Ordem pedida pelo responsável (03/12/2026):** primeiro tudo funcionando no Windows **sem integração com
a API**; só depois a integração e os passos seguintes. Em 04/12/2026 o responsável pediu a integração
(`PLANO-INTEGRACAO-API.md`): as telas que já têm página passaram a ler e gravar pela API. **Nada foi validado
contra a API real**; telas novas entram já com o adaptador.

Teste por fase: **Fases 0 a 3 no Windows** (com o Android compilando); **da Fase 4 em diante, também no
Android**, começando por revisar nele o que foi entregue antes. Esse ponto de virada é provisório: o
responsável pode antecipá-lo ou adiá-lo.

- [ ] **0. Fundação** — solução, camadas, `global.json`, testes de arquitetura, CI, tema, ADRs (gráficos,
  distribuição, plataformas mínimas). A CI desta etapa compila Android e Windows.
- [ ] **1. Acesso** — login, troca de senha obrigatória, sessão, sair, cliente HTTP, cache, menu por
  permissão. *Pronta no Windows em modo simulado e escrita contra a API; falta validar contra a API real e compilar no
  Android.*
- [ ] **2. Início** — visão geral e selo "ERP lido"; consolida componentes (KPI, cartão, estados).
  *Portas prontas, com leitura pela API; faltam o cabeçalho de indicadores, "Lançar dados", o selo e a
  conferência dos números contra a web.*
- [ ] **3. Primeiro lançamento** — Saldo bancário; valida formulário, escrita e invalidação.
  *Tela pronta no Windows, com leitura e escrita pela API (`docs/telas/saldo.md`); falta validar contra a API
  real.*
- [ ] **4. Financeiro** — Tesouraria, Contas a pagar, Fluxo de caixa, Folha.
  *Tesouraria, Folha, Contas a pagar e Fluxo de caixa prontas no Windows, com leitura pela API; faltam a
  validação contra a API real, os números contra a web e o Android.*
- [ ] **5. Contratos** — Carteira, Medições a receber, Por obra, Resultado, Relatório de medições.
  *Carteira, Por obra e Medições a receber prontas no Windows, com a API e paridade com a web (04/12/2026);
  faltam a validação do responsável na API local, Resultado, Relatório de medições e o Android.*
- [ ] **6. Compras** — visão geral e fichas.
- [ ] **7. Demais lançamentos** — Estoque, Medições, Obras, Contratos.
  *Estoque pronto no Windows, com a API (falta validar na real); Medições, Obras e Contratos têm as camadas
  internas, sem página nem adaptador de API.*
- [ ] **8. Relatórios** — PDF e XLSX de todas as telas que os têm na web.
- [ ] **9. Administração e Conferência** — incluindo Base de dados.
- [ ] **10. Publicação Android** — ícones, splash, assinatura, teste interno do Google Play, política de
  privacidade, revisão de segurança.
- [ ] **11. iOS (adiada)** — só quando o responsável pedir: alvo `net11.0-ios`, adaptadores, testes em
  Mac e TestFlight.

PDF e XLSX podem ser antecipados para a fase da respectiva tela, se o responsável priorizar.

## 16. Decisões em aberto

Pergunte ao responsável quando a fase depender delas; até lá, vale o padrão indicado.

| Questão | Padrão provisório |
|---|---|
| Uso sem internet | não há; o app exige conexão |
| Biometria para reabrir o app | não na primeira versão |
| Notificações push | fora do escopo (exigiria backend) |
| Distribuição (lojas públicas, privada ou MDM) | proposta em `docs/adr/0004-distribuicao.md` |
| Fase em que começa o teste no Android | Fase 4 |
| Quando retomar o iOS | sem data |
| Administração e Conferência no celular | entram por último (Fase 9) |
| Aviso de versão mínima do app | registrar em `backend-pendencias.md` |
| Identificadores do app (bundle id) e contas das lojas | `com.construtoraalicerce.gestao`, provisório |
| Onde rodar o ambiente Docker (falta memória na máquina) | local, parado quando não usado |
