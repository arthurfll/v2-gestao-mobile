# Acesso: entrada, troca de senha, sessão e menu

Origem: `frontend/src/paginas/Login.tsx`, `sessao.tsx`, `api.ts`, `App.tsx`; `backend/app/rotas/auth.py`
e `seguranca.py`.

## Dados
Estado do usuário: `etapa`, `nome`, `email`, `perfil`, `superadmin`, `permissoes`, `escopo`.

## Regras
- Sem token guardado: vai direto ao login. Com token: restaura por `/api/auth/eu`.
- `etapa = trocar_senha` bloqueia o restante até a troca.
- Nova senha: mínimo de 12 caracteres e repetição igual (como na web). As demais regras são do servidor,
  cuja mensagem é exibida.
- Sair limpa token, estado e cache mesmo que a chamada falhe.
- `401` fora de `/api/auth/` encerra a sessão.
- Página do menu aparece se o perfil tem o nível pedido na tela, ou se é `superadmin` e a tela é
  `usuarios`; páginas `soAdmin` exigem o perfil `ADMIN`. Área sem página some.

## Telas no celular
| Tela | Conteúdo | Estados |
|---|---|---|
| Inicialização | marca e progresso | restaurando; sem conexão, com "Tentar de novo" |
| Entrar | e-mail, senha, botão | enviando; erro do servidor; conta bloqueada |
| Criar senha | atual, nova, repetição, Salvar, Sair | senhas não conferem; erro; enviando |
| Principal | barra inferior com o triângulo no centro e submódulos no topo (`docs/adr/0006`) | conforme permissões |
| Mais | áreas sem lugar na barra, usuário, perfil, Sair | |
| Em construção | provisória para cada página ainda não portada | |

## Visual
Entrada e troca de senha: cartão central com a marca, como `.login`. Tela principal: cabeçalho branco com o logo da
barra lateral e o título. Avisos e faixas com as
cores de `estilo.css`.

## Diferença em relação à web
- Falha de rede ao restaurar não apaga a sessão; a web volta ao login.
- O menu lateral vira a barra inferior; as abas da web viram a barra de submódulos.
