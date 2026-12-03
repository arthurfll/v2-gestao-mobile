// Gera tests/Dados/folha.json: dados sintéticos + o que o desenho.ts ORIGINAL da web calcula com eles.
// Uso: node tests/Paridade/gerar-folha.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { instalar, raiz } from './dom-minimo.mjs'

const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const paginas = join(web, 'frontend', 'src', 'paginas')
mkdirSync(join(tmp, 'folha'), { recursive: true })
copyFileSync(join(paginas, 'contratos', 'modelo.ts'), join(tmp, 'modelo.ts'))
writeFileSync(join(tmp, 'folha', 'desenho.ts'), readFileSync(join(paginas, 'folha', 'desenho.ts'), 'utf8')
  .replace("'../contratos/modelo'", "'../modelo.ts'")
  .replace("'../relatorio/layout'", "'./layout.ts'")
  .replace("import type { Retrato } from './relatorio'", 'type Retrato = any'))
// só o leitor de cartões, igual ao da web
const layout = readFileSync(join(paginas, 'relatorio', 'layout.ts'), 'utf8')
const leitor = layout.slice(layout.indexOf('export function lerCartoes')).split(/\r?\n/)
writeFileSync(join(tmp, 'folha', 'layout.ts'), "const CRITICO = 'critico', AVISO = 'aviso'\ntype Cartao = any\n"
  + leitor.slice(0, leitor.indexOf('}') + 1).join('\n') + '\n')

// ---------- dados inventados, determinísticos ----------
let semente = 7
const sorteio = (min, max) => { semente = (semente * 48271) % 2147483647; return Math.round((min + (semente / 2147483647) * (max - min)) * 100) / 100 }
const HOJE = '2026-12-03'
const meses = []
for (let a = 2025; a <= 2026; a++) for (let m = 1; m <= 12; m++) meses.push(`${a}-${String(m).padStart(2, '0')}`)
const centros = [['Escritório Central', 'ADM'], ['Matriz', 'ADM'], ['Equipamentos', 'EQUIP'], ['Manutenção de Obras', 'MANUT'],
  ['Obra Modelo Norte', 'OBRA'], ['Obra Modelo Sul', 'OBRA'], ['Areninha Exemplo', 'OBRA']]
