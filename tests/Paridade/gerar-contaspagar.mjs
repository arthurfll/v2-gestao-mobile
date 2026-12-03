// Gera tests/Dados/contaspagar.json: dados sintéticos + o que o desenho.ts ORIGINAL da web escreve com eles.
// Uso: node tests/Paridade/gerar-contaspagar.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { instalar, raiz } from './dom-contaspagar.mjs'

const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const paginas = join(web, 'frontend', 'src', 'paginas')
mkdirSync(join(tmp, 'contaspagar'), { recursive: true })
copyFileSync(join(paginas, 'contratos', 'modelo.ts'), join(tmp, 'modelo.ts'))
writeFileSync(join(tmp, 'contaspagar', 'desenho.ts'), readFileSync(join(paginas, 'contaspagar', 'desenho.ts'), 'utf8')
  .replace("'../../conferir.ts'", "'./conferir.ts'")
  .replace("'../contratos/modelo.ts'", "'../modelo.ts'")
  .replace("'../relatorio/layout.ts'", "'./layout.ts'")
  .replace("import type { Retrato } from './relatorio.ts'", 'type Retrato = any'))
writeFileSync(join(tmp, 'contaspagar', 'conferir.ts'), 'export function botaoConferir(..._: unknown[]) {}\n')
// só o leitor de cartões, igual ao da web
const layout = readFileSync(join(paginas, 'relatorio', 'layout.ts'), 'utf8')
const leitor = layout.slice(layout.indexOf('export function lerCartoes')).split(/\r?\n/)
writeFileSync(join(tmp, 'contaspagar', 'layout.ts'), "const CRITICO = 'critico', AVISO = 'aviso'\ntype Cartao = any\n"
  + leitor.slice(0, leitor.indexOf('}') + 1).join('\n') + '\n')

// ---------- dados inventados, determinísticos ----------
let semente = 19
const acaso = () => { semente = (semente * 48271) % 2147483647; return semente / 2147483647 }
const valor = (min, max) => Math.round((min + acaso() * (max - min)) * 100) / 100
const um = lista => lista[Math.floor(acaso() * lista.length)]
const HOJE = '2026-12-03'                                     // quinta-feira
const mais = n => { const d = new Date(HOJE + 'T12:00:00Z'); d.setUTCDate(d.getUTCDate() + n); return d.toISOString().slice(0, 10) }
const obras = ['Obra Modelo Norte', 'Obra Modelo Sul', 'Areninha Exemplo', 'Pavimentação da Rodovia Teste', 'Consorcio Teste',
  'Escritório Central', 'Equipamentos', 'Obra Ágata', 'Obra 2', 'Obra 10']
const naturezas = [['Materiais de Construção', 'Materiais básicos'], ['Materiais de Construção', 'Material Betuminoso'],
  ['Materiais de Construção', 'Acessibilidade'], ['Equipamentos', 'Combustiveis e lubrificantes'], ['Equipamentos', 'Locações e aluguéis'],
  ['Despesas Gerais', 'Manutenção'], ['Tributos', 'Impostos'], ['Pessoal', 'Salários'], ['Retirada de sócios', ''], ['Sem classificação', '']]
