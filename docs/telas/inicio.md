# Início: as três portas

Origem: `frontend/src/paginas/Inicio.tsx`, `inicio/inicio.css`, fotos em `frontend/public/img`.

## Regras
- Financeiro aparece com `tesouraria`; Contratos com `carteira`, `areceber` ou `porobra`; Compras com
  `compras`. A numeração segue o que aparece.
- A porta e a seta abrem a área; os atalhos abrem o submódulo. "Contas a pagar (em breve)" é como na web.
- Valores no formato de `comp` (`Moeda.Compacto`).

## Celular
Cartões empilhados com rolagem. Financeiro: fundo em degradê e barras do caixa por mês. Contratos: foto e
"Onde está o a receber". Compras: foto.

## Estados
Carregando ("…"), erro com "Tentar de novo" (as portas continuam abrindo), números fictícios avisados no
modo demonstração.

## Falta
Cabeçalho de indicadores, "Lançar dados", selo "ERP lido" e a leitura real: com a API, as portas ficam sem
números (`PainelInicialNaoIntegrado`), porque os cálculos de Tesouraria e Contratos ainda não foram portados.