const contratos = [['Consorcio Teste', 'Obra Modelo Norte'], ['Consorcio Teste', 'Obra Modelo Sul']]
const grupo = c => (contratos.find(k => k[1] === c) || [c])[0]
const D = { hoje: HOJE, mes: [], folha_centro: [], contrato_centro: contratos, medido: [], a_pagar: [], lanc: [], centros_excluidos: ['Centro Fora'], d13: { 2025: [210000, 260000], 2026: [0, 0] } }
const soma = {}
const por = (m, cat, loc, v) => { const k = [m, cat, loc].join('|'); soma[k] = Math.round(((soma[k] || 0) + v) * 100) / 100 }
for (const m of meses) {
  for (const [c, loc] of centros) {
    const furo = m === '2025-03'
    const lancamentos = []
    const add = (cat, v, hist = 'PAGAMENTO FICTICIO') => lancamentos.push([cat, v, hist])
    if (loc === 'ADM') { add('F_SAL_ADM', sorteio(60000, 90000)); add('ADM_OUTRAS', sorteio(9000, 20000)); add('E_INSS', sorteio(40000, 80000)); add('E_FGTS', sorteio(8000, 14000)); add('BENEF', sorteio(3000, 6000))
      if (m.endsWith('-06')) add('ADM_UNICO', sorteio(30000, 40000)) }
    else if (loc === 'EQUIP') { add('FROTA', sorteio(20000, 50000)); add('F_SAL_OBRA', sorteio(9000, 12000)) }
    else {
      add('F_SAL_OBRA', furo ? sorteio(500, 900) : sorteio(70000, 140000)); add('TERCEIRIZADO', sorteio(8000, 20000))
      add('E_INSS', (m === '2026-09' ? sorteio(500, 800) : sorteio(15000, 30000))); add('E_FGTS', sorteio(5000, 9000))
      if (c === 'Obra Modelo Sul') add('F_RESCISAO', sorteio(4000, 25000))
    }
    if (m.endsWith('-11') || m.endsWith('-12')) add('F_13_FERIAS', sorteio(20000, 45000), '13 SALARIO 2A PARCELA')
    if (m === '2026-06') add('F_13_FERIAS', sorteio(20000, 30000), 'PRIMEIRA PARCELA 13 SALARIO')
    if (m === '2025-12' && loc === 'OBRA') add('PLR', sorteio(30000, 40000))
    if (c === 'Matriz') { add('PARCEL_RFB', sorteio(10000, 12000)); add('PROC_TRAB', sorteio(1000, 9000)); add('DEP_RECURSAL', sorteio(1000, 5000)); add('RETIRADA', sorteio(20000, 30000)); add('RECEBIDO', sorteio(1500000, 2500000)) }
    for (const [cat, v, hist] of lancamentos) {
      if (m + '-01' > HOJE) continue
      por(m, cat, loc, v)
      if (cat.startsWith('F_') || ['TERCEIRIZADO', 'PLR', 'E_INSS', 'E_FGTS'].includes(cat)) D.folha_centro.push([m, c, cat, v])
      if (cat !== 'RECEBIDO') D.lanc.push([m + '-02', cat, loc, c, 'Fornecedor Fictício', v, hist, 'Informakon'])
    }
  }
  if (m + '-01' <= HOJE) {
    D.medido.push([m, 'Consorcio Teste', sorteio(900000, 1600000)], [m, 'Areninha Exemplo', sorteio(90000, 200000)])
  }
}
D.mes = Object.entries(soma).map(([k, v]) => [...k.split('|'), v])
D.a_pagar = [['2026-11', 'F_13_FERIAS', 40000, '2026-11-30'], ['2026-12', 'F_13_FERIAS', 55000, '2026-12-20'], ['2026-10', 'E_INSS', 18500.55, '2026-10-20']]

// ---------- roda o desenho original para cada filtro ----------
instalar()
const { montarFolha } = await import(pathToFileURL(join(tmp, 'folha', 'desenho.ts')).href)
const filtros = [
  {}, { ano: '2025' }, { ano: '2026' }, { tipo: 'ENC' }, { tipo: 'NR' }, { tipo: 'F_RESCISAO' },
  { local: 'OBRA' }, { local: 'ADM', tipo: 'ENC' }, { obra: 'Consorcio Teste' }, { obra: 'Consorcio Teste', tipo: 'F_SAL_OBRA', ano: '2025' },
]
const semVencido = { ...D, a_pagar: D.a_pagar.slice(0, 2) }
const rodar = (dados, f) => {
  const r = raiz(), saida = {}
  montarFolha(r, dados, () => {}, saida)
  const mudar = (id, v) => { const s = r.querySelector('#' + id); s.value = v; s.onchange() }
  if (f.ano) mudar('f-ano', f.ano)
  if (f.tipo) mudar('f-tipo', f.tipo)
  if (f.local) mudar('f-local', f.local)
  if (f.obra) mudar('f-obra', f.obra)
  const retrato = saida.retrato()
  const obras = r.querySelector('#obras').childNodes.filter(n => n.classList.contains('l'))
  return { filtro: f, retrato, selos: obras.map(l => ({ texto: l.textContent, alto: l.childNodes.at(-1).classList.contains('al') })) }
}
const casos = filtros.map(f => rodar(D, f))
casos.push({ ...rodar(semVencido, {}), semVencido: true })
const destino = fileURLToPath(new URL('../Dados/folha.json', import.meta.url))
mkdirSync(fileURLToPath(new URL('../Dados/', import.meta.url)), { recursive: true })
writeFileSync(destino, JSON.stringify({ dados: D, casos }))
console.log(casos[0].retrato.manchete)
for (const c of casos[0].retrato.cartoes) console.log(c.rot, '|', c.val, '|', c.ctx, '|', c.cor ?? '')
