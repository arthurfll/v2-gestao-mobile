// Gera tests/Dados/tesouraria.json: dados sintéticos + o que o desenho.ts ORIGINAL da web escreve com eles.
// Uso: node tests/Paridade/gerar-tesouraria.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { instalar, raiz } from './dom-minimo.mjs'

const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const origem = join(web, 'frontend', 'src', 'paginas', 'tesouraria')
const destinoTmp = join(tmp, 'tesouraria')
mkdirSync(destinoTmp, { recursive: true })
copyFileSync(join(origem, 'receber.ts'), join(destinoTmp, 'receber.ts'))
writeFileSync(join(destinoTmp, 'conferir.ts'), 'export const botaoConferir = (..._: unknown[]) => {}\n')
writeFileSync(join(destinoTmp, 'desenho.ts'), readFileSync(join(origem, 'desenho.ts'), 'utf8')
  .replace("'../../conferir'", "'./conferir.ts'")
  .replace("'./receber'", "'./receber.ts'"))

// ---------- o que falta no DOM mínimo para esta tela ----------
instalar()
const No = Object.getPrototypeOf(document.createElement('div'))
const classes = n => n.className.split(/\s+/).filter(Boolean)
Object.defineProperty(No, 'classList', {
  configurable: true,
  set() {},
  get() {
    const no = this
    const api = {
      contains: c => classes(no).includes(c),
      add: (...cs) => { no.className = [...new Set([...classes(no), ...cs])].join(' ') },
      remove: (...cs) => { no.className = classes(no).filter(x => !cs.includes(x)).join(' ') },
      toggle: (c, v) => (v ?? !api.contains(c)) ? api.add(c) : api.remove(c),
    }
    return api
  },
})
Object.defineProperty(No, 'dataset', { configurable: true, get() { return this.dados ??= {} } })
Object.defineProperty(No, 'innerHTML', {
  configurable: true,
  set(html) {
    this.childNodes = []
    const pilha = [this]
    for (const [, fecha, tag, atributos, texto] of html.matchAll(/<(\/?)(\w+)([^>]*)>|([^<]+)/g)) {
      if (texto) pilha.at(-1).append(texto)
      else if (fecha) pilha.pop()
      else {
        const n = pilha.at(-1).appendChild(document.createElement(tag))
        const c = /class="([^"]*)"/.exec(atributos)
        if (c) n.className = c[1]
        pilha.push(n)
      }
    }
  },
})
No.getAttribute = function (k) { return this.atributos[k] ?? null }
No.getBoundingClientRect = () => ({ left: 0, top: 0, width: 1000, height: 300 })
No.prepend = function (...nos) { const antes = this.childNodes; this.childNodes = []; this.append(...nos); this.childNodes.push(...antes) }
No.scrollIntoView = () => {}
No.createTHead = function () { return this.appendChild(document.createElement('thead')) }
No.createTBody = function () { return this.appendChild(document.createElement('tbody')) }
const todos = (n, f, achados = []) => { for (const x of n.childNodes) if (x.nodeType === 1) { if (f(x)) achados.push(x); todos(x, f, achados) } return achados }
No.querySelectorAll = function (s) {
  const partes = s.split(',').map(p => p.trim())
  return partes.every(p => /^\.[\w-]+$/.test(p)) ? todos(this, n => partes.some(p => n.classList.contains(p.slice(1)))) : []
}

// ---------- dados inventados, determinísticos ----------
let semente = 19
const sorteio = (min, max) => { semente = (semente * 48271) % 2147483647; return Math.round((min + (semente / 2147483647) * (max - min)) * 100) / 100 }
const inteiro = (min, max) => Math.floor(sorteio(min, max + 0.99))
const iso = d => d.toISOString().slice(0, 10)
const mais = (data, dias) => iso(new Date(Date.parse(data + 'T12:00:00Z') + dias * 864e5))
const mesMais = (mes, n) => { const [a, m] = mes.split('-').map(Number); return iso(new Date(Date.UTC(a, m - 1 + n, 1, 12))).slice(0, 7) }
const obras = ['Consorcio Teste Norte', 'Pavimentação da Rodovia em Vila Modelo de Nome Bastante Comprido', 'INDEPENDENCIA', 'FUNCIONAL III', 'Areninha Exemplo (CEASA)']

