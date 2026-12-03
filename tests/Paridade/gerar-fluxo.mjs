// Gera tests/Dados/fluxo.json: dados sintéticos + o que o desenho.ts ORIGINAL da web escreve com eles.
// Uso: node tests/Paridade/gerar-fluxo.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { instalar, raiz } from './dom-fluxo.mjs'

const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const paginas = join(web, 'frontend', 'src', 'paginas')
mkdirSync(join(tmp, 'fluxo'), { recursive: true })
copyFileSync(join(paginas, 'contratos', 'modelo.ts'), join(tmp, 'modelo.ts'))
writeFileSync(join(tmp, 'fluxo', 'desenho.ts'), readFileSync(join(paginas, 'fluxo', 'desenho.ts'), 'utf8')
  .replace("'../../conferir'", "'./conferir.ts'")
  .replace("'../contratos/modelo'", "'../modelo.ts'")
  .replace("'../relatorio/layout'", "'./layout.ts'")
  .replace("import type { Matriz, Retrato } from './relatorio'", 'type Matriz = any; type Retrato = any'))
writeFileSync(join(tmp, 'fluxo', 'conferir.ts'), 'export function botaoConferir(..._: unknown[]) {}\n')
// só o leitor de cartões, igual ao da web
const layout = readFileSync(join(paginas, 'relatorio', 'layout.ts'), 'utf8')
const leitor = layout.slice(layout.indexOf('export function lerCartoes')).split(/\r?\n/)
writeFileSync(join(tmp, 'fluxo', 'layout.ts'), "const CRITICO = 'critico', AVISO = 'aviso'\ntype Cartao = any\n"
  + leitor.slice(0, leitor.indexOf('}') + 1).join('\n') + '\n')

// ---------- dados inventados, determinísticos ----------
let semente = 31
const acaso = () => { semente = (semente * 48271) % 2147483647; return semente / 2147483647 }
const valor = (min, max) => Math.round((min + acaso() * (max - min)) * 100) / 100
const um = lista => lista[Math.floor(acaso() * lista.length)]
const HOJE = '2026-12-03'
const dia = (inicio, fim) => new Date(Date.parse(inicio + 'T12:00:00Z') + Math.floor(acaso() * (Date.parse(fim + 'T12:00:00Z') - Date.parse(inicio + 'T12:00:00Z') + 864e5) / 864e5) * 864e5).toISOString().slice(0, 10)
const obras = ['Obra Modelo Norte', 'Obra Modelo Sul', 'Areninha Exemplo', 'Matriz', 'Escritório Central', 'Equipamentos', 'Pavimentação da Rodovia Teste']
const grupos = ['Materiais de Construção', 'Despesas Gerais', 'Tributos', 'Emprestimos Bancarios', 'Imobilizado', 'Pessoal', 'Investimento em Imóveis', 'Sem classificação']
const subs = ['Materiais básicos', 'Manutenção', 'Impostos', 'Parcelas', 'Veículos', 'Salários', '']
const fornecedores = [['11111111', 'PEDREIRA FICTICIA LTDA', 'pj'], ['22222222', 'ASFALTO EXEMPLO S.A.', 'pj'], ['33333333333', 'PRESTADOR EXEMPLO', 'pf'],
  ['N:FOLHA DE PAGAMENTO FICTICIA', 'FOLHA DE PAGAMENTO FICTICIA', 'folha'], ['44444444', 'RECEITA INVENTADA', 'imposto'], ['55555555', 'BANCO FICTICIO', 'banco'],
  ['66666666666', 'SOCIO INVENTADO', 'socios'], ['N:CUPONS FISCAIS', 'CUPONS FISCAIS', 'cupom'], ['77777777', 'POSTO MODELO', 'pj'], ['88888888', 'ADIANTADA LTDA', 'adiant']]
for (let i = 0; i < 24; i++) fornecedores.push([String(90000000 + i), `FORNECEDOR NUMERO ${i + 1}`, 'pj'])
const grupoDe = { folha: 'Pessoal', imposto: 'Tributos', banco: 'Emprestimos Bancarios', socios: 'Despesas Gerais' }
const p = []
for (let i = 0; i < 900; i++) {
  const [k, , tipo] = um(fornecedores)
  const d = i % 8 === 0 ? dia('2026-11-01', HOJE) : dia('2025-01-01', HOJE)
  const g = grupoDe[tipo] ?? um(['Materiais de Construção', 'Despesas Gerais', 'Imobilizado', 'Investimento em Imóveis', 'Sem classificação', 'Materiais de Construção'])
  p.push([d, valor(50, i % 29 === 0 ? 400000 : 30000), k, Math.floor(acaso() * obras.length), grupos.indexOf(g), Math.floor(acaso() * subs.length),
    acaso() < .35 ? 'G' : 'I', tipo, '', String(5000 + i), `PAGAMENTO FICTICIO ${i}`])
}
const clientes = ['Prefeitura Fictícia', 'PREFEITURA FICTICIA', 'Secretaria de Exemplo', 'Cliente Modelo', '']
const e = []
for (let i = 0; i < 220; i++) {
  const t = i % 13 === 0 ? 'emprest' : i % 7 === 0 ? 'outra' : 'obra'
  const d = i % 8 === 0 ? dia('2026-11-01', HOJE) : dia('2025-01-01', HOJE)
  e.push([d, valor(1000, t === 'emprest' ? 600000 : 160000), t, t === 'emprest' ? 'Emprestimos Bancarios' : 'Receitas',
    um([...obras.slice(0, 3), 'Matriz', '']), acaso() < .35 ? 'G' : 'I', `RECEBIMENTO FICTICIO ${i}`, t === 'emprest' ? um(['BANCO FICTICIO', '']) : um(clientes)])
}
const f = {}
for (const [k, n] of fornecedores) f[k] = { n, outros: k === '11111111' ? ['PEDREIRA FICTICIA FILIAL', 'PEDREIRA FICTICIA LTDA'] : [], ab: k.startsWith('1') ? 84000.5 : 0, venc: k.startsWith('1') ? 12000 : 0 }
const D = { hoje: HOJE, p, e, f, obras, grupos, subs, centros_excluidos: ['Centro Fora'], erp_atualizado: null }

