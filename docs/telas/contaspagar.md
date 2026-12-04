# Contas a pagar

Origem: `frontend/src/paginas/ContasPagar.tsx`, `contaspagar/desenho.ts`, `contaspagar/contaspagar.css`,
`backend/app/rotas/contaspagar.py`, `backend/app/contaspagar_identidade.py`.

## Dados e permissão
`GET /api/contaspagar`, permissão `contaspagar` (somente leitura). O servidor já entrega: títulos em aberto
(com o tipo empréstimo × financiamento decidido pelo crédito no caixa, "Retirada de sócios" e as chaves de
identidade), parcelas de dívida pagas, créditos, limites bancários, caixa disponível, recebido em 12 meses,
obras (centros e a receber) e centros excluídos. Nada disso é recalculado no app.

## Regras (Domain, `Financeiro/ContasAPagar`)
- Agrupamento por obrigação: identidade documental oficial, com reserva `G90T:`/`IKN:`, sempre dentro da mesma
  empresa, CNPJ/CPF, ERP e vencimento; soma em centavos.
- Valor do título e busca decidem a obrigação inteira; os demais filtros recortam o rateio ("parcial").
- Prioridade (decisão de 30/11/2026): natureza do gasto, linha a linha.
- Fornecedor é a raiz do CNPJ; o nome é o de maior valor em aberto.
- Dia útil, períodos, baldes por dia/semana/mês, vencidos por tempo de atraso, "para onde vai", deve × a receber.
- Dívida: contratos por credor + histórico; taxa implícita, saldo devedor e juros estimados; parcelas por mês;
  credores; limite bancário.

Paridade: `tests/Paridade/gerar-contaspagar.mjs` → `ParidadeDasContasAPagarTests`. Os casos de
`frontend/testes/teste_contaspagar_*` e `teste_prioridade_contaspagar` foram portados para o Domain.

## Estados
Carregando, atualizando, erro com repetição, sem permissão, sem conexão (`TelaViewModel`) e listas vazias.
Filtros, visão, aba, busca, ordem, período e seleções sobrevivem à atualização. Filtro cujo valor saiu dos
dados continua na lista como "(fora dos dados)".

## Celular
- Topo: visão (Agenda · Empréstimos e financiamentos), aba (Resumo · Títulos ou Contratos), manchete.
- Os filtros da barra viram um painel em tela cheia; o que está ligado aparece como resumo, com "Limpar".
- "Expandir tabela" da web é a aba Títulos: a lista fica com a altura toda, virtualizada e sem o limite de
  400 linhas. Tocar em um título abre o detalhe (CNPJ/CPF, histórico inteiro e as linhas do ERP).
- Tocar em um cartão escolhe o período; o texto de cada dica abre ao toque.
- Barras do gráfico por período: tocar (ou escolher na lista) mostra o detalhe e "Ver só estes títulos".
- Vencidos: mapa de calor credor × atraso, os 10 maiores.
- "Para onde vai": os 8 maiores, com "Ver todos".
- Ordenação por lista de escolha no lugar do clique no cabeçalho.
- Parcelas a pagar usam o tom claro da cor do tipo no lugar da hachura colorida.
- Larguras de coluna arrastáveis não se aplicam.

## Falta
Integrada à API (04/12/2026), testada com servidor falso e JSON sintético. **Não conferida contra a API real** nem
contra os números da web. Leitura: `ContasAPagarApi`.

Exportação XLSX (`POST /api/contaspagar/exportar`, contrato
`linhasExportAgenda`) e relatório em PDF (Fase 8); gaveta "Conferir" (Fase 9); conferência dos números contra a
web com os mesmos dados reais.

## Android (a verificar)
Desempenho da lista e do recálculo com o volume real; toque nas barras estreitas; teclado sobre o painel de
filtros; botão voltar fechando detalhe e filtros; seletores de data; fonte ampliada no mapa de calor.

## Divergência intencional em relação à web
Em "Para onde vai › Credor", a dica "Os N maiores credores somam" da web lê o acumulador depois do laço e repete,
em todas as linhas, a soma das linhas à vista. O app mostra o acumulado até a linha tocada, igual ao rótulo
"% acum." (`desenho.ts`, "para onde vai"). Se a empresa preferir o texto da web, mudar `TextosDaAgenda.DetalheDaParte`.

## Situação em 03/12/2026
Pronta no Windows em modo simulado. Paridade com o `desenho.ts` original em 45 estados
(`ParidadeDasContasAPagarTests`). Não verificado: leitura pela API, Android, números contra a web com dados reais.
