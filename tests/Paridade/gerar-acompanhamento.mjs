// Gera tests/Dados/acompanhamento.json: o que o montar ORIGINAL das Medições a receber escreve sobre dados
// inventados aqui. Uso: node tests/Paridade/gerar-acompanhamento.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { instalar, raiz } from './dom-contratos.mjs'

// A tela escreve horários no fuso do navegador; o app usa o da empresa.
process.env.TZ = 'America/Fortaleza'

const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const destino = join(tmp, 'acompanhamento')
mkdirSync(destino, { recursive: true })

// ---------- dados inventados ----------
let proximo = 100
const pendente = (obra, contrato, extra = {}) => {
  const id = ++proximo
  return {
    id, contrato, obra, bm: id - 100, tipo: 'MEDICAO', competencia: '2026-05-01', bruto: 200000 + id * 1000, v: 150000 + id * 750.25,
    recebido: 0, ultimo_recebimento: null, id_status: 1, status: 'Em elaboração', protocolada: false, processo: null,
    protocolo: null, unidade: null, situacao: null, tramitou: null, entrega: null, orgao: 'EDIFICACOES', mudou: null, ...extra,
  }
}
const mudou = (quando, carga = false) => ({ quando, autor: 'Robô SOP', texto: 'Situação: Em análise', carga })
const reajuste = (obra, contrato, extra) => pendente(obra, contrato, { tipo: 'REAJUSTE', ...extra })
const K1 = 'Contrato Alfa', K2 = 'Contrato Beta'
const receber = [
  pendente('Areninha Sitio Um', K1),
  pendente('Areninha Sitio Um', K1, { competencia: '2026-10-01' }),
  pendente('Areninha Sitio Um', K1, { competencia: '2026-09-01' }),
  pendente('Pavimentação da Rodovia em Dois', K1, { competencia: '2026-08-01' }),
  pendente('Obra Três', K2, { competencia: '2026-07-01', id_status: 2, status: 'Aguardando Protocolo (duplicado)' }),
  pendente('Obra Três', K2, { protocolada: true, id_status: 14, status: 'Fechada', protocolo: 'P-1', unidade: 'SOP/DIRETORIA - Gerência de Obras', tramitou: '2026-08-01', situacao: 'Em análise', mudou: mudou('2026-12-03T08:10') }),
  pendente('Obra Três', K2, { protocolada: true, id_status: 14, status: 'Fechada', protocolo: 'P-2', unidade: 'SOP/Medições', tramitou: '2026-10-25', mudou: mudou('2026-04-01T10:00', true) }),
  pendente('Obra Quatro', K2, { protocolada: true, orgao: 'OUTRO', id_status: 13, status: 'Protocolada' }),
  pendente('Obra Quatro', K2, { processo: 'Aguardando Empenho', protocolada: true, protocolo: 'P-3', tramitou: '2026-11-28', id_status: 15, status: 'Empenho' }),
  pendente('Obra Quatro', K2, { processo: 'Aguardando Pagamento', protocolada: true, id_status: 17, status: 'Pagamento', entrega: '2026-11-01' }),
  pendente('INDEPENDENCIA', K1, { processo: 'Pago', protocolada: true, protocolo: 'P-4', tramitou: '2026-11-30', recebido: 0, id_status: 14, status: 'Fechada' }),
  pendente('INDEPENDENCIA', K1, { protocolada: true, protocolo: 'P-5', recebido: 12000, ultimo_recebimento: '2026-11-15', id_status: 14, status: 'Fechada' }),
  reajuste('Obra Três', K2, { protocolo: 'R-1/2026', protocolada: true, unidade: 'SOP/GEFIN - Gerência de Finanças', situacao: 'Em andamento', tramitou: '2026-09-01', mudou: mudou('2026-11-02T09:00') }),
  reajuste('Obra Três', K2, { protocolo: 'R-1/2026', protocolada: true, unidade: 'SOP/GEFIN - Gerência de Finanças', tramitou: '2026-10-30', competencia: '2026-06-01' }),
  reajuste('Obra Quatro', K2, { protocolo: 'R-2/2026', protocolada: true, unidade: 'SOP/Reajustes' }),
  reajuste('Pavimentação da Rodovia em Dois', K1, { bruto: 900000, v: 850000 }),
  reajuste('Areninha Sitio Um', K1, { bm: null }),
]
const evento = (i, quando, tipo, autor, mudancas) => ({ quando, id: receber[i].id, obra: receber[i].obra, bm: receber[i].bm, tipo, autor, mudancas })
const dados = {
  hoje: '2026-12-03', receber,
  contratos: [
    { id: 1, nome: K1, valor_atualizado: 9000000, medido_bruto: 4000000, medido: 3700000, recebido: 1500000 },
    { id: 2, nome: K2, valor_atualizado: null, medido_bruto: 3000000, medido: 2800000, recebido: 900000.5 },
    { id: 3, nome: 'Contrato sem pendência', valor_atualizado: 100, medido_bruto: 100, medido: 90, recebido: 90 },
  ],
  mensal: ['2026-05', '2026-06', '2026-07', '2026-08', '2026-09', '2026-10', '2026-11'].map((mes, i) => ({ mes, medido: 900000 + i * 1000, recebido: i < 2 ? 900000 + i * 1000 : 200000 * (i % 3) })),
  recebimentos: [
    { data: '2026-11-30', valor: 12000, fonte: 'Informakon', base: 'LIQUIDO', id: receber[11].id, obra: 'INDEPENDENCIA', bm: receber[11].bm, tipo: 'MEDICAO' },
    { data: '2026-11-02', valor: 1500.5, fonte: 'G90', base: 'BRUTO', id: 9999, obra: 'Areninha Cinco', bm: null, tipo: 'REAJUSTE' },
  ],
  erp_lido_em: '2026-12-03T09:05:00Z',
  eventos: [
    evento(5, '2026-12-03T08:10', 'MEDICAO', 'Robô SOP', [{ t: 'valor', x: 'Valor: R$ 1,00 → R$ 2,00' }, { t: 'status', x: 'Status: A → B' }, { t: 'processo', x: 'Processo: C' }, { t: 'protocolo', x: 'Protocolo aberto: P-1' }, { t: 'paga', x: 'Marcada como paga' }]),
    evento(12, '2026-12-02T17:00', 'REAJUSTE', 'Robô SOP', [{ t: 'processo', x: 'Onde está: GEFIN' }]),
    evento(1, '2026-11-27T11:45', 'MEDICAO', 'Pessoa Fictícia', [{ t: 'valor', x: 'Valor: R$ 3,00 → R$ 4,00' }]),
  ],
  robo_visto_em: '2026-12-03T07:15',
  reaj_pagos: 3,
  reaj_pagos_lista: [
    { id: 1, contrato: K1, obra: 'Areninha Sitio Um', bm: 2, competencia: '2026-03-01', liquido: 40000.25, protocolo: 'R-9', pago_em: '2026-06-10T12:00:00' },
    { id: 2, contrato: K1, obra: 'Areninha Sitio Um', bm: 1, competencia: '2026-02-01', liquido: 30000, protocolo: 'R-9', pago_em: null },
    { id: 3, contrato: K2, obra: 'Pavimentação Rodovia Seis', bm: null, competencia: '2026-01-01', liquido: 90000.5, protocolo: null, pago_em: null },
  ],
}
const recebimentos = [{ data: '2026-11-15', valor: 12000, fonte: 'G90', base: 'BRUTO', titulo: 'T-1', historico: 'Histórico inventado '.repeat(8) }]
const notas = [
  { numero: '10', regra: 'TEXTO', data: '2026-10-02', valor: 100000, liquido: 93000, aberto: 93000, texto: 'Texto inventado da nota '.repeat(10), empenho: '2026NE1' },
  { numero: '11', regra: 'DIGITADA', data: '2026-10-09', valor: 50000, liquido: 46000, aberto: 0, texto: null, empenho: null },
]

