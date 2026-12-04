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

## Dados com a API
Composição (`PainelInicialComposto`), buscando só o que o perfil vê:

| Porta | Rota | Cálculo |
|---|---|---|
| Financeiro | `/api/tesouraria` (`tesouraria`) | `ResumoFinanceiro.De` (`resumoTesouraria`) |
| Contratos | `/api/painel/contratos` (`carteira`, `porobra` ou `inicio`) | `ResumoContratos.De` |
| Compras e data de hoje | `/api/painel/inicio` (`inicio`) | pronto do servidor |

Cada parte falha sozinha: a porta mostra "—", o aviso diz qual consulta falhou, e um número já mostrado não é
apagado por uma atualização que falhe. O Início atualiza cada vez que passa a ser a tela visível.
Paridade com o código original da web: `ParidadeDoInicioTests` (`tests/Paridade/gerar-inicio.mjs`).

Quem tem só `areceber` (sem `inicio`) recebe `403` em `/api/painel/contratos`, como na web.

## Falta
Cabeçalho de indicadores, "Lançar dados", selo "ERP lido" e a conferência contra a API real.
