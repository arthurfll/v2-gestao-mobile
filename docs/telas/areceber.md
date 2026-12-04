# Contratos › Medições a receber

Origem: `frontend/src/paginas/Acompanhamento.tsx`, `acompanhamento/desenho.ts`, `acompanhamento.css`,
`backend/app/rotas/acompanhamento.py`, `backend/app/rotas/atualizacao.py`.

## Dados e permissão
| Leitura ou ação | Rota | Permissão |
|---|---|---|
| Painel | `GET /api/acompanhamento` | `areceber` |
| Notas e recebimentos da medição | `GET /api/acompanhamento/notas/{id}`, `/recebimentos/{id}` | `areceber` ou `porobra` |
| Estado e pedido de releitura do ERP | `GET`/`POST /api/atualizacao` (corpo `{}`) | `areceber`; pedir só `ADMIN` (o app segue `pode`) |

Tudo em valor líquido. Escopo `LISTA` é aplicado pelo servidor.

## Regras (Domain, `Contratos/AReceber`)
Esteira: em preparação, falta protocolar (na empresa, sem prazo); em análise, empenho, pagamento (no órgão: mais de
30 dias laranja, mais de 60 vermelho, "sem data" fora da contagem). Reajuste é um processo por protocolo.
Inconsistências de cadastro ou ERP marcam a medição. Paridade: `ParidadeDoAcompanhamentoTests`
(`tests/Paridade/gerar-acompanhamento.mjs` roda o `desenho.ts` original sobre dados sintéticos).

## Celular
Cinco cartões; quadros da esteira empilhados, cada seção com 3 cartões e "Ver mais N (valor)" (o "+N" da web);
tocar abre a ficha em tela cheia (a gaveta), com voltar. Atualizações: 8 à vista, tocar mostra todas as mudanças e
"Abrir medição" quando ela ainda está a receber. Contratos (7 maiores) abrem o detalhe ao toque. Gráfico por
competência com toque no mês. "Copiar NUP e abrir no Suite" usa a área de transferência e o navegador do aparelho.
Com um pedido de releitura em andamento, o estado é consultado a cada 5 s (por até 10 minutos) e a tela é
recarregada ao concluir.

## Estados
Os comuns, quadros e listas vazios, documentos da ficha carregando ou com erro.

## Diferenças da web
- Sem "Editar medição" / "Informar protocolo" na ficha enquanto Lançamentos › Medições não tiver página.
- O link "Relatório" do cabeçalho é a aba Relatório.

## Situação em 04/12/2026
Página, rota e API prontas no Windows; página conferida no modo demonstração. **Falta:** validar na API do Docker e
comparar com a web (responsável, no app), PDF (Fase 8), abrir a medição para editar e o Android (área de
transferência, navegador, gaveta e botão voltar).

## Fase somente leitura (04/12/2026)
Com a API, a tela não oferece edição nem envia escrita (`docs/adr/0008`).