// ---------- roda o desenho original: cada caso é uma sequência de toques ----------
instalar()
const { montarFluxo } = await import(pathToFileURL(join(tmp, 'fluxo', 'desenho.ts')).href)

const casos = [
  [], [['ano', '2025']], [['ano', 'todos']],
  [['mes', 'mar']], [['mes', 'dez']], [['tri', '2º']], [['livre', '2026-02-10', '2026-04-20']], [['ano', '2025'], ['tri', '4º']],
  [['obra', '__obras']], [['obra', '__estr']], [['obra', 'Obra Modelo Sul']],
  [['tipo', 'banco']], [['grupo', 'Materiais de Construção']], [['erp', 'G90']], [['erp', 'Informakon'], ['ano', '2025']],
  [['ben', 'PEDREIRA FICTICIA LTDA']], [['modo', 'Obra']], [['modo', 'Beneficiário']], [['niv', '2']], [['niv', '4']],
  [['modo', 'Obra'], ['niv', '3']], [['modo', 'Beneficiário'], ['niv', '3'], ['mes', 'jun']],
  [['mesd', 'mar']], [['mesd', 'dez'], ['niv', '2']], [['acum', 'Só operacional']], [['ant']], [['ano', 'todos'], ['modo', 'Obra']],
]
const ids = { ano: 's-ano', erp: 's-erp', modo: 's-modo', niv: 's-niv', mesd: 's-mesd', acum: 's-acum', mes: 'p-ms', tri: 'p-tr' }
const botao = (no, rotulo) => {
  const b = no.childNodes.find(c => c.textContent === rotulo || (rotulo === 'todos' && c.textContent === 'Todos'))
  if (!b) throw new Error('sem botão ' + rotulo)
  b.onclick()
}
const rodar = passos => {
  const r = raiz(), saida = {}
  montarFluxo(r, D, () => {}, () => {}, saida)
  const $ = id => r.querySelector('#' + id)
  for (const [oque, a, b] of passos) {
    if (ids[oque]) botao($(ids[oque]), a)
    else if (oque === 'livre') { $('p-de').value = a; $('p-ate').value = b; $('p-de').onchange() }
    else if (oque === 'ant') { $('c-ant').checked = true; $('c-ant').onchange() }
    else if (oque === 'ben') { $('busca').value = a; $('busca').onchange() }
    else { const s = $('f-' + oque); s.value = a; s.onchange() }
  }
  const dica = no => { no.ouvintes.pointermove({ clientX: 0, clientY: 0 }); return $('tt').childNodes.map(n => n.textContent) }
  const dicas = id => $(id).todos().filter(n => n.tag === 'rect' && n.atributos.fill === 'transparent' && n.ouvintes.pointermove).map(dica)
  const retrato = saida.retrato(true)
  const tabela = r.querySelector('#mx table.m')
  // gaveta: o total da primeira linha da matriz
  const primeira = tabela.tBodies[0].rows[0]
  const total = primeira?.cells.find(c => c.className.startsWith('tot'))
  let gaveta = null
  if (total?.onclick) {
    total.onclick()
    gaveta = { titulo: $('g-t').textContent, mais: $('g-mais').textContent, linhas: $('g-tb').childNodes.slice(0, 12).map(tr => tr.cells.map(c => c.textContent)) }
  }
  const caso = {
    passos, retrato, unidade: $('s-unid').textContent, tituloA: $('t-a').textContent, tituloB: $('t-b').textContent,
    mensal: dicas('p-a'), acumulado: dicas('p-b'), gaveta,
  }
  if (passos.some(x => x[0] === 'ben')) {
    const ficha = $('ficha')
    caso.ficha = {
      sub: ficha.childNodes[1].textContent,
      quadros: ficha.childNodes[2].childNodes.map(q => q.childNodes.map(n => n.textContent)),
      obras: ficha.childNodes[6].childNodes.map(l => l.childNodes.map(n => n.textContent)),
      tipos: ficha.childNodes[8].childNodes.map(l => l.childNodes.map(n => n.textContent)),
    }
  }
  return caso
}
const saidas = casos.map(rodar)
mkdirSync(fileURLToPath(new URL('../Dados/', import.meta.url)), { recursive: true })
writeFileSync(fileURLToPath(new URL('../Dados/fluxo.json', import.meta.url)), JSON.stringify({ dados: D, casos: saidas }))
const c = saidas[0]
console.log(saidas.length, 'casos ·', c.retrato.manchete)
for (const k of c.retrato.cartoes) console.log(k.rot, '|', k.val, '|', k.ctx, '|', k.cor ?? '')
console.log(c.retrato.matriz.cabecalho.join(' | '))
for (const l of c.retrato.matriz.linhas.slice(0, 8)) console.log(l.celulas.join(' | '))
for (const l of c.retrato.matriz.rodape) console.log(l.join(' | '))
console.log(c.gaveta?.titulo); console.log(c.mensal[0].join(' / ')); console.log(c.acumulado[0].join(' / '))
console.log(JSON.stringify(saidas[15].ficha))
