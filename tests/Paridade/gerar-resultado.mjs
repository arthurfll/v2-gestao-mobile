// Gera tests/Dados/resultado.json: o que o montarResultado ORIGINAL da web escreve sobre dados inventados aqui.
// Uso: node tests/Paridade/gerar-resultado.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { instalar, raiz } from './dom-contratos.mjs'

process.env.TZ = 'America/Fortaleza'
const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const paginas = join(web, 'frontend', 'src', 'paginas')
const destino = join(tmp, 'resultado')
mkdirSync(destino, { recursive: true })
copyFileSync(join(paginas, 'contratos', 'modelo.ts'), join(destino, 'modelo.ts'))
writeFileSync(join(destino, 'layout.ts'), 'export const lerCartoes = (..._: unknown[]) => []\n')
writeFileSync(join(destino, 'desenho.ts'), readFileSync(join(paginas, 'resultado', 'desenho.ts'), 'utf8')
  .replace("'../contratos/modelo.ts'", "'./modelo.ts'").replace("'../relatorio/layout.ts'", "'./layout.ts'"))

// ---------- dados inventados ----------
let semente = 11
const sorteio = (de, ate) => { semente = (semente * 48271) % 2147483647; return Math.round((de + (semente / 2147483647) * (ate - de)) * 100) / 100 }
const meses = []
for (let a = 2025, m = 1; a < 2026 || m <= 11;) { meses.push(`${a}-${String(m).padStart(2, '0')}`); if (++m > 12) { m = 1; a++ } }
const entre = (de, ate) => meses.filter(m => m >= de && m <= ate)

// [id, nome, situação, nº, contratante, valor, aditivo, assinatura, fatura própria, padrão]
const contratos = [
  [1, 'Areninha Sitio Alfa', 'ATIVA', 11, 'Órgão Fictício', 9000000, 250000, '2024-05-02', 1, 1],
  [2, 'Consorcio Beta', 'ATIVA', null, null, 40000000, 0, null, 1, 1],
  [3, 'Pavimentação da Rodovia em Gama', 'ATIVA', 13, 'Órgão <Dois> & Cia', 0, 0, null, 0, 1],
  [4, 'Delta nunca mediu', 'ATIVA', null, null, 800000, 0, null, 1, 1],
  [5, 'Epsilon parada', 'ATIVA', null, null, 1500000, 0, null, 1, 1],
  [6, 'Zeta finalizada', 'FINALIZADA', null, null, 3000000, 0, null, 1, 1],
  [7, 'Eta suspensa', 'SUSPENSA', null, null, 2000000, 100000, null, 1, 1],
  [8, 'Teta oculta', 'ATIVA', null, null, 1000000, 0, null, 1, 0],
  [9, 'Iota sem lançamento', 'ATIVA', null, null, 700000, 0, null, 1, 1],
  [10, 'Kapa só reajuste', 'ATIVA', null, null, 600000, 0, null, 1, 1],
  [11, 'Lambda só custo', 'ATIVA', null, null, 400000, 0, null, 1, 1],
]
const centros = {
  101: ['Centro Alfa', 'OBRA', 1], 102: ['Centro Alfa 2', 'OBRA', 1], 201: ['Centro Beta', 'OBRA', 2], 301: ['Centro Gama', 'OBRA', 3],
  401: ['Centro Delta', 'OBRA', 4], 501: ['Centro Epsilon', 'OBRA', 5], 601: ['Centro Zeta', 'OBRA', 6], 701: ['Centro Eta', 'OBRA', 7],
  801: ['Centro Teta', 'OBRA', 8], 901: ['Centro Iota', 'OBRA', 9], 1001: ['Centro Kapa', 'OBRA', 10], 1101: ['Centro Lambda', 'OBRA', 11],
  1: ['Escritorio Central', 'ADM', null], 2: ['Matriz', 'ADM', null], 3: ['Equipamentos', 'EQUIP', null],
  4: ['Obra antiga sem contrato', 'OBRA', null], 5: ['Centro miúdo', 'OBRA', null],
}

