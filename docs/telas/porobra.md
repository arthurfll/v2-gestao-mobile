# Contratos › Por obra

Origem: `frontend/src/paginas/PorObra.tsx`, `contratos/porobra.ts`, `contratos/modelo.ts`, `contratos/contratos.css`,
`backend/app/rotas/painel_contratos.py`.

## Dados e permissão
Os mesmos da Carteira: `GET /api/painel/contratos`; o menu usa `porobra`.

## Regras (Domain, `Contratos/PorObra`)
Contratos da lista: com medição e ativos ou concluídos, em ordem alfabética; abre o pedido pela Carteira ou o de
maior a receber. Contrato com uma obra só é sempre a obra. Uma obra entre várias é "parcial": o valor mostrado é do
contrato inteiro e não há saldo. Medições: BM a BM, ou por mês quando se olham todas as obras; as 24 colunas mais
recentes. Seis etapas do a receber; pendências com os reajustes juntos por protocolo, a mais parada primeiro.
Acumulado mês a mês até o mês de hoje, com a linha do contrato quando se aplica.

Paridade: `tests/Paridade/gerar-porobra.mjs` roda o `porobra.ts` original sobre os dados sintéticos.

## Celular
Contrato e obra em duas listas de escolha; cartões empilhados; gráfico de medições próprio (reajuste com contorno
tracejado), tocar em uma coluna abre o detalhe; cadastro, aviso, etapas (tocar abre as medições da etapa),
pendências e recebimentos em listas, com 8 e 4 à vista como na web e botão para ver todos; gráfico acumulado, tocar
em um mês abre o detalhe.

## Estados
Carregando, atualizando, vazio (sem contratos), erro com repetição, sem permissão, sem conexão. Contrato, obra e
toque sobrevivem à atualização.

## Situação em 03/12/2026: INCOMPLETA
Porte interrompido a pedido do responsável. Onde este documento descreve a tela como pronta, vale esta seção.

- Há Domain e parte dos ViewModels; Medições a receber tem só Domain, portas e simulação.
- **Falta:** testes e paridade, as páginas XAML e o registro em `RegistroDeCarteira`.
