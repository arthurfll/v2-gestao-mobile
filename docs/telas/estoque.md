# Estoque das obras

Origem: `frontend/src/paginas/EstoqueObras.tsx`, `backend/app/rotas/estoque.py`.

## Dados e permissão
`GET /api/estoque?mes=`, `PUT /api/estoque`. Permissão `saldo` (gravar = `LANCAR`; o app usa `pode_editar`).

## Regras
Em branco = não lançado e não vai no envio; "0" = obra sem estoque. Inválido: não número ou negativo. "Copiar do
último mês" preenche só o que está em branco. O texto só é reformatado ao sair do campo.

## Celular
Mês em lista (24 meses, nunca futuro) no lugar do campo de mês e dos botões de meses lançados; total e obras
preenchidas em um cartão; obras agrupadas por contrato; "Salvar mês" fixo embaixo.

## Falta
Integrada à API (04/12/2026), testada com servidor falso e JSON sintético. **Não conferida contra a API real** nem
contra os números da web.

- Leitura e escrita: `EstoqueApi` (a observação vai sempre; ausente apagaria).

## Fase somente leitura (04/12/2026)
Com a API, a tela não oferece edição nem envia escrita (`docs/adr/0008`).