let mid = 0
const med = []
const medir = (k, m, tipo, valor, extra = {}) => {
  const id = ++mid, liq = Math.round(valor * 93) / 100
  const e = { status: 'Lançada', rec: 0, ult: null, ret: Math.round(valor * 5) / 100, est: 0, pend: undefined, bm: id, ...extra }
  const linha = [k, id, e.bm, tipo, m, valor, e.status, e.rec, e.ult, liq, e.ret, e.est]
  linha.push(e.pend === null ? null : e.pend ?? Math.round((liq - e.rec) * 100) / 100)
  med.push(linha)
  return id
}
// contrato 1: começou antes de jan/25; nota paga, parte paga e aberta; retenção pela regra e sem regra
medir(1, '2024-10', 'M', 410000.5, { rec: 381000, ult: '2024-12-20', pend: 0 })
medir(1, '2024-11', 'M', 395000, { rec: 367000, ult: '2025-01-15', pend: 0 })
for (const [i, m] of entre('2025-01', '2026-10').entries())
  medir(1, m, 'M', sorteio(280000, 460000), i < 15
    ? { rec: sorteio(250000, 330000), ult: `${m}-28`, pend: 0, est: i % 4 === 0 ? 1 : 0, ret: i % 7 === 3 ? null : sorteio(9000, 21000) }
    : { status: i % 2 ? 'Protocolo' : '', pend: i === 17 ? null : undefined, est: i % 3 === 0 ? 1 : 0, ret: i === 18 ? null : sorteio(9000, 21000) })
medir(1, '2025-08', 'R', 90000.25, { rec: 83000, ult: '2025-12-02', pend: 0 })
medir(1, '2026-09', 'R', 61000, { bm: null })
// contrato 2: o maior; em nov/26 quase nada lançado (a Econômica recua um mês)
for (const m of entre('2025-03', '2026-10')) medir(2, m, 'M', sorteio(900000, 1500000), { rec: m < '2026-06' ? sorteio(800000, 1300000) : 0, ult: m < '2026-06' ? `${m}-27` : null })
medir(2, '2026-11', 'M', 15000)
medir(2, '2026-04', 'R', 240000)
// contrato 3: margem alta e faturado por terceiro
for (const m of entre('2026-01', '2026-10')) medir(3, m, 'M', sorteio(180000, 220000), { est: 1 })
// contrato 5: parou de medir
for (const m of entre('2025-02', '2025-09')) medir(5, m, 'M', sorteio(90000, 120000), { rec: 85000, ult: `${m}-25`, pend: 0 })
// contrato 6: finalizada com saldo antigo; contrato 7: suspensa, acima do contrato
for (const m of entre('2025-01', '2025-12')) medir(6, m, 'M', sorteio(100000, 160000), { rec: m < '2025-10' ? 95000 : 0, ult: m < '2025-10' ? `${m}-22` : null })
for (const m of entre('2025-05', '2025-08')) medir(7, m, 'M', 560000.1, { rec: 520000, ult: `${m}-20`, pend: 0 })
medir(8, '2026-05', 'M', 130000)
medir(10, '2026-02', 'R', 50000)
for (const m of entre('2026-06', '2026-10')) medir(10, m, 'R', 12000)

