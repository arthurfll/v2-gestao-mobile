# Financeiro › Fluxo de caixa

Origem: `frontend/src/paginas/FluxoCaixa.tsx`, `fluxo/desenho.ts`, `fluxo/fluxo.css`, `backend/app/rotas/fluxo.py`.

## Dados e permissão
`GET /api/fluxo`, permissão `fluxocaixa` (somente leitura). O servidor entrega o caixa realizado desde jan/2025:
saídas (com o beneficiário já identificado e o tipo do gasto decidido), entradas, cadastro dos beneficiários
(nome, outros nomes, em aberto) e centros excluídos. As listas de obras, grupos e subgrupos vêm como índices; o
mapeamento da Infrastructure deve entregá-los ao Domain como nomes. O "tipo do documento" não é usado pela tela.

## Regras (Domain, `Financeiro/FluxoDeCaixa`)
- Blocos: dívida (tipo banco), retirada de sócios, investimentos (grupos de imobilizado) e operacional.
- Com filtro de despesa (tipo, grupo ou beneficiário) as entradas saem da tela e os cartões que dependem delas
  mostram "—".
- Comparação sempre com as mesmas datas do ano anterior; sem ela antes de jan/25.
- Geração operacional = recebimentos de obras − saídas operacionais. A captação de empréstimos é entrada em linha
  própria (30/09/2026) e entra no resultado (13/10/2026).
- Matriz por natureza, obra ou beneficiário, até 4 níveis; um mês pode ser aberto por semana de segunda a domingo
  (08/10/2026). Estrutura (matriz, escritório, equipamentos, manutenção) é uma linha só na visão por obra.
- Ficha do beneficiário olha todos os pagamentos a ele, sem os filtros da tela.

Paridade: `tests/Paridade/gerar-fluxo.mjs` → `ParidadeDoFluxoTests` (27 estados: manchete, cartões, gráficos,
matriz, lançamentos e ficha).

## Estados
Carregando, atualizando, erro com repetição, sem permissão, sem conexão (`TelaViewModel`) e listas vazias. Ano,
período, filtros, aba, modo, linhas abertas e coluna sobrevivem à atualização.

## Celular
- Topo: ano, período e filtros (cada um em painel próprio), aba Resumo · Detalhamento e o que está ligado.
- Resumo: manchete, explicação "caixa real", cinco cartões, gráfico mensal e acumulado.
- Gráfico mensal: tocar mostra o detalhe e "Ver só este mês". Na comparação com o ano anterior, a coluna estreita
  da web vira uma linha tracejada com a altura do mesmo mês. O "saiu a mais" é vermelho liso, sem hachura, e o
  rótulo com o valor sobre a coluna não cabe: está no detalhe.
- A matriz vira uma lista que mostra uma coluna por vez (total, mês, ano ou semana). A seta abre a linha; o nome
  abre todas as colunas, e cada valor abre os lançamentos (500 à vista). O mapa de calor não se aplica.
- Busca de beneficiário: lista de resultados nos filtros; escolher filtra a tela e abre a ficha.

## Diferenças em relação à web
- Tocar nos cartões de resultado e geração operacional não mexe na matriz.
- Na ficha, "em aberto" é só texto: o atalho para Contas a pagar ainda não existe.

## Falta
Integrada à API (04/12/2026), testada com servidor falso e JSON sintético. **Não conferida contra a API real** nem
contra os números da web. Leitura: `FluxoDeCaixaApi`; medir tempo e memória com o
volume real.

Exportação XLSX (`POST /api/fluxo/exportar`) e relatório em PDF
(Fase 8); gaveta "Conferir" (Fase 9); conferência contra a web com dados reais.

## Android (a verificar)
Desempenho com o volume real (recálculo a cada filtro e matriz no nível 4), toque nos gráficos, botão voltar
fechando ficha → lançamentos → linha → filtros, seletores de data e fonte ampliada.
