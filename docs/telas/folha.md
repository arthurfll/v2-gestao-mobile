# Folha e estrutura

Origem: `frontend/src/paginas/Folha.tsx`, `folha/desenho.ts`, `folha/folha.css`, `backend/app/rotas/folha.py`.

## Dados e permissão
`GET /api/folha`, permissão `folha`. Todo o cálculo é do cliente (Domain, `Financeiro/FolhaDePagamento`).

## Regras
Rateio dos encargos lançados na Matriz; meses com salário de obra abaixo de 40% da mediana ficam fora das
comparações; estrutura = escritório (com INSS rateado) + equipamentos; previsão do 13º; alerta de INSS vencido
ou abaixo da metade do normal recente. Período, Tipo, Local e Obra valem para cartões, manchete, gráfico
principal, obras e lançamentos; estrutura e "de cada R$ 100" seguem só o período.

Paridade: `tests/Paridade/gerar-folha.mjs` → `ParidadeDaFolhaTests` (11 cenários de filtro; textos dos cartões e
da manchete, séries, obras, estrutura e "de cada R$ 100").

## Celular
Filtros em 2 × 2; cartões empilhados, com a explicação (o `title` da web) ao toque; gráficos próprios
(`BarrasEmpilhadas`, `FaixaDeRazao`), tocar em um mês abre o detalhe e "Ver lançamentos"; a gaveta virou uma
lista em tela cheia, sem o limite de 300 linhas; tocar em uma obra filtra e mostra o detalhe dela.

## Falta
Integrada à API (04/12/2026), testada com servidor falso e JSON sintético. **Não conferida contra a API real** nem
contra os números da web. Leitura: `FolhaApi`.

- Exportação XLSX e relatório em PDF (Fase 8).