const eco = [], pago = [], rec = [], forn = []
const gasto = (sk, m, escala) => {
  const e = (grupo, cat, tipo, v, ic = 0, ret = 0, nf = 0) => eco.push([sk, m, grupo, cat, tipo, ic, ret, v, nf])
  const p = (grupo, cat, v, ret = 0, sub = '') => pago.push([sk, m, grupo, cat, ret, v, sub])
  e('CUSTO_OBRA', 'INSUMOS', 'Cimento', sorteio(20000, 60000) * escala)
  e('CUSTO_OBRA', 'INSUMOS', 'Brita', sorteio(5000, 20000) * escala, 1)
  e('CUSTO_OBRA', 'MAO DE OBRA', '', sorteio(15000, 45000) * escala)
  e('CUSTO_OBRA', 'EQUIPAMENTOS', 'Locação', sorteio(3000, 15000) * escala, +(semente % 2 === 0))
  e('CUSTO_OBRA', 'SUBEMPREITEIROS', 'Empreita', sorteio(2000, 12000) * escala)
  e('CUSTO_OBRA', 'OUTRAS DESPESAS', 'Diversos', sorteio(500, 4000) * escala)
  p('CUSTO_OBRA', 'INSUMOS', sorteio(18000, 55000) * escala, 0, 'Cimento')
  p('CUSTO_OBRA', 'MAO DE OBRA', sorteio(15000, 45000) * escala)
  p('CUSTO_OBRA', 'EQUIPAMENTOS', sorteio(3000, 14000) * escala, 0, 'Locação')
  p('CUSTO_OBRA', 'IMPOSTOS E TAXAS', sorteio(100, 900) * escala, 0, 'Taxas')
}
const arred = () => { for (const r of eco) r[7] = Math.round(r[7] * 100) / 100; for (const r of pago) r[5] = Math.round(r[5] * 100) / 100 }
for (const m of meses) {
  if (m >= '2025-01') gasto(101, m, 2.2), gasto(102, m, 0.4)
  if (m >= '2025-02') gasto(201, m, 6.5)
  if (m >= '2026-01') gasto(301, m, 0.5)
  if (m <= '2025-10') gasto(501, m, 0.7), gasto(601, m, 0.9), gasto(701, m, 2)
  if (m >= '2026-03') gasto(801, m, 0.6), gasto(1101, m, 0.3)
  if (m >= '2026-02') gasto(1001, m, 0.1)
  gasto(1, m, 1.2); gasto(2, m, 0.3); gasto(3, m, 0.8)
  if (m <= '2025-06') gasto(4, m, 0.2)
  eco.push([5, m, 'CUSTO_OBRA', 'INSUMOS', 'Miudeza', 0, 0, 12.5, 0])
}
// custo antes da primeira medição, impostos lançados na nota, não-obra e retirada
eco.push([201, '2025-01', 'CUSTO_OBRA', 'INSUMOS', 'Mobilização', 0, 0, 900.4, 0])
for (const m of ['2025-06', '2026-02', '2026-08']) eco.push([101, m, 'CUSTO_OBRA', 'IMPOSTOS E TAXAS', 'Guia', 0, 0, 14000.37, 1])
eco.push([201, '2026-03', 'CUSTO_OBRA', 'IMPOSTOS E TAXAS', 'Guia', 0, 0, 900000.5, 1])
eco.push([201, '2026-05', 'CUSTO_OBRA', 'IMPOSTOS E TAXAS', '', 0, 0, 7000, 0])
eco.push([301, '2026-09', 'NAO_OBRA', 'ADIANTAMENTO', 'Adiantamento', 0, 0, 450000, 0])
for (const m of ['2025-04', '2026-07']) {
  eco.push([1, m, 'NAO_OBRA', 'FINANCEIRO', 'Parcela', 0, 0, 210000.1, 0], [3, m, 'NAO_OBRA', 'FINANCEIRO', 'Parcela', 0, 0, 80000, 0])
  eco.push([3, m, 'NAO_OBRA', 'INVESTIMENTO', 'Máquina', 0, 0, 300000, 0], [2, m, 'CUSTO_OBRA', 'OUTRAS DESPESAS', 'Retirada', 0, 1, 120000, 0])
  pago.push([1, m, 'NAO_OBRA', 'FINANCEIRO', 0, 200000.1, ''], [3, m, 'NAO_OBRA', 'FINANCEIRO', 0, 75000, ''])
  pago.push([3, m, 'NAO_OBRA', 'INVESTIMENTO', 0, 290000, ''], [2, m, 'NAO_OBRA', 'ADIANTAMENTO', 0, 40000, ''], [2, m, 'CUSTO_OBRA', 'OUTRAS DESPESAS', 1, 110000, ''])
  pago.push([2, m, 'CUSTO_OBRA', 'IMPOSTOS E TAXAS', 0, 66000.33, 'Guias'])
}
arred()
for (const x of med.filter(m => m[7] > 0 && m[4] >= '2025-01')) {
  const sk = x[0] * 100 + 1, ult = x[8].slice(0, 7)
  if (ult <= '2026-11') rec.push([sk, ult, x[7]])
}
rec.push([101, '2026-11', 120000.55], [201, '2026-11', 90000], [4, '2025-03', 5000], [901, '2024-12', 1])
rec.push([1001, '2026-08', 300000], [701, '2026-10', 4000])
const nomes = ['CONSTRUTORA ALICERCE LTDA', 'FOLHA DE PAGAMENTO 10', 'V2 ENGENHARIA', ...Array.from({ length: 13 }, (_, i) => `Fornecedor inventado ${i + 1}`)]
for (const sk of [101, 102, 201, 301, 601]) for (const [i, n] of nomes.entries()) for (const m of ['2025-05', '2026-04', '2026-09'])
  if ((i + sk) % 3 !== 0) forn.push([sk, m, n, i % 2 ? 'Insumos' : 'Serviços', sorteio(600, 90000)])