function gerar(hoje, folga) {
  const mes = hoje.slice(0, 7)
  const conta = (banco, desc, limite, uso, bloq = 0) => ({ Empresa: 'Empresa Teste', Banco: banco, Descricao: desc, LimiteTotal: limite, LimiteUtilizado: uso,
    AplicadoLivre: sorteio(20000, 200000) + folga, AplicadoBloqueado: bloq, SaldoEmConta: sorteio(10000, 150000), SaldoComLimite: 0, Data: mais(hoje, folga ? -1 : -4) })
  const fechados = [...Array(12)].map((_, i) => mesMais(mes, i - 12))
  const medido = fechados.slice(0, 10).map(m => [m, sorteio(4000000, 6500000), inteiro(6, 14)])
  const titulos = []
  for (let i = 0; i < 260; i++) {
    const obra = i % obras.length
    titulos.push([mais(hoje, inteiro(-160, 100)), 'Fornecedor Teste ' + (i % 31), sorteio(900, 150000), i % 11 === 0 ? 'Emprestimos Bancarios' : 'Material',
      'CENTRO TESTE ' + obra, i % 5 === 0 ? 'G90' : 'Informakon', 'HISTORICO FICTICIO', i % 11 === 0 ? 1 : 0])
  }
  const semanas = [...Array(13)].map(() => ({ adiavel: sorteio(150000, 700000), nao_adiavel: sorteio(50000, 300000) }))
  const total = semanas.reduce((s, x) => s + x.adiavel + x.nao_adiavel, 0)
  const nomes = ['Insumos e materiais', 'Serviços e subempreiteiros', 'Folha e pró-labore', 'Demais', 'Impostos', 'Equipamentos', 'Combustível', 'Dívida bancária']
  const receber = []
  for (let i = 0; i < 38; i++) {
    const bruto = sorteio(30000, 400000)
    receber.push({ contrato: obras[i % 5], numero: i % 9 === 0 ? null : i % 7 === 0 ? '875/2024 e 874/2024' : '0' + (10 + i % 6) + '/2025',
      obra: i % 4 === 0 ? 'Areninha Teste ' + i + ' (JOSÉ DA SILVA)' : obras[i % 5], bm: i % 8 === 0 ? null : 1 + (i % 6),
      tipo: i % 6 === 5 ? 'REAJUSTE' : 'MEDICAO', protocolada: i % 3 !== 0, competencia: mesMais(mes, -1 - (i % 4)) + '-01', bruto, v: Math.round(bruto * 93) / 100 })
  }
  return {
    hoje,
    contas: [conta('Banco Um', 'Movimento', 900000, 780000), conta('Banco Dois', 'Garantida', 600000, 600000, 120000), conta('Banco Tres', 'Especial', 400000, 110000), conta('Banco Quatro', 'Salário', 0, 0)],
    estoque: [...Array(14)].map((_, i) => ({ obra: i === 0 ? obras[1] : 'Obra Estoque ' + i, contrato: 'Contrato Teste', v: sorteio(10000, 300000), mes: mesMais(mes, i % 6 === 0 ? -3 : -1) })),
    receber,
    vencidos: [{ fonte: 'G90', idade: 'mais de 90 dias', nao_adiavel: false, v: sorteio(100000, 400000) }, { fonte: 'Informakon', idade: 'até 30 dias', nao_adiavel: true, v: sorteio(300000, 900000) }],
    pagar_semanas: semanas,
    pagar_grupos: nomes.map((n, i) => [n, Math.round(total * (8 - i) / 36 * 100) / 100]),
    realizado: [...Array(7)].map((_, i) => ({ mes: mesMais(mes, i - 6), entradas: sorteio(3500000, 6500000), saidas: sorteio(3800000, 6200000) })),
    realizado_semanas: [...Array(8)].map((_, i) => ({ inicio: mais(hoje, -56 + 7 * i), entradas: sorteio(500000, 1600000), saidas: sorteio(700000, 1500000) })),
    centros_excluidos: ['Centro Fora'],
    erp_atualizado: hoje + 'T09:30:00+00:00',
    titulos,
    saidas_meses: fechados.map(m => [m, sorteio(3800000, 6200000), sorteio(300000, 600000)]),
    medido,
    curva_receb: [[47, 2800000.35], [18, 600000], [34, 2100000.1], [63, 1900000], [-3, 90000], [82, 900000], [118, 500000], [165, 200000]],
    gasto_obras: obras.flatMap((o, k) => fechados.map(m => [o, m, k === 4 ? 0 : sorteio(100000, 700000)])),
    medido_obras: obras.slice(0, 3).flatMap(o => medido.map(m => [o, m[0], sorteio(250000, 900000)])),
    centro_contrato: Object.fromEntries(obras.map((o, i) => ['CENTRO TESTE ' + i, o])),
  }
}
const bases = { aperto: gerar('2026-12-03', 0), folga: gerar('2027-03-10', 9000000) }

