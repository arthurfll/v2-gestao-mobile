# Contratos › Resultado das obras

Origem: `frontend/src/paginas/Resultado.tsx`, `resultado/desenho.ts`, `resultado/resultado.css`,
`backend/app/rotas/resultado.py`, `backend/app/resultado_financeiro.py`.

## Dados e permissão
`GET /api/resultado` (`resultado`), uma resposta só, quase toda em arrays posicionais. Escopo `LISTA` é aplicado pelo
servidor (`restrito`): sem escritório e sem a visão da empresa. Somente leitura.

`eventos_agg` e `conciliacao` ausentes são diferentes de vazios: a resposta está incompleta e os percentuais da
Financeira ficam "a conferir".

## Regras (Domain, `Contratos/ResultadoDasObras`)
- **Econômica** = medido (bruto) × gasto pela data da nota; **Financeira** = recebido × pago. Base desde jan/25, só
  meses fechados. A Econômica recua até 3 meses quando o medido do mês não chega a 40% da média dos 6 anteriores.
- Impostos na Econômica: retido na nota (informado, regra da obra ou média do contrato) + pós-faturamento de 5,53%
  do medido, descontado o que já foi lançado nas notas; faturado por terceiro não tem pós-faturamento.
- Escritório e Matriz (sem guias de imposto e sem retirada) rateados pela receita.
- Base percentual (18/10/2026): reajuste entra na receita e fica fora da base; divergência de conciliação deixa o
  percentual "a conferir" sem esconder dinheiro. Percentual indisponível não ordena nem desenha barra.
- Obras ocultas por padrão saem de tudo até "Mostrar todas".

Paridade: `tests/Paridade/gerar-resultado.mjs` roda o `desenho.ts` original sobre dados sintéticos (71 cenários:
dois tipos, três visões, cinco períodos, obras abertas, escopo restrito e resposta incompleta) e
`ParidadeDoResultadoTests` compara textos e números pelo mapeamento de produção. Os casos de
`teste_resultado_reajustes_fase5.test.ts` estão em `ResultadoDasObrasTests`.

## Celular
- Tipo, visão e período em botões, com rótulos curtos ("Econômica", "Em execução") e a diferença entre os tipos
  escrita abaixo; "Escolher…" abre duas listas de meses. "custos desde jan/25" (com os centros fora
  dos números) abre ao toque. Cartões empilhados; o `title` da web abre ao tocar no cartão.
- Obras em execução e finalizadas viram cartões; a barra de margem parte do meio (listrada quando a margem não é
  confiável). Tocar mostra o que a web põe na dica e o botão "Ver todo o detalhamento". O total vai abaixo.
- Empresa: a cascata vira uma lista com barra flutuante em cada passo; gráfico do resultado mensal com toque no mês;
  outras obras e centros em lista.
- Obra aberta: ficha, avisos, sete cartões, curva (linhas no acumulado; colunas por categoria no mês a mês),
  categorias (tocar abre os tipos de gasto), caixa ou resultado acumulado, 12 maiores fornecedores e medições (12 à
  vista, botão para ver todas). "Todas as obras" e o voltar do aparelho fecham a obra e devolvem o período das listas.

## Estados
Carregando, atualizando, erro com repetição, sem permissão, sem conexão, listas vazias. Tipo, visão, período, obra
aberta, curva, itens abertos e "Mostrar todas" sobrevivem à atualização.

## Diferenças da web
- Sem o relatório em PDF (Fase 8).
- Na curva acumulada não há o sombreado de "ganhando/perdendo": o resultado e a margem aparecem ao tocar no mês.
- Mês a mês, a receita é uma linha tracejada sobre as colunas de custo (na web, uma segunda barra).
- Reajuste sem número aparece como "Reaj. —".
- O motivo do bloqueio da janela de 3 meses (`title` da célula) vai junto das notas da obra.

## Situação em 04/12/2026
Página, rota e leitura pela API escritas; paridade com o original aprovada nos testes. **Falta:** validar contra a API
do Docker e comparar os números com a web, PDF (Fase 8) e o Android em aparelho.