const eventos = [
  [101, '2025-12', 21, 'REAJUSTE', 83000, 'LIQUIDO', 'G90', 83000, 'ok'],
  [101, '2025-02', 3, 'MEDICAO', 300000, 'LIQUIDO', 'G90', 300000, 'ok'],
  [601, '2025-06', 90, 'MEDICAO', 95000, 'BRUTO', null, null, 'bloqueado'],
  [501, '2025-03', 80, 'REAJUSTE', 4000, 'LIQUIDO', 'INF', 4000, 'ok'],
  [1001, '2026-08', 120, 'REAJUSTE', 46000, 'LIQUIDO', 'INF', 46000, 'ok'],
]
const eventos_agg = [[101, '2025-12', 'REAJUSTE', 83000], [101, '2025-02', 'MEDICAO', 300000], [1001, '2026-08', 'REAJUSTE', 300000]]
const conciliacao = [
  [101, '2025-02', 300000, 300000, 0, 0, []],
  [701, '2026-10', 3000, 4000, -1000, 1, ['recebido por evento diferente do caixa']],
]
const estoque = [[1, 1, 125000.4, '2026-11'], [2, 1, 0, '2026-09'], [3, 2, 0, null], [4, 3, 48000, '2026-10'], [5, 6, 999, '2026-11'], [6, 8, 5000, '2026-11']]
const apagar = { 101: [220000.2, 35000], 102: [900, 0], 201: [1500000, 0], 601: [12000, 12000], 1: [380000, 1000], 2: [90000, 0] }

const dados = { hoje: '2026-12-03', restrito: false, contratos, centros, med, eco, pago, rec, apagar, forn, centros_excluidos: ['Centro fora'], eventos, eventos_agg, conciliacao, estoque }

