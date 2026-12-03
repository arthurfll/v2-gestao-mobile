# 0001 — Camadas e regra de dependência

Situação: aceita (03/12/2026).

## Decisão
Cinco projetos (Domain, Application, Infrastructure, Presentation, App) com dependências para dentro,
conforme a seção 4 do AGENTS.md. Só o App usa MAUI.

## Verificação
`tests/Alicerce.Gestao.Architecture.Tests` confere as referências nos arquivos de projeto e, com
ArchUnitNET, os tipos usados por cada camada.

## Consequência
Adaptadores de aparelho ficam no App e implementam portas da Application. Os testes rodam sem emulador.
