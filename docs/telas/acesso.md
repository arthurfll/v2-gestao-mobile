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
- `401` fora de `/api/auth/` encerra a sessão, desde que o token recusado ainda seja o guardado.
- Ao voltar ao primeiro plano, ou depois de um `403`, o app consulta `/api/auth/eu` de novo (sem repetir a
  chamada recusada). Falha de rede não desloga. Acesso diferente remonta o menu; com digitação pendente, pergunta
  antes.
- `401` em `/api/auth/senha` pode ser senha atual errada ou sessão vencida: o app confirma em `/eu`.
- `SecureStorage` ilegível vale como "sem sessão"; se não conseguir gravar, o token fica só na memória.
- A sessão vence no servidor 12 h depois do último uso. Entrar uma vez só depende do backend
  (`docs/backend-pendencias.md`).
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

## Roteiro contra a API real (pendente)
Com a API de desenvolvimento no ar e um usuário do banco local (o responsável digita a credencial):

1. Entrar; fechar e abrir o app: continua dentro (valida o `SecureStorage` no Windows sem empacotamento).
2. Senha errada; cinco erros seguidos (bloqueio de 15 min); mais de dez tentativas por minuto.
3. Usuário com troca de senha obrigatória: trocar, e também errar a senha atual.
4. Sair; abrir de novo: pede a entrada.
5. Editar as permissões do perfil pela web e voltar ao app: o menu muda.
6. Redefinir a senha pela web: o app volta à entrada.