// ---------- leitura do que a tela escreveu ----------
instalar()
const m = await import(pathToFileURL(join(destino, 'desenho.ts')))
const t = n => n?.textContent ?? ''
const dica = (raizTela, alvo) => {
  const ouvinte = alvo.ouvintes?.pointermove
  if (!ouvinte) return null
  ouvinte({ clientX: 0, clientY: 0 })
  return raizTela.querySelector('#tt').children.map(n => n.classList.contains('r') ? `${t(n.children[0])}|${t(n.children[1])}` : t(n))
}
const dicas = (r, id) => r.querySelector('#' + id).todos().map(n => dica(r, n)).filter(Boolean)
const cartoes = (r, p, n) => Array.from({ length: n }, (_, i) => {
  const e = r.querySelector(`#${p}${i + 1}`)
  return {
    rot: t(e.querySelector('.rot')), val: t(e.querySelector('.val')), ctx: t(e.querySelector('.ctx')),
    tom: e.classList.contains('neg') ? 'neg' : e.classList.contains('av') ? 'av' : '', titulo: e.title ?? '',
  }
})
const celulas = linha => linha.children.map(t)
const secao = (tabela, tag) => tabela.children.find(n => n.tag === tag)?.children ?? []
const tabela = (r, id) => {
  const tb = r.querySelector('#' + id).querySelector('table')
  return {
    cabecalho: celulas(secao(tb, 'thead')[0]),
    linhas: secao(tb, 'tbody').map(l => ({
      celulas: celulas(l), dica: dica(r, l), titulo: l.title ?? '',
      nome: t(l.children[0].querySelector('.nm')?.children[0]) || null,
      marcas: l.children[0].querySelectorAll('span').filter(s => s.classList.contains('alerta') || s.classList.contains('info')).map(t),
      naoConfiavel: !!l.children[0].querySelector('.alerta')?.classList.contains('g'),
      barra: l.querySelector('.dv') ? { estilo: l.querySelector('i') && l.querySelectorAll('i').at(-1).style.cssText, neutra: l.querySelectorAll('i').at(-1).classList.contains('nc') } : null,
    })),
    total: secao(tb, 'tfoot').length ? celulas(secao(tb, 'tfoot')[0]) : [],
  }
}
const nota = (r, id) => t(r.querySelector('#' + id))
const comum = r => ({ manchete: nota(r, 'manchete'), periodo: nota(r, 't-per') })
const lista = r => ({ ...comum(r), cartoes: cartoes(r, 'rm', 5), titulo: nota(r, 't-rank'), nota: nota(r, 'n-rank'), tabela: tabela(r, 'rank') })
const finalizadas = r => ({ ...comum(r), cartoes: cartoes(r, 'rm', 5), titulo: nota(r, 't-final'), tabela: tabela(r, 'final') })
const geral = r => ({
  ...comum(r), cartoes: cartoes(r, 'rm', 5), titulo: nota(r, 't-dre'), sub: nota(r, 's-dre'), nota: nota(r, 'n-geral'), tituloMeses: nota(r, 't-gm'),
  cascata: dicas(r, 'p-dre'), meses: dicas(r, 'p-gm'), outros: tabela(r, 'outros'),
})
const detalhe = r => ({
  ...comum(r), titulo: nota(r, 'titulo'), cartoes: cartoes(r, 'rd', 7),
  ficha: r.querySelector('#cabobra').querySelectorAll('.t-pill').concat(r.querySelector('#cabobra').querySelectorAll('.i')).map(t),
  avisos: r.querySelector('#avobra').hidden ? [] : r.querySelector('#avobra').childNodes.filter(n => n.tag !== 'br').map(t),
  curva: { titulo: nota(r, 't-curva'), legendas: r.querySelector('#leg-curva').children.map(t), dicas: dicas(r, 'p-curva') },
  categorias: {
    titulo: nota(r, 't-cats'), nota: nota(r, 'n-cats'),
    linhas: r.querySelector('#cats').children.map(l => ({ sub: l.classList.contains('sub'), titulo: l.title ?? '', nome: t(l.children[0]), valor: t(l.children[2]), pct: t(l.children[3]) })),
  },
  caixa: { titulo: nota(r, 't-caixa'), sub: nota(r, 's-caixa'), dicas: dicas(r, 'p-caixa') },
  fornecedores: {
    sub: nota(r, 's-forn'),
    linhas: r.querySelector('#forn').children.filter(l => l.classList.contains('r')).map(l => ({ titulo: l.title, valor: t(l.querySelector('b')), pct: t(l.children[3]), nome: t(l.children[0].childNodes[0]), grupo: !!l.querySelector('.tg') })),
  },
  medicoes: { titulo: nota(r, 't-meds'), sub: nota(r, 's-meds'), tabela: tabela(r, 'meds') },
})

