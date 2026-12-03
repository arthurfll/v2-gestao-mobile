# 0006 — Navegação própria no lugar do Shell

Situação: aceita (03/12/2026), a partir do desenho pedido pelo responsável.

## Contexto
O pedido: barra inferior com Financeiro, Contratos e Compras, o triângulo da marca no centro levando à
home, e os submódulos em outra barra no topo, ambas com ícone e nome. O Shell desenha as abas no topo no
Windows, pinta os ícones de uma só cor e não tem botão central destacado.

## Decisão
`PrincipalPage` desenha as duas barras; `PrincipalViewModel` guarda área, página e botão voltar. O quinto
lugar, "Mais", reúne Lançamentos, Conferência, Administração e Sair. O triângulo fica sempre no centro: área
sem permissão deixa o lugar vazio.

## Consequência
Não há pilha de páginas nem rotas do Shell. Voltar no aparelho leva à home. Barra, área segura e
acessibilidade são responsabilidade nossa e precisam ser verificadas no Android.