// ---------- roda o desenho original para cada simulação ----------
const { montar } = await import(pathToFileURL(join(destinoTmp, 'desenho.ts')).href)
const casos = [
  { base: 'aperto' },
  { base: 'aperto', cenario: 'Otimista' },
  { base: 'aperto', cenario: 'Pessimista' },
  { base: 'aperto', atraso: 30, adiar: 2, antec: 50, tx: 4, reaj: true },
  { base: 'aperto', atraso: 60, adiar: 4, antec: 100, med: '6,25', mesesDeGasto: 12, atr: 'todos', nsem: 8 },
  { base: 'aperto', pedidos: [{ obra: obras[0], data: '2026-12-20', receita: true, pagto: 30, desmob: '250' }] },
  { base: 'aperto', mesesDeGasto: 3, atr: 'nenhum', med: '4.2', pedidos: [{ obra: obras[1], data: '2026-12-10', receita: false, pagto: 0, desmob: '' }, { obra: obras[3], data: '2027-01-15', receita: true, pagto: 45, desmob: '80,5' }] },
  { base: 'folga' },
  { base: 'folga', cenario: 'Otimista', reaj: true },
]

const texto = n => n.textContent
const dica = tt => tt.childNodes.map(n => n.classList.contains('t') ? ['t', texto(n)] : n.classList.contains('r') ? ['r', texto(n.childNodes[0]), texto(n.childNodes[1])] : ['p', texto(n)])
const celulas = tr => tr.childNodes.map(texto)
function bloco(n) {
  if (n.tag === 'h3') return { titulo: texto(n) }
  if (n.classList.contains('m-conta')) {
    const c = []
    for (let i = 0; i < n.childNodes.length; i += 2) c.push([texto(n.childNodes[i]), texto(n.childNodes[i + 1]), n.childNodes[i].classList.contains('t')])
    return { conta: c }
  }
  for (const [cls, tipo] of [['m-reg', 'Regra'], ['m-av', 'Aviso'], ['m-dica', 'Dica']]) if (n.classList.contains(cls)) return { nota: texto(n), tipo }
  const t = n.childNodes[0], cab = celulas(t.childNodes.find(x => x.tag === 'thead').childNodes[0])
  const linhas = t.childNodes.find(x => x.tag === 'tbody').childNodes
  const tot = linhas.find(l => l.classList.contains('tot'))
  return { cab, linhas: linhas.filter(l => l !== tot).map(celulas), total: tot ? celulas(tot) : null, destaque: linhas.findIndex(l => l.classList.contains('on')) }
}