const fornecedores = [
  ['PEDREIRA FICTICIA LTDA', '11111111000101'], ['PEDREIRA FICTICIA FILIAL', '11111111000292'], ['ASFALTO EXEMPLO S.A.', '22222222000102'],
  ['POSTO MODELO', '33333333000103'], ['LOCADORA INVENTADA', '44444444000104'], ['CIMENTO DE TESTE LTDA', '55555555000105'],
  ['OFICINA IMAGINARIA', '66666666000106'], ['Receita Fictícia', ''], ['PRESTADOR EXEMPLO', '00000000000'], ['ÁGUAS DE TESTE', '77777777000107'],
  ['ACOS DEMONSTRACAO', '88888888000108'], ['PAPELARIA SINTETICA', '99999999000109'], ['TRANSPORTES FANTASIA', '12121212000112'],
]
const t = []
const titulo = o => ({ d: HOJE, v: 100, f: 'X', c: obras[0], g: 'Despesas Gerais', s: '', n: '1', h: 'H', e: 'IK', doc: '', empresa: '1', chave_documento: '', chave_obrigacao: '', ...o })
for (let i = 0; i < 170; i++) {
  const [f, doc] = um(fornecedores)
  const atraso = [-Math.floor(91 + acaso() * 200), -Math.floor(31 + acaso() * 60), -Math.floor(1 + acaso() * 30), 0, 1,
    Math.floor(acaso() * 7), Math.floor(acaso() * 30), Math.floor(acaso() * 30), Math.floor(31 + acaso() * 90), Math.floor(120 + acaso() * 150)]
  const d = mais(atraso[i % atraso.length]), e = i % 3 === 0 ? 'G90' : 'IK', n = String(1000 + i)
  const partes = i % 9 === 0 ? 3 : i % 13 === 0 ? 2 : 1
  for (let p = 0; p < partes; p++) {
    const [g, s] = um(naturezas)
    const chave = i % 9 === 0 ? { chave_documento: `${e}:DOC-${n}` }
      : i % 13 === 0 ? { chave_obrigacao: e === 'G90' ? `G90T:1:77:${n}` : `IKN:1:77:${n}` } : {}
    t.push(titulo({ d, v: valor(40, i % 17 === 0 ? 90000 : 7000), f, doc, c: um(obras), g, s, n, e, h: `${s || g}: COMPRA FICTICIA ${n} parte ${p + 1}`, ...chave }))
  }
}
// contratos de dívida
const credito = { f: 'BANCO BRADESCO FICTICIO', d: '2025-09-15', v: 1500000 }
const contrato = (f, h, pmt, de, ate, g, extra = {}) => {
  for (let i = de; i < ate; i++) {
    const m = new Date(Date.UTC(2026, 11 + i, 10, 12)).toISOString().slice(0, 10)
    t.push(titulo({ d: m, v: pmt, f, c: 'Escritório Central', g, s: 'Parcelas', n: String(i + 100), h, e: 'G90', ...extra }))
  }
}
contrato(credito.f, 'REF. CAPITAL DE GIRO FICTICIO R$ 1.500.000,00 EM 36 PARCELAS', 54321.55, -1, 22, 'Emprestimos Bancarios', { ge: 'Emprestimos Bancarios', cr: credito })
contrato('ITAU UNIBANCO TESTE', 'REF FINANCIAMENTO DE ESCAVADEIRA FICTICIA $ 780.000,00 EM 48 X PARC', 22900.1, 0, 30, 'Financiamentos', { ge: 'Emprestimos Bancarios' })
contrato('BANCO SANTANDER FICTICIO', 'REF. FINANCIAMENTO DE CAMINHAO R$ 420.000,00 EM 36 PARCELAS', 14800, 0, 9, 'Financiamentos', { ge: 'Financiamentos' })
contrato('JOHN DEERE FICTICIO', 'MOTONIVELADORA FICTICIA SEM VALOR', 31000.33, 1, 15, 'Financiamentos')
contrato('BANCO DO NORDESTE TESTE', 'REF. FGI FICTICIO R$ 900.000,00 EM 12 PARCELAS', 130000, 0, 3, 'Emprestimos Bancarios', { cr: credito })
contrato('CAIXA TESTE', 'REF. FAMPE R$ 50.000,00 EM 4 PARCELAS', 1000, 0, 3, 'Emprestimos Bancarios')
contrato('VENEZA TESTE', 'REF. ROLO COMPACTADOR R$ 250.000,00 EM 24 PARCELAS', 13000, -2, 20, 'Financiamentos')
t.sort((a, b) => a.d < b.d ? -1 : a.d > b.d ? 1 : 0)

