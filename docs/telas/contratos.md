# Contratos (Lançamentos)

Origem: `frontend/src/paginas/Contratos.tsx`, `frontend/src/erp.tsx`, `backend/app/rotas/contratos.py`.

## Dados e permissão
`GET /api/contratos`, `GET /api/contratos/{id}` (`contratos`); `POST`, `PUT`, aditivos (incluir e remover), centros
e cidades (`contratos` = `LANCAR`); `GET /api/contratos/centros` (`contratos` ou `obras` = `LANCAR`).
O app segue `pode_editar`. Remover aditivo, centro ou cidade é exclusivo do Super Admin.

## Regras (do navegador, no Domain, com paridade)
Indicadores dos ativos (quantidade, valor atualizado, aditivos e % sobre o original, sem centro), filtro por
situação com contagem, busca (nome, contratante, nº, nº oficial, cidades, centros), corpo enviado, sugestões de
centro (até 12, sem os já vinculados; os de outro contrato aparecem desabilitados) e preservação dos vínculos no
envio de quem não é Super Admin. O percentual dos aditivos sai com ponto decimal, como na web.

## Estados
Os comuns, lista vazia, ficha carregando e mensagens "Salvo." / "Nada mudou." / recusa do servidor. Alteração não
salva (dados, aditivo ou cidade digitados) pede confirmação.

## Celular
A tabela vira cartões; tocar abre a ficha em tela cheia: dados, aditivos, centros, cidades e histórico. Dicas dos
campos viram texto visível. A data é digitada (`dd/mm/aaaa`).

## Diferenças da web
- Incluir ou remover aditivo, centro ou cidade atualiza a ficha sem apagar o que está digitado nos dados.
- Número interno, nº no robô, nº do aditivo ou data ilegíveis bloqueiam a gravação.

## Falta
Leitura e escrita pela API (`ContratosNaoIntegrados`). Android: teclado, rolagem da ficha, botão voltar.

## Situação em 03/12/2026: INCOMPLETA
Porte interrompido a pedido do responsável. Onde este documento descreve a tela como pronta, vale esta seção.

- Há Domain, portas, simulação e ViewModels.
- **Falta:** testes, a página XAML e o registro da rota em `RegistroDeCadastros`.
