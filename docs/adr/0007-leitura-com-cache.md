# 0007 — Leitura pela API com memória por sessão

Situação: aceita (04/12/2026), com a integração (`PLANO-INTEGRACAO-API.md`, §5).

## Decisão
- Toda leitura de negócio passa por `ClienteApi.LerAsync`: a chave é o caminho com a query; chamadas iguais
  simultâneas vão uma vez só; falha não é guardada; resposta de outra sessão é descartada; resposta invalidada
  por uma escrita durante o voo é buscada mais uma vez. `/api/auth/*` não passa pela memória.
- Os DTOs exigem os campos que usam (`RespectRequiredConstructorParameters`, `RespectNullableAnnotations`) e
  ignoram campos novos. Linhas em array têm o tamanho conferido. Formato inesperado vira falha, nunca zero.
- O mapeamento DTO → Domain roda fora da thread de UI e é o mesmo usado pelos testes de paridade.

## Consequência
Ainda não se mostra na hora o dado que **outra** tela já buscou, e o evento `Invalidado` não tem assinante: cada
tela atualiza quando passa a ser a visível, mantendo o que já mostrava. O item correspondente do `AGENTS.md`
§6.4 fica cumprido em parte (decisão D2 do plano).