const meses = []
for (let i = 13; i >= 0; i--) meses.push(new Date(Date.UTC(2026, 11 - i, 1, 12)).toISOString().slice(0, 7))
const D = {
  hoje: HOJE, t,
  div_paga: meses.flatMap(m => [{ m, f: credito.f, g: 'Emprestimos Bancarios', v: 54321.55 }, { m, f: 'ITAU UNIBANCO TESTE', g: 'Financiamentos', v: valor(20000, 90000) }]),
  creditos: [credito],
  limites: [{ b: 'ITAU FICTICIO', emp: 'Alicerce', lim: 500000, uso: 470000.5, d: '2026-12-02' }, { b: 'BANCO DO BRASIL FICTICIO', emp: 'V2', lim: 300000, uso: 285000, d: '2026-12-02' },
    { b: 'SICOOB TESTE', emp: 'V2', lim: 100000, uso: 0, d: '2026-12-02' }],
  centros_excluidos: ['Centro Fora'], erp_atualizado: null,
  caixa: { em_conta: 140000.25, folga: 55000, d: '2026-12-02' }, recebido_12m: 21400000,
  obras: [{ contrato: 'Consorcio Teste', centros: ['Obra Modelo Norte', 'Obra Modelo Sul'], a_receber: 90000 },
    { contrato: 'Areninha Exemplo', centros: ['Areninha Exemplo'], a_receber: 950000 },
    { contrato: 'Pavimentação da Rodovia Teste', centros: ['Centro sem título', 'Pavimentação da Rodovia Teste'], a_receber: 0 },
    { contrato: 'Contrato sem dívida', centros: ['Centro Vazio'], a_receber: 10 }],
}

// ---------- roda o desenho original para cada estado ----------
instalar()
const { montarContasPagar, estadoInicialContasPagar, retratos } = await import(pathToFileURL(join(tmp, 'contaspagar', 'desenho.ts')).href)

const dica = (no, r) => {
  if (!no?.ouvintes.pointermove) return null
  no.ouvintes.pointermove({ clientX: 0, clientY: 0 })
  return r.querySelector('#tt').childNodes.map(n => n.textContent)
}
const linhas = (r, id) => {
  const bx = r.querySelector('#' + id)
  return {
    itens: bx.querySelectorAll('.l').map(l => ({ nome: l.querySelector('.n').textContent, valor: l.querySelector('.v').textContent, dica: dica(l, r) })),
    notas: bx.childNodes.filter(n => n.classList.contains('nota')).map(n => n.textContent),
  }
}
const rodar = estado => {
  const r = raiz()
  for (const id of ['cred', 'juros']) r.querySelector('#' + id).clientHeight = 100000
  const st = { ...estadoInicialContasPagar(), ...estado }
  montarContasPagar(r, D, () => {}, st)
  const texto = id => r.querySelector('#' + id).textContent
  const retrato = retratos.get(r)(true)
  const saida = { estado, retrato, mancheteTitulo: r.querySelector('#manchete').title }
  if (st.modo === 'agenda') {
    const p = r.querySelector('#p-dia')
    const textos = p.todos().filter(n => n.tag === 'text').map(n => n.textContent)
    saida.tituloGrafico = texto('t-dia')
    saida.caixa = textos.find(s => s.startsWith('▶') || s.startsWith('a agenda')) ?? ''
    saida.barras = p.todos().filter(n => n.tag === 'rect' && n.atributos.fill === 'transparent').map(n => dica(n, r))
    saida.vencidos = p.todos().filter(n => n.className.split(' ').includes('hr') && !n.className.includes('cab')).map(n => ({ celulas: n.childNodes.map(c => c.textContent), fundos: n.childNodes.slice(1, 5).map(c => c.style.background ?? ''), brancos: n.childNodes.slice(1, 5).map(c => c.style.color === '#fff'), dica: dica(n, r) }))
    saida.rodapeVencidos = p.todos().find(n => n.className === 'nota rod')?.textContent ?? ''
    saida.resumoOnde = texto('s-onde')
    saida.onde = linhas(r, 'barras')
    saida.tituloTabela = texto('t-tab')
    saida.rodape = texto('rodape')
    saida.tabela = r.querySelector('#tb').childNodes.map(tr => ({ classe: tr.className, celulas: tr.childNodes.map(c => c.textContent) }))
    saida.ka4 = r.querySelector('#ka4').title
  } else {
    saida.titulo5 = r.querySelector('#kd5').title
    saida.titulo1 = r.querySelector('#kd1').title
    saida.tituloParcelas = texto('t-serv')
    saida.meses = r.querySelector('#p-serv').todos().filter(n => n.tag === 'rect' && n.atributos.fill === 'transparent' && n.ouvintes.pointermove).map(n => dica(n, r))
    saida.credores = linhas(r, 'cred')
    saida.resumoJuros = texto('s-juros')
    saida.juros = linhas(r, 'juros')
    saida.tituloContratos = texto('t-ctr')
    saida.tabela = r.querySelector('#tbd').childNodes.map(tr => ({ celulas: tr.childNodes.map(c => c.textContent), tipo: tr.childNodes[2].title ?? '' }))
  }
  return saida
}

