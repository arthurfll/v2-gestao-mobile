# 0004 — Distribuição do Android

Situação: **proposta — aguarda o responsável**.

## Contexto
O app é interno, com dados financeiros e pessoais.

## Opções
| Opção | Observação |
|---|---|
| Google Play, teste interno | simples de atualizar; lista fechada de contas |
| Google Play privado / MDM | para aparelhos gerenciados pela empresa |
| APK assinado enviado direto | sem loja; atualização manual e instalação de fonte desconhecida |

## Proposta
Começar pelo teste interno do Google Play.

## Pendente
Escolha da opção, conta da loja, confirmação do identificador `com.construtoraalicerce.gestao`
(provisório) e guarda da chave de assinatura.

## Distribuição de teste (04/12/2026)
A pedido do responsável, o APK Release (API de produção, **chave de teste**) é entregue pela página "Aplicativo"
do site (`v2-alicerce`, `frontend/public/baixar/`), com link aberto e QR code. Vale como teste; a chave
definitiva e o canal final continuam pendentes.
