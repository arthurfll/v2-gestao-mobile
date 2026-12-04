# Tesouraria

Origem: `frontend/src/paginas/Tesouraria.tsx`, `tesouraria/desenho.ts`, `tesouraria/receber.ts`,
`tesouraria/tesouraria.css`, `backend/app/rotas/tesouraria.py`.

## Dados e permissão
`GET /api/tesouraria`, permissão `tesouraria`. A projeção de caixa é do cliente (Domain,
`Financeiro/Tesouraria`), separada do desenho.

## Regras
Projeção de 13 semanas em duas linhas: só com o que está no ERP e no cenário (soma o gasto ainda não lançado e as
próximas medições). Cenários Otimista, Base (padrão) e Pessimista; simulação de atraso, adiamento, antecipação de
recebíveis, premissas e obras terminando. Sem saldo lançado, a tela pede o lançamento.

Paridade: `tests/Paridade/gerar-tesouraria.mjs` → `ParidadeDaTesourariaTests` (9 casos; manchete, títulos, cartões,
projeção, cascata, meses, bancos, destinos, controles e memória de cálculo).

## Celular
Cenário e cartões empilhados (o *hover* da web vira toque); gráfico próprio (`GraficoDeProjecao`) com toque na
semana e opção de ver como tabela; bancos, cascata, meses e destinos como linhas com trilho; "Mais opções" no lugar
do quadro flutuante; a memória de cálculo abre em tela cheia, com as abas no topo e cada linha de tabela como um
registro. O botão voltar a fecha antes de sair da tela.

## Falta
Integrada à API (04/12/2026), testada com servidor falso e JSON sintético. **Não conferida contra a API real** nem
contra os números da web. Leitura: `TesourariaApi`.

- Relatório em PDF (Fase 8).
