# Saldo bancário

Origem: `frontend/src/paginas/SaldoBancario.tsx`, `backend/app/rotas/saldo.py`.

## Dados e rotas
`GET /api/saldo?data=`, `PUT /api/saldo`, `GET /api/saldo/historico?dias=30`, `GET|POST /api/saldo/contas`,
`PUT /api/saldo/contas/{id}`.

## Permissões
Leitura com `saldo`; escrita com `saldo` = `LANCAR` (o app usa o `pode_editar` devolvido). Desativar conta e
remover ajuste gravado: só `superadmin`.

## Regras (Domain, `Lancamentos/Saldos`)
- Limite total = cheque especial + conta garantida; saldo com limite = limites − utilizados + aplicado livre
  + saldo em conta. Aplicado bloqueado fica fora.
- Ajustes entram só no saldo com limite; a comparação com o dia anterior recebe a mesma soma, como na web.
- Não salva: utilizado maior que o limite, limite/utilizado/aplicação negativos, texto que não é número,
  ajuste sem descrição.
- Campo em branco não é zero na tela; ao salvar conta inteira em branco, pede confirmação.
- Quem não é `superadmin` reenvia os ajustes gravados que tenha tirado da tela.

## Celular
Dia e situação no topo; indicadores 2 × 2; contas por empresa recolhidas (nome e saldo com limite), abertas
com os sete campos em duas colunas; total da empresa expansível; "Salvar dia" fixo embaixo. O `title` com o
valor anterior virou uma linha sob o campo. O estado do campo aparece em cor e no rótulo.

## Estados
Carregando, atualizando, erro com repetição, sem permissão (mensagem sem repetição), alteração não salva
(confirma ao trocar de dia ou sair).

## Falta
Integrada à API (04/12/2026), testada com servidor falso e JSON sintético. **Não conferida contra a API real** nem
contra os números da web.

- Leitura e escrita: `SaldoApi`. A `observacao` por conta não é enviada (o servidor mantém a gravada) nem exibida.
- Fechar o app com digitação pendente não é interceptado.

## Fase somente leitura (04/12/2026)
Com a API, a tela não oferece edição nem envia escrita (`docs/adr/0008`).
