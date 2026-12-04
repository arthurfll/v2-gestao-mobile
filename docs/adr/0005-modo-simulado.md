# 0005 — Modo simulado antes da integração

Situação: aceita (03/12/2026), a pedido do responsável.

## Decisão
Enquanto a integração não é feita, o build Debug sem `ApiUrl` usa implementações das portas com usuários
**fictícios** (`Infrastructure/Simulacao`). Com `-p:ApiUrl=<endereço>` usa a API. Release exige `ApiUrl` e
não registra o modo simulado.

Desde 04/12/2026 a API atende as telas já portadas (`docs/adr/0007`); o modo simulado continua sendo o padrão do
Debug sem `ApiUrl`.

Para o F5 do editor usar a API, cada máquina pode criar `src/Alicerce.Gestao.App/ApiLocal.props` (fora do git,
só vale em Debug) com a propriedade `ApiUrl`. Sem o arquivo, vale o modo simulado.

Um build Debug apontado para fora da máquina de desenvolvimento (teste contra produção) é **somente leitura**:
só entrar e sair são enviados como escrita (`SomenteLeituraHandler`). Desde 04/12/2026 todo build com a API é
somente leitura por padrão (`docs/adr/0008`).

## Consequência
O modo simulado precisa honrar os mesmos contratos da implementação de API (Liskov) e a tela de entrada
avisa que os dados são fictícios. Passar no modo simulado não valida a integração.
