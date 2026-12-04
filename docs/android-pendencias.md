# Pendências de verificação no Android

Itens que passaram só no Windows e precisam ser conferidos no Android.

| Item | Fase |
|---|---|
| Instalar o APK em aparelho e abrir (compila no container desde 04/12/2026; nunca foi executado) | 0 |
| Ícone, tela de abertura, tema claro forçado e backup desligado | 0 |
| Campos de texto com borda como na web (o ajuste feito vale só no Windows) | 1 |
| Barras de navegação, ícones, área segura, botão voltar e teclado virtual | 1 |
| `SecureStorage`: gravar, restaurar e apagar a sessão; chave perdida (restauração de aparelho) | 1 |
| Voltar do segundo plano revalida o acesso | 1 |
| `SocketsHttpHandler` com a API (HTTPS em Release); respostas grandes de Contas a pagar e Fluxo | 4 |
| HTTP local em Debug (`10.0.2.2`) com a API de desenvolvimento | 1 |
| Ocultar o conteúdo na pré-visualização de apps recentes | 1 |
| Portas do Início: fotos, degradê, gráfico, altura fixa com fonte ampliada | 2 |
| Teclado numérico aceita vírgula e sinal de menos nos campos de valor (saldo, ajustes, estoque) | 3 |
| Seletor de data e listas de escolha; diálogos de confirmação; "Salvar" com o teclado aberto | 3 |
| Fuso `America/Fortaleza` disponível no aparelho | 3 |
| Gráfico, trilhos e memória de cálculo da Tesouraria: toque na semana, desempenho com a simulação, interruptores | 4 |
| Gráficos da Folha: toque em um mês, rótulos com fonte ampliada, leitor de tela, desempenho da rolagem | 4 |

## Contas a pagar e Fluxo de caixa
Ver a seção "Android (a verificar)" de `docs/telas/contaspagar.md` e `docs/telas/fluxo.md`.

## Carteira e Por obra
Toque nas bolhas do mapa (arrasto não pode selecionar) e nos gráficos próprios; listas de escolha de contrato com
nomes longos; desempenho do mapa (184 municípios) na rolagem; botão voltar com a obra aberta sobre a Carteira.

## Medições a receber
Área de transferência e abertura do navegador (Suite); ficha em tela cheia com botão voltar; consulta do estado da
releitura com o app em segundo plano; desempenho da esteira com muitas medições abertas.

## Resultado das obras
Toque no mês nos gráficos (curva, caixa e resultado da empresa) sem atrapalhar a rolagem; abrir e fechar a obra com o
botão voltar, devolvendo a posição da lista; listas de meses do período livre; tempo de cálculo com a resposta real
(a tela calcula no aparelho, sobre a maior parte dos custos desde jan/25), sobretudo na troca de período e na visão
da empresa.
