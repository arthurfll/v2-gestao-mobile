# 0005 — Modo simulado antes da integração

Situação: aceita (03/12/2026), a pedido do responsável.

## Decisão
Enquanto a integração não é feita, o build Debug sem `ApiUrl` usa implementações das portas com usuários
**fictícios** (`Infrastructure/Simulacao`). Com `-p:ApiUrl=<endereço>` usa a API. Release exige `ApiUrl` e
não registra o modo simulado.

## Consequência
O modo simulado precisa honrar os mesmos contratos da implementação de API (Liskov) e a tela de entrada
avisa que os dados são fictícios. Passar no modo simulado não valida a integração.
