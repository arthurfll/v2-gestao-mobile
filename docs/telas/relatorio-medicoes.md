# Contratos › Relatório de medições

Origem: `frontend/src/paginas/RelatorioMedicoes.tsx`, `relatorio-medicoes/desenho.ts`, `relatorio-medicoes/filtros.ts`,
`relatorio-medicoes/relatorio.css`, `backend/app/rotas/relatorio_medicoes.py`, `backend/app/relatorio_medicoes.py`.

## Dados e permissão
| Leitura | Rota | Permissão |
|---|---|---|
| Relatório | `GET /api/acompanhamento/relatorio` com os filtros na query | `areceber` |
| Recebimentos do BM aberto | `GET /api/acompanhamento/recebimentos/{id}` | `areceber` ou `porobra` |

Escopo `LISTA` é aplicado pelo servidor. Somente leitura.

## Regras
- Etapa, idade, marcas de atraso, indicadores, grupos, subtotais, saldo do NUP e rodapé vêm prontos do servidor. O app
  não soma nem classifica (o modo simulado faz o papel do servidor).
- Do navegador, no Domain (`Contratos/Relatorio`): ligar e desligar o indicador; aplicar o formulário (período invertido
  recusa tudo, com aviso; obra de outro contrato sai; o indicador ativo é preservado). A consulta leva só os filtros
  definidos, em ordem fixa.
- Retenção nula é "Não informada", diferente de zero.

Paridade: `tests/Paridade/gerar-relatorio.mjs` roda o `desenho.ts` e o `filtros.ts` originais sobre respostas
sintéticas; `ParidadeDoRelatorioTests` compara textos e a consulta pelo mapeamento de produção.

## Estados
Os comuns, "Nenhuma linha atende aos filtros.", aviso de período invertido, ficha com os recebimentos carregando ou com
erro. Mudar os filtros esconde o resultado anterior até a resposta nova chegar.

## Celular
Filtros recolhidos atrás de um botão; chips do que está aplicado; total em destaque; quatro indicadores empilhados que
filtram ao toque; lista virtualizada agrupada por obra ou processo, com cada BM mostrando bruto, retenção, recebido e
notas; rodapé com os totais. Tocar no BM abre a ficha em tela cheia (a mesma das Medições a receber), com voltar. "Fonte
e regras" abre a mesma ficha.

## Diferenças da web
- Sem filtros na URL (não há link para compartilhar); eles valem enquanto a sessão durar.
- Sem a trilha e as abas internas: a barra do topo já leva às Medições a receber.

## Situação em 04/12/2026
Página, rota e leitura pela API escritas; paridade aprovada nos testes. **Falta:** validar contra a API do Docker e
comparar com a web, exportação XLSX e PDF (Fase 8) e o Android.
