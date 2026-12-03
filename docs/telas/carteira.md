# Contratos › Carteira

Origem: `frontend/src/paginas/Carteira.tsx`, `contratos/modelo.ts`, `contratos/carteira.ts`, `contratos/contratos.css`,
`frontend/public/mapa-ce.json`, `backend/app/rotas/painel_contratos.py`.

## Dados e permissão
`GET /api/painel/contratos`: `hoje`, contratos, cidades, obras, medições (com recebido do ERP e pendente), recebimentos,
centros de custo por contrato e por obra. A rota aceita `carteira`, `porobra` ou `inicio`; o menu usa `carteira`.
Usuário com escopo `LISTA` só recebe os contratos da sua lista (o servidor filtra).

## Regras (Domain, `Contratos/Painel` e `Contratos/Carteira`)
Modelo único das telas de contratos (`modelo.ts`): medido (bruto) = recebido + a receber + retenção; atraso só no órgão,
pelo último andamento (até 30, 31 a 60, mais de 60 dias); sem protocolo não há prazo. Contrato finalizado com valor a
receber é "concluído". Alertas de cadastro: valor não cadastrado, reajuste maior que o contrato, medido acima do contrato.
A situação (Ativos, Finalizados, Todos) vale para cartões, mapa e lista; "a receber", reajustes e protocoladas consideram
todas as medições, como na web.

Paridade: `tests/Paridade/gerar-carteira.mjs` roda o `carteira.ts` original sobre dados sintéticos.

## Mapa
A geometria é a mesma da web (`mapa-ce.json`), embutida como texto em `Infrastructure/Contratos/Carteira`. A projeção
(longitude × cosseno de 5,2° S) fica no Domain; o App só ajusta à largura e desenha.

## Celular
Situação em três botões; cinco cartões empilhados (a dica da web abre ao toque; as barras e legendas ficam sob o
cartão); mapa em largura total, tocar em uma bolha (ou perto dela) destaca os municípios e mostra o detalhe; a tabela
da carteira vira lista de cartões, tocar abre o detalhe; reajustes e protocoladas viram listas com detalhe ao toque.

"Abrir obra" (clique na web, que troca para `/porobra?contrato=ID`) abre a análise da obra por cima da própria Carteira,
com voltar; só aparece para quem tem a permissão `porobra`.

## Estados
Carregando, atualizando, vazio (sem contratos na situação), erro com repetição, sem permissão, sem conexão. A situação
escolhida, o item aberto e a obra aberta sobrevivem à atualização.

## Situação em 03/12/2026: INCOMPLETA
Porte interrompido a pedido do responsável. Onde este documento descreve a tela como pronta, vale esta seção.

- Há Domain, portas, simulação, mapa e parte dos ViewModels.
- **Falta:** testes e paridade, a página XAML e o registro da rota em `RegistroDeCarteira`.
