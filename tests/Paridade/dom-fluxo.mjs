// DOM mínimo do Fluxo de caixa: a tela monta a matriz com tHead/tBody/tFoot e é comandada por cliques.
class No {
  constructor(tag) {
    this.tag = tag
    this.nodeType = tag === '#texto' ? 3 : 1
    this.childNodes = []
    this.atributos = {}
    this.style = {}
    this.className = ''
    this.texto = ''
    this.title = ''
    this.hidden = false
    this.value = ''
    this.checked = false
    this.disabled = false
    this.clientWidth = 0
    this.clientHeight = 0
    this.offsetWidth = 0
    this.offsetHeight = 0
    this.ouvintes = {}
    const no = this
    const tem = c => no.className.split(/\s+/).includes(c)
    const tirar = c => { no.className = no.className.split(/\s+/).filter(x => x !== c).join(' ') }
    const por = c => { if (!tem(c)) no.className = (no.className + ' ' + c).trim() }
    this.classList = { contains: tem, add: por, remove: tirar, toggle: (c, on = !tem(c)) => on ? por(c) : tirar(c) }
  }
  get textContent() { return this.nodeType === 3 ? this.texto : this.childNodes.map(n => n.textContent).join('') }
  set textContent(v) { if (this.nodeType === 3) this.texto = String(v); else this.childNodes = String(v) === '' ? [] : [texto(v)] }
  get lastElementChild() { return this.childNodes.filter(n => n.nodeType === 1).at(-1) ?? null }
  get cells() { return this.childNodes }
  get rows() { return this.childNodes }
  get tHead() { return this.childNodes.find(n => n.tag === 'thead') ?? null }
  get tFoot() { return this.childNodes.find(n => n.tag === 'tfoot') ?? null }
  get tBodies() { return this.childNodes.filter(n => n.tag === 'tbody') }
  get selectedOptions() { return this.childNodes.filter(n => n.value === this.value) }
  createTHead() { return this.appendChild(new No('thead')) }
  createTBody() { return this.appendChild(new No('tbody')) }
  createTFoot() { return this.appendChild(new No('tfoot')) }
  append(...nos) { for (const n of nos) this.childNodes.push(typeof n === 'string' ? texto(n) : n) }
  appendChild(n) { this.childNodes.push(n); return n }
  replaceChildren(...nos) { this.childNodes = []; this.append(...nos) }
  setAttribute(k, v) { this.atributos[k] = String(v); if (k === 'class') this.className = String(v); if (k === 'title') this.title = String(v) }
  toggleAttribute() {}
  addEventListener(t, f) { this.ouvintes[t] = f }
  removeEventListener() {}
  click() { this.onclick?.() }
  insertRow() { return this.appendChild(new No('tr')) }
  insertCell() { return this.appendChild(new No('td')) }
  todos() { return this.childNodes.filter(n => n.nodeType === 1).flatMap(n => [n, ...n.todos()]) }
  querySelector(s) {
    if (s === '#mx table.m') return this.querySelector('#mx')?.todos().find(n => n.tag === 'table') ?? null
    const casa = n => s.startsWith('#') ? n.atributos.id === s.slice(1) : n.classList.contains(s.slice(1))
    return this.todos().find(casa) ?? null
  }
}
const texto = v => { const n = new No('#texto'); n.texto = String(v); return n }

export function instalar() {
  globalThis.document = { createElement: t => new No(t), createElementNS: (_, t) => new No(t), createTextNode: texto }
  globalThis.Option = function (rotulo, valor) { const n = new No('option'); n.textContent = rotulo; n.value = valor; return n }
  globalThis.HTMLAnchorElement = class {}
  globalThis.addEventListener = () => {}
  globalThis.removeEventListener = () => {}
  globalThis.innerWidth = 1200
  globalThis.innerHeight = 800
  globalThis.window = globalThis
}

/** Raiz com a marcação fixa que a tela espera; o resto é criado quando procurado por id. */
export function raiz() {
  const r = new No('div')
  const tela = r.appendChild(new No('main'))
  tela.className = 'tes flx'
  const procurar = r.querySelector.bind(r)
  r.querySelector = s => {
    const achado = procurar(s)
    if (achado || !s.startsWith('#') || s.includes(' ')) return achado
    const n = new No('div')
    n.setAttribute('id', s.slice(1))
    return tela.appendChild(n)
  }
  return r
}
