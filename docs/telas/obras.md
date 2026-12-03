# Obras

Origem: `ObrasPagina` em `frontend/src/paginas/Medicoes.tsx`, `backend/app/rotas/medicoes.py`,
`backend/app/politica_superadmin.py`.

## Dados e permissão
`GET /api/medicoes/apoio` (`medicoes` ou `obras`), `GET /api/contratos/centros` (`contratos` ou `obras` =
`LANCAR`), `POST /api/medicoes/obras`, `PUT /api/medicoes/obras/{id}` (`obras` = `LANCAR`).

## Regras
- Só aparecem centros do contrato escolhido ou ainda sem contrato; os já marcados continuam visíveis.
- O primeiro marcado é o principal.
- Só o Super Admin desativa a obra ou tira um centro já vinculado; para os demais o envio sempre leva os centros
  que a obra já tinha.
- Mudar a regra não altera medições já gravadas. Salvar uma obra criada pelo robô a marca como conferida.
- Alíquota ou percentual que não foi mexido segue como estava; apagado vale 0, como na web.

## Estados
Os comuns, lista vazia e erro de gravação dentro do formulário. Alteração não salva pede confirmação.

## Celular
A tabela vira cartões (contrato, obra, código, centros com o ERP de origem, órgão, regra, robô). Tocar abre o
formulário em tela cheia, para quem pode editar.

## Diferenças da web
Percentual ou alíquota ilegível bloqueia o salvar (na web vai como `null`).

## Falta
Leitura e escrita pela API (`ObrasNaoIntegradas`). Android: caixas de marcar e rolagem da lista de centros.

## Situação em 03/12/2026: INCOMPLETA
Porte interrompido a pedido do responsável. Onde este documento descreve a tela como pronta, vale esta seção.

- Há Domain, portas, simulação e ViewModels.
- **Falta:** testes, a página XAML e o registro da rota em `RegistroDeCadastros`.
