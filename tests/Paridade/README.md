# Paridade com a web

Cada `gerar-*.mjs` roda o `desenho.ts` **original** de `v2-alicerce` (copiado para uma pasta temporária, sem
alterar a origem) sobre dados inventados e grava dados e resultado em `tests/Dados/`. Os testes .NET comparam o
cálculo portado com esse resultado. Rode de novo quando a tela mudar na web:

```bash
node tests/Paridade/gerar-folha.mjs <caminho do v2-alicerce> <pasta temporária>
```

```bash
node tests/Paridade/gerar-contaspagar.mjs <caminho do v2-alicerce> <pasta temporária>
node tests/Paridade/gerar-fluxo.mjs <caminho do v2-alicerce> <pasta temporária>
```

```bash
node tests/Paridade/gerar-inicio.mjs <caminho do v2-alicerce> <pasta temporária>   # usa as bases de tesouraria.json
node tests/Paridade/gerar-contratos.mjs <caminho do v2-alicerce> <pasta temporária>   # Carteira e Por obra
node tests/Paridade/gerar-acompanhamento.mjs <caminho do v2-alicerce> <pasta temporária>   # Medições a receber
node tests/Paridade/gerar-resultado.mjs <caminho do v2-alicerce> <pasta temporária>   # Resultado das obras
node tests/Paridade/gerar-relatorio.mjs <caminho do v2-alicerce> <pasta temporária>   # Relatório de medições
```
