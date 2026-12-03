// DOM mínimo do Contas a pagar: o de dom-minimo.mjs não tem listas de escolha, tabelas nem querySelectorAll.
class No {
  constructor(tag) {
    this.tag = tag
    this.nodeType = tag === '#texto' ? 3 : 1
    this.childNodes = []
    this.atributos = {}
    this.dataset = {}
    this.style = {}
    this.className = ''
    this.texto = ''
    this.title = ''
    this.hidden = false
    this.value = ''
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
  get lastChild() { return this.childNodes.at(-1) }
  get cells() { return this.childNodes }
  get rows() { return this.childNodes }
  get tBodies() { return [{ rows: [] }] }
  get selectedOptions() { return this.childNodes.filter(n => n.value === this.value) }
  append(...nos) { for (const n of nos) this.childNodes.push(typeof n === 'string' ? texto(n) : n) }
  appendChild(n) { this.childNodes.push(n); return n }
  insertBefore(n, antes) { const i = this.childNodes.indexOf(antes); this.childNodes.splice(i < 0 ? this.childNodes.length : i, 0, n); return n }
  replaceChildren(...nos) { this.childNodes = []; this.append(...nos) }
  setAttribute(k, v) { this.atributos[k] = String(v); if (k === 'class') this.className = String(v); if (k === 'title') this.title = String(v) }
  addEventListener(t, f) { this.ouvintes[t] = f }
  removeEventListener() {}
  focus() {}
  insertRow() { return this.appendChild(new No('tr')) }
  insertCell() { return this.appendChild(new No('td')) }
  todos() { return this.childNodes.filter(n => n.nodeType === 1).flatMap(n => [n, ...n.todos()]) }
  querySelector(s) {
    const casa = n => s.startsWith('#') ? n.atributos.id === s.slice(1) : n.classList.contains(s.slice(1))
    return this.todos().find(casa) ?? null
  }
  querySelectorAll(s) {
    if (s === '#tbd tr') return this.querySelector('#tbd').childNodes
    return s.startsWith('.') ? this.todos().filter(n => n.classList.contains(s.slice(1))) : []
  }
}
const texto = v => { const n = new No('#texto'); n.texto = String(v); return n }

export function instalar() {
  globalThis.document = { createElement: t => new No(t), createElementNS: (_, t) => new No(t), createTextNode: texto }
  globalThis.Option = function (rotulo, valor) { const n = new No('option'); n.textContent = rotulo; n.value = valor; return n }
  Object.defineProperty(globalThis, 'localStorage', { value: { getItem: () => null, setItem: () => {} }, configurable: true })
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
  tela.className = 'tes cap'
  const procurar = r.querySelector.bind(r)
  r.querySelector = s => {
    const achado = procurar(s)
    if (achado || !s.startsWith('#')) return achado
    const n = new No('div')
    n.setAttribute('id', s.slice(1))
    return tela.appendChild(n)
  }
  return r
}
