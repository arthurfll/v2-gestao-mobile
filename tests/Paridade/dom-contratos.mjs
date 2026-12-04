// DOM mínimo das telas de contratos: a Carteira e o Por obra montam as linhas com innerHTML, então ele precisa
// ler marcação simples (elementos, atributos e texto) para os testes de paridade.
class No {
  constructor(tag) {
    this.tag = tag
    this.nodeType = tag === '#texto' ? 3 : 1
    this.childNodes = []
    this.atributos = {}
    this.style = {}
    this.className = ''
    this.texto = ''
    this.value = ''
    this.dataset = {}
    this.offsetWidth = 0
    this.offsetHeight = 0
    this.ouvintes = {}
    const no = this
    this.classList = {
      contains: c => no.className.split(/\s+/).includes(c),
      add: c => { if (!no.classList.contains(c)) no.className = (no.className + ' ' + c).trim() },
      remove: c => { no.className = no.className.split(/\s+/).filter(x => x !== c).join(' ') },
      toggle: () => {},
    }
  }
  get children() { return this.childNodes.filter(n => n.nodeType === 1) }
  get textContent() { return this.nodeType === 3 ? this.texto : this.childNodes.map(n => n.textContent).join('') }
  set textContent(v) { if (this.nodeType === 3) this.texto = String(v); else this.childNodes = String(v) === '' ? [] : [texto(v)] }
  set innerHTML(v) { this.childNodes = ler(String(v)) }
  get innerHTML() { return this.childNodes.length ? ' ' : '' }
  append(...nos) { for (const n of nos) this.childNodes.push(typeof n === 'string' ? texto(n) : n) }
  appendChild(n) { this.childNodes.push(n); return n }
  replaceChildren(...nos) { this.childNodes = []; this.append(...nos) }
  setAttribute(k, v) { this.atributos[k] = String(v); if (k === 'class') this.className = String(v) }
  addEventListener(t, f) { this.ouvintes[t] = f }
  removeEventListener() {}
  getBoundingClientRect() { return { width: 600, height: 300, left: 0, top: 0 } }
  // tabelas e listas de escolha criadas com createElement (Resultado)
  createTHead() { return this.appendChild(new No('thead')) }
  createTBody() { return this.appendChild(new No('tbody')) }
  createTFoot() { return this.appendChild(new No('tfoot')) }
  insertRow() { return this.appendChild(new No('tr')) }
  insertCell() { return this.appendChild(new No('td')) }
  get options() { return this.children }
  scrollIntoView() {}
  todos() { return this.children.flatMap(n => [n, ...n.todos()]) }
  querySelectorAll(s) { return this.todos().filter(casa(s)) }
  querySelector(s) { return this.todos().find(casa(s)) ?? null }
}
const casa = s => n => s.startsWith('#') ? n.atributos.id === s.slice(1) : s.startsWith('.') ? n.classList.contains(s.slice(1)) : n.tag === s
const texto = v => { const n = new No('#texto'); n.texto = String(v); return n }
const entidades = s => s.replace(/&(amp|lt|gt|quot);/g, (_, e) => ({ amp: '&', lt: '<', gt: '>', quot: '"' })[e])

function ler(html) {
  const raiz = new No('div'), pilha = [raiz]
  for (const [, fecha, tag, atributos, solto] of html.matchAll(/<(\/?)([a-z0-9]+)([^>]*)>|([^<]+)/g)) {
    if (fecha && ['br', 'input', 'img'].includes(tag)) continue
    if (solto !== undefined) { pilha.at(-1).append(texto(entidades(solto))); continue }
    if (fecha) { pilha.pop(); continue }
    const n = new No(tag)
    for (const [, nome, valor] of atributos.matchAll(/([a-z-]+)(?:="([^"]*)")?/g)) n.setAttribute(nome, entidades(valor ?? ''))
    pilha.at(-1).append(n)
    if (!['br', 'input', 'img'].includes(tag)) pilha.push(n)
  }
  return raiz.childNodes
}

export function instalar() {
  globalThis.document = { createElement: t => new No(t), createElementNS: (_, t) => new No(t), createTextNode: texto }
  globalThis.addEventListener = () => {}
  globalThis.removeEventListener = () => {}
  globalThis.innerWidth = 1200
  globalThis.innerHeight = 800
  globalThis.window = globalThis
  globalThis.scrollTo = () => {}
  globalThis.Option = function (rotulo, valor) { const o = new No('option'); o.textContent = rotulo; o.value = valor; return o }
}

/** Raiz que cria sob demanda os elementos que a tela procura por id. */
export function raiz() {
  const r = new No('div')
  const procurar = r.querySelector.bind(r)
  r.querySelector = s => {
    const achado = procurar(s)
    if (achado || !s.startsWith('#')) return achado
    const n = new No('div')
    n.setAttribute('id', s.slice(1))
    return r.appendChild(n)
  }
  return r
}
