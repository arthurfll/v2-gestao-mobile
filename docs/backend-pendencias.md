# Pendências de backend

Mudanças que o app precisaria em `v2-alicerce`. Nada é alterado lá sem aprovação.

| Pendência | Motivo | Situação |
|---|---|---|
| Informar a versão mínima aceita do app | avisar quem precisa atualizar | a discutir |
| Sessão longa para o app (abaixo) | entrar uma vez só no aparelho (pedido do responsável, 04/12/2026) | **aguardando aprovação** |
| Cache em Redis das telas de análise | consultas pesadas (pedido do responsável, 04/12/2026): 6 h ou até o dado mudar; `backend/app/cache.py` | alterado no `v2-alicerce` local, **não publicado**; o contrato da API não muda e o app não precisa de ajuste |

## Sessão longa para o app

### Situação atual
A sessão vence `SESSAO_HORAS` (12) depois do último uso (`backend/app/seguranca.py`, `criar_sessao` e
`_sessao_do_request`). O app já guarda o token no `SecureStorage` e o restaura ao abrir, mas quem passa uma
noite sem usar encontra a sessão vencida no servidor e precisa digitar a senha de novo.

O app não resolve isso sozinho: guardar a senha para entrar automaticamente é proibido (`AGENTS.md` §10), e
chamadas periódicas para manter a sessão viva não funcionam com o app fechado.

### Proposta
1. Migração: `ALTER TABLE seg.Sessao ADD DuracaoHoras INT NULL` (nulo = padrão da web).
2. `POST /api/auth/entrar` aceita `aparelho: bool = False`. Verdadeiro grava
   `DuracaoHoras = SESSAO_APP_HORAS` (nova configuração).
3. `criar_sessao` e a renovação em `_sessao_do_request` usam `ISNULL(DuracaoHoras, SESSAO_HORAS)`; o
   `max-age` do cookie acompanha.
4. A web não envia o campo e continua com 12 h.
5. No app, depois da publicação: enviar `aparelho: true` na entrada (`EntradaDto`).

O que continua derrubando a sessão, sem mudança: sair no app; redefinição de senha, desativação ou troca de
perfil pelo administrador (`rotas/admin.py` apaga as sessões); troca de senha em outro aparelho.

### Decisões para o responsável
| Pergunta | Recomendação |
|---|---|
| Prazo sem uso até pedir a senha de novo | 90 dias, renovados pelo uso |
| Aceitar o risco de aparelho perdido ou emprestado dar acesso a dados financeiros e de folha | só junto de um bloqueio no app por biometria ou PIN do sistema, que não pede a senha (hoje fora do escopo, `AGENTS.md` §16) |
| Como revogar um aparelho perdido | já é possível: o administrador redefine a senha ou desativa o usuário |