globalThis.dadosDaMedicao = caminho => Promise.resolve(caminho.includes('/notas/') ? notas : recebimentos)
writeFileSync(join(destino, 'api.ts'), 'export const api = { get: <T>(c: string) => (globalThis as any).dadosDaMedicao(c) as Promise<T> }\n')
writeFileSync(join(destino, 'layout.ts'), 'export const lerCartoes = (..._: unknown[]) => []\n')
writeFileSync(join(destino, 'desenho.ts'), readFileSync(join(web, 'frontend', 'src', 'paginas', 'acompanhamento', 'desenho.ts'), 'utf8')
  .replace("'../../api'", "'./api.ts'").replace("'../relatorio/layout.ts'", "'./layout.ts'"))

instalar()
globalThis.innerWidth = 800   // a tela estreita não corta cartões para caber
const { montar } = await import(pathToFileURL(join(destino, 'desenho.ts')))

const t = n => n?.textContent ?? ''
const soTexto = n => n.childNodes.filter(c => c.nodeType === 3).map(t).join('')
const tela = raiz()
montar(tela, dados, null)
const $ = id => tela.querySelector('#' + id)
const filhos = id => $(id).children

const cartoes = ['k1', 'k2', 'k3', 'k4', 'k5'].map(id => {
  const ctx = $(id).querySelector('.ctx')
  return { rot: t($(id).querySelector('.rot')), val: t($(id).querySelector('.val')), ctx: t(ctx), legendas: ctx.querySelectorAll('.leg').map(t) }
})
const caixas = filhos('esteira').filter(c => c.classList.contains('etapa'))
const quadros = caixas.map(c => ({
  nome: t(c.querySelector('.en')), valor: t(c.querySelector('.ev')), quantidade: t(c.querySelector('.eq')),
  secoes: c.querySelectorAll('.sech').map(s => ({ nome: t(s.querySelector('span')), resumo: t(s.querySelector('b')) })),
  cartoes: c.querySelectorAll('.med').map(d => ({ titulo: t(d.querySelector('.o')), valor: t(d.querySelector('.v')), sub: t(d.querySelector('.l2')) })),
  pagos: t(c.querySelector('.pagos-l')),
}))