const ord = (k, dir) => ({ k, dir })
const semana = { k: 'x', de: '2026-12-07', ate: '2026-12-07', rot: '07/12' }
const estados = [
  {}, { per: 'hoje' }, { per: 'amanha' }, { per: '7', dim: 'g' }, { per: '30', dim: 'f' }, { per: 'tudo', dim: 'c' },
  { per: 'venc', dim: 'r' }, { per: 'venc', dim: 'p' }, { per: 'livre', de: '2026-12-01', ate: '2027-02-15', dim: 'r' },
  { per: 'livre', de: '2026-11-01' }, { util: false }, { util: false, per: 'hoje' },
  { erp: 'G90' }, { erp: 'IK', per: 'tudo' }, { obra: 'Obra Modelo Norte' }, { grupo: 'Materiais de Construção', sub: 'Material Betuminoso' },
  { grupo: 'Empréstimos', per: 'tudo', dim: 'g' }, { cred: '11111111', per: 'tudo', dim: 'f' }, { cred: 'N:RECEITA FICTÍCIA', per: 'tudo' },
  { pri: 'conf', per: 'venc' }, { pri: 'crit' }, { busca: 'compra ficticia 10', per: 'tudo' }, { busca: 'nada disso existe' },
  { vmin: null, vmax: 1000, faixaValor: 'ate1', per: 'tudo' }, { vmin: 5000, vmax: 20000.5, faixaValor: 'livre' }, { vmin: 50000, vmax: null, faixaValor: 'mais50', per: 'tudo', dim: 'f' },
  { vmin: 3000, vmax: null, obra: 'Obra Modelo Sul', faixaValor: 'livre', per: 'tudo' },
  { dia: semana }, { obra: 'Fora Dos Dados' },
  { per: 'tudo', ordA: ord('v', -1) }, { ordA: ord('f', 1) }, { ordA: ord('c', 1), obra: '' }, { ordA: ord('n', -1) }, { ordA: ord('e', 1) }, { ordA: ord('h', 1) }, { ordA: ord('d', -1) },
  { modo: 'divida' }, { modo: 'divida', dtipo: 'Emprestimos Bancarios' }, { modo: 'divida', dtipo: 'Financiamentos' }, { modo: 'divida', dtipo: 'LIM' },
  { modo: 'divida', dcred: 'Itaú' }, { modo: 'divida', dcred: 'Bradesco', dtipo: 'Emprestimos Bancarios' },
  { modo: 'divida', ordD: ord('cred', 1) }, { modo: 'divida', ordD: ord('h', 1) }, { modo: 'divida', ordD: ord('tipo', -1) }, { modo: 'divida', ordD: ord('parcela', -1) },
  { modo: 'divida', ordD: ord('pagas', 1) }, { modo: 'divida', ordD: ord('taxa', -1) }, { modo: 'divida', ordD: ord('sd', 1) }, { modo: 'divida', ordD: ord('prox', 1) },
]
const casos = estados.map(rodar)
const destino = fileURLToPath(new URL('../Dados/contaspagar.json', import.meta.url))
mkdirSync(fileURLToPath(new URL('../Dados/', import.meta.url)), { recursive: true })
writeFileSync(destino, JSON.stringify({ dados: D, casos }))
console.log(D.t.length, 'títulos', casos.length, 'casos')
console.log(casos[0].retrato.manchete, '|', casos[0].rodape, '|', casos[0].caixa)
for (const c of casos[0].retrato.cartoes) console.log(c.rot, '|', c.val, '|', c.ctx, '|', c.cor ?? '')
const dv = casos.find(c => c.estado.modo === 'divida')
console.log(dv.retrato.manchete); for (const c of dv.retrato.cartoes) console.log(c.rot, '|', c.val, '|', c.ctx, '|', c.cor ?? '')
console.log(dv.retrato.resumoJuros, '|', dv.tabela.length)