const TIPOS = ['eco', 'fin'], PERIODOS = ['tudo', 'ano', 'ant', '12m', 'livre']
function montar(d, estado) {
  const r = raiz()
  m.montarResultado(r, d, { ...m.estadoInicialResultado(), ...estado, abertas: new Set(estado.abertas ?? []) })
  return r
}
const ocultos = new Set(dados.contratos.filter(k => k[9] === 0).map(k => k[0]))
const visiveis = m.filtrarOcultos(dados, ocultos, false)
const faixa = per => per === 'livre' ? { de: '2025-04', ate: '2026-05' } : {}
const cenarios = []
const acrescentar = (nome, base, estado, ler) => cenarios.push({ nome, base, ...estado, web: ler(montar(base === 'tudo' ? dados : base === 'restrito' ? restrito : base === 'legado' ? legado : visiveis, estado)) })

const meusCentros = Object.fromEntries(Object.entries(centros).filter(([, x]) => x[2] !== null))
const filtrar = L => L.filter(x => String(x[0]) in meusCentros)
const restrito = { ...dados, restrito: true, centros: meusCentros, eco: filtrar(eco), pago: filtrar(pago), rec: filtrar(rec), forn: filtrar(forn) }
const { eventos_agg: _a, conciliacao: _c, ...legado } = visiveis

for (const tipo of TIPOS) for (const per of PERIODOS) {
  const estado = { tipo, per, ...faixa(per) }
  acrescentar(`${tipo} obras ${per}`, 'visiveis', { ...estado, vista: 'obras' }, lista)
  acrescentar(`${tipo} final ${per}`, 'visiveis', { ...estado, vista: 'final' }, finalizadas)
  acrescentar(`${tipo} geral ${per}`, 'visiveis', { ...estado, vista: 'geral' }, geral)
}
for (const tipo of TIPOS) {
  acrescentar(`${tipo} obras todas`, 'tudo', { tipo, vista: 'obras', per: 'tudo' }, lista)
  acrescentar(`${tipo} obras restrito`, 'restrito', { tipo, vista: 'obras', per: 'ano' }, lista)
  acrescentar(`${tipo} obras legado`, 'legado', { tipo, vista: 'obras', per: 'tudo' }, lista)
}
const abertas = ['INSUMOS', 'IMPOSTOS E TAXAS', 'EQUIPAMENTOS', 'PROPRIO']
for (const tipo of TIPOS) for (const obra of [1, 2, 3, 5, 6, 7, 10, 11]) for (const [per, curva] of [['tudo', 'acum'], ['ano', 'mes']])
  acrescentar(`${tipo} obra ${obra} ${per}`, 'visiveis', { tipo, vista: 'obras', per, obra, curva, abertas }, detalhe)
acrescentar('eco obra 1 restrito', 'restrito', { tipo: 'eco', obra: 1, per: 'tudo', curva: 'mes', abertas }, detalhe)
acrescentar('fin obra 1 12m', 'visiveis', { tipo: 'fin', obra: 1, per: '12m', curva: 'acum' }, detalhe)
acrescentar('eco obra 2 livre', 'visiveis', { tipo: 'eco', obra: 2, per: 'livre', curva: 'acum', ...faixa('livre') }, detalhe)

const saida = fileURLToPath(new URL('../Dados/resultado.json', import.meta.url))
writeFileSync(saida, JSON.stringify({ dados, cenarios }))
console.log(cenarios.length, 'cenários;', med.length, 'medições;', eco.length, 'lançamentos econômicos')