const gaveta = () => {
  const g = $('gaveta')
  return {
    titulo: t(g.querySelector('h2')), sub: t(g.querySelector('.g-sub')), aviso: t(g.querySelector('.aviso-g')),
    marcos: g.querySelectorAll('li').map(l => ({ nome: t(l.querySelector('b')), nota: t(l.querySelector('small')), feito: l.classList.contains('feito'), atual: l.classList.contains('agora') })),
    datas: g.querySelectorAll('.dt').map(d => ({ rotulo: t(d.querySelector('span')), valor: t(d.querySelector('b')) })),
    linhas: g.querySelectorAll('tr').map(r => r.querySelectorAll('td').map(t)),
  }
}
const fichas = []
for (const [q, caixa] of caixas.entries())
  for (const [c, cartao] of caixa.querySelectorAll('.med').entries()) {
    cartao.onclick()
    await new Promise(r => setTimeout(r, 0))
    fichas.push({ quadro: q, cartao: c, ...gaveta(), nf: t($('gaveta').querySelector('#g-nf')), rec: t($('gaveta').querySelector('#g-rec')) })
    $('gaveta').replaceChildren()
  }
caixas.at(-1).querySelector('.pagos-l').onclick()
const pagos = gaveta()

const saida = {
  manchete: t($('manchete')), carimbo: t($('carimbo')), cartoes, esteira: t($('t-est')), quadros,
  atualizacoes: {
    sub: t($('s-atu')),
    dias: filhos('atus').filter(d => d.classList.contains('dia')).map(t),
    eventos: filhos('atus').filter(d => d.classList.contains('ev')).map(d => ({ titulo: t(d.querySelector('b')), quando: t(d.querySelector('small')), linhas: d.querySelectorAll('.mu').map(t), andamento: d.classList.contains('and') })),
  },
  recebimentos: { sub: t($('s-rec')), linhas: filhos('recs').map(d => ({ data: t(d.querySelector('time')), obra: soTexto(d.querySelector('.o')), fonte: t(d.querySelector('small')), valor: t(d.querySelector('.v')) })) },
  contratos: { titulo: t($('t-ctr')), linhas: filhos('ctr').map(d => ({ nome: t(d.querySelector('.n')), valor: t(d.querySelector('.v')) })) },
  mensal: t($('t-mes')), fichas, pagos,
}
writeFileSync(fileURLToPath(new URL('../Dados/acompanhamento.json', import.meta.url)), JSON.stringify({ dados, notas, recebimentos, web: saida }))
console.log(JSON.stringify(saida.quadros.map(q => [q.nome, q.cartoes.length])), saida.fichas.length)