function rodar(caso) {
  const D = bases[caso.base], r = raiz(), saida = {}
  const $ = id => r.querySelector('#' + id)
  montar(r, D, saida)
  const botao = (id, rotulo) => todos($(id), n => n.tag === 'button' && texto(n) === rotulo)[0].onclick()
  if (caso.cenario) botao('pill-cen', caso.cenario)
  if (caso.atraso) botao('s-atraso', caso.atraso + 'd')
  if (caso.adiar) botao('s-adiar', caso.adiar + 'sem')
  if (caso.antec) botao('s-antec', caso.antec + '%')
  if (caso.tx) $('r-tx').oninput({ target: { value: String(caso.tx) } })
  if (caso.reaj) $('c-reaj').onchange({ target: { checked: true } })
  const mudar = (id, v) => { $(id).value = v; $(id).onchange() }
  if (caso.med) mudar('i-med', String(caso.med).replace(',', '.'))
  if (caso.mesesDeGasto) mudar('i-base', String(caso.mesesDeGasto))
  if (caso.atr) mudar('i-atr', caso.atr)
  if (caso.nsem) mudar('i-nsem', String(caso.nsem))
  // Na web, trocar a base do gasto não reescreve a lista de obras até outro controle ser tocado; o app reescreve na
  // hora. Tocar no atraso já escolhido deixa as duas no mesmo estado.
  botao('s-atraso', caso.atraso ? caso.atraso + 'd' : '0')
  for (const f of caso.pedidos ?? []) {
    $('fim-obra').value = f.obra; $('fim-data').value = f.data; $('fim-rec').checked = f.receita; $('fim-pagto').value = String(f.pagto)
    $('fim-desm').value = f.desmob.replace(',', '.'); $('fim-add').onclick()
  }
  const ret = saida.retrato(), tt = $('tt'), gav = $('gaveta')
  const apontar = (alvo, x = 0) => { alvo.ouvintes.pointermove({ clientX: x, clientY: 0 }); return dica(tt) }
  const cartoes = [1, 2, 3, 4, 5].map(i => { const k = $('k' + i); const f = c => texto(k.childNodes.find(n => n.classList.contains(c))); return { rot: f('rot'), val: f('val'), ctx: f('ctx') } })
  const faixas = todos($('k3'), n => n.classList.contains('leg')).map(n => apontar(n))
  const estoque = apontar($('k5').childNodes.find(n => n.classList.contains('val')))

  const svg = $('p-proj').childNodes[0]
  const textos = todos(svg, n => n.tag === 'text').map(texto)
  const alvo = todos(svg, n => n.tag === 'rect' && n.atributos.class === 'foco')[0]
  const P = D.realizado_semanas.length, bw = (1000 - 142) / (P + 13), x = k => 50 + bw * k + bw / 2
  const semanas = [0, P - 1, P, P + 5, P + 12].map(k => ({ indice: k, dica: apontar(alvo, x(k)) }))
  const cascata = todos($('p-ponte'), n => n.tag === 'rect' && n.atributos.fill === 'transparent').map(n => apontar(n))
  const meses = todos($('p-mes'), n => n.tag === 'rect' && n.atributos.fill === 'transparent').map(n => apontar(n))
  const bancos = todos($('bancos'), n => n.classList.contains('l'))
  const rodapeBancos = texto($('bancos').childNodes.at(-1).childNodes.at(-1))
  const destinos = todos($('destinos'), n => n.classList.contains('l')).map(texto)

  const aba = () => gav.childNodes[3].childNodes
  const corpo = () => gav.childNodes.slice(4).map(bloco)
  $('k3').onclick()
  const memoria = [...Array(9)].map((_, i) => { aba()[i].onclick(); return { sub: texto(gav.childNodes[2]), corpo: corpo() } })
  alvo.ouvintes.click({ clientX: x(P + 3), clientY: 0 })
  const semana4 = { aba: texto(aba()[0]), corpo: corpo() }

  return {
    ...caso, manchete: texto($('manchete')), carimbo: texto($('carimbo')), premissas: ret.premissas, titulos: ret.titulos, subMes: texto($('s-mes')),
    cartoes, faixas, estoque, textos, semanas, cascata, meses,
    bancos: bancos.map(l => [texto(l.childNodes[0]), texto(l.childNodes.at(-1))]), rodapeBancos, destinos,
    fins: todos($('fim-lista'), n => n.classList.contains('fim-it')).map(n => texto(n.childNodes[0])),
    obras: $('fim-obra').childNodes.map(texto),
    p: ret.p, t: ret.t, memoria, semana4,
  }
}

const saidas = casos.map(rodar)
const destino = fileURLToPath(new URL('../Dados/tesouraria.json', import.meta.url))
mkdirSync(fileURLToPath(new URL('../Dados/', import.meta.url)), { recursive: true })
writeFileSync(destino, JSON.stringify({ bases, casos: saidas }))
for (const c of saidas) console.log(c.manchete)
console.log(saidas[0].cartoes.map(c => `${c.rot} | ${c.val} | ${c.ctx}`).join('\n'))
