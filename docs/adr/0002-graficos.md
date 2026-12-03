# 0002 — Gráficos

Situação: aceita (03/12/2026).

## Contexto
Os gráficos e o mapa do Ceará da web são SVG próprio (`frontend/src/paginas/**/desenho.ts`), com
desenho específico de cada tela.

## Decisão
Desenhar com `GraphicsView`/`IDrawable` do próprio MAUI. Os valores vêm do Domain; a série pronta para
exibir é montada na Presentation; o `IDrawable`, no App, só desenha.

## Alternativa descartada
Biblioteca de gráficos: acrescenta dependência e limita a fidelidade ao desenho da web.

## Consequência
Toque, legendas e acessibilidade dos gráficos são responsabilidade nossa. Rever na Fase 4 se o custo
da Tesouraria se mostrar alto.
