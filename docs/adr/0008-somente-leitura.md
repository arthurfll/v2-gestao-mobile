# 0008 — App somente leitura na primeira fase

Situação: aceita (04/12/2026), a pedido do responsável.

## Contexto
O APK passou a ser distribuído apontando para a API de produção sem ter sido validado em aparelho.

## Decisão
Todo build com `ApiUrl` é somente leitura, a menos que seja compilado com `-p:PermitirEscrita=true`.

- `SomenteLeituraHandler` recusa no app qualquer escrita; só entrar, sair e trocar a senha são enviados (a senha
  provisória trava a entrada).
- Os adaptadores de Saldo, Estoque e "Atualizar ERP" ignoram o `pode_editar`/`pode` do servidor, e as telas não
  oferecem edição. Adaptador novo com escrita deve fazer o mesmo (`ClienteApi.SomenteLeitura`).
- Debug apontado para fora da máquina de desenvolvimento continua somente leitura mesmo com a propriedade, e
  também não troca senha (`docs/adr/0005`).
- O modo simulado continua permitindo lançar: não toca em servidor algum.

## Consequência
A restrição é do app; o servidor continua aceitando escritas da conta pelo site. Liberar os lançamentos exige
validá-los contra a API de desenvolvimento e distribuir uma versão nova.
