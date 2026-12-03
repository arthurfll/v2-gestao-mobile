# Medições

Origem: `frontend/src/paginas/Medicoes.tsx` (página padrão), `backend/app/rotas/medicoes.py`, `app/retencao.py`.

## Dados e permissão
`GET /api/medicoes/apoio` (`medicoes` ou `obras`), `GET /api/medicoes`, `GET /api/medicoes/{id}`,
`POST /api/medicoes/calcular` (`medicoes`), `POST /api/medicoes`, `PUT /api/medicoes/{id}` (`medicoes` = `LANCAR`),
`POST /api/medicoes/robo-obra/{codigo}/ignorar` (`obras` = `LANCAR` e Super Admin),
`GET`/`POST /api/medicoes/conferencia[/{id}]` (`conferencia`; gravar = `LANCAR`).
O app segue `pode_editar`, `pode_editar_obras` e `pode_conferir`. Escopo `LISTA` é aplicado pelo servidor.

## Regras
- Líquido, pendente, faixa, protocolada, retenção e a lista de notas sem medição vêm prontos do servidor. A
  simulação repete as contas da rota; o app não as recalcula.
- Regras do navegador (no Domain, com paridade): indicadores a receber por faixa, filtro (contrato, situação,
  busca), corpo enviado a partir do digitado, soma dos serviços, "falta lançar a nota e liquidar no ERP",
  formulário preenchido a partir de uma nota do ERP.
- A prévia do cálculo é pedida 350 ms depois da última digitação, com obra, competência e valor.
- Trocar a obra volta regime e percentual para o padrão (menos quando a medição vem de uma nota; aí só aparecem as
  obras do contrato da nota). Salvar sem mudança responde "Nada mudou.".
- Só o Super Admin ignora obra do robô e decide `DESCONSIDERAR`/`SO_LISTA` na conferência.

## Estados
Carregando, atualizando, erro com repetição, sem permissão, lista vazia, formulário carregando/erro. Alteração não
salva no formulário pede confirmação ao fechar, ao voltar e ao trocar de página.

## Celular
Abas em botões; quatro indicadores em grade 2 x 2; contrato em lista; situação em botões. Os quadros do robô e das
notas começam recolhidos. A tabela vira lista de cartões; tocar abre o formulário em tela cheia. Competência é
escolhida em lista de meses; a data de entrega é digitada (`dd/mm/aaaa`). A dica do campo NF e a do aviso de
pagamento viram texto visível.

## Diferenças da web
Número que não dá para ler (empenho, percentual, BM, serviço, valor retido) bloqueia o salvar. Na web ele segue
vazio (`NaN` vira `null`) e pode apagar o valor gravado.

## Falta
- Leitura e escrita pela API (`MedicoesNaoIntegradas`).
- Abrir direto uma medição a partir de Medições a receber (`?abrir=ID` na web).
- Android: teclado decimal, listas de escolha longas, formulário com teclado aberto, botão voltar.

## Situação em 03/12/2026: INCOMPLETA
Porte interrompido a pedido do responsável. Onde este documento descreve a tela como pronta, vale esta seção.

- Há Domain, portas, simulação e ViewModels.
- **Falta:** testes, a página XAML e o registro da rota em `RegistroDeCadastros`.
