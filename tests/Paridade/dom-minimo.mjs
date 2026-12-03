// DOM mínimo para rodar os desenho.ts da web fora do navegador e capturar o que eles escrevem.
// Só o suficiente para os testes de paridade: texto, classes, filhos e manipuladores.
class No {
  constructor(tag) {
    this.tag = tag
    this.nodeType = tag === '#texto' ? 3 : 1
    this.childNodes = []
    this.atributos = {}
    this.style = { cssText: '' }
    this.className = ''
    this.texto = ''
    this.hidden = false
    this.value = ''
    this.clientWidth = 0
    this.clientHeight = 0
    this.offsetWidth = 0
    this.offsetHeight = 0
    this.ouvintes = {}
    const no = this
    this.classList = {
      contains: c => no.className.split(/\s+/).includes(c),
      add: c => { if (!no.classList.contains(c)) no.className = (no.className + ' ' + c).trim() },
      remove: c => { no.className = no.className.split(/\s+/).filter(x => x !== c).join(' ') },
    }
  }
  get textContent() { return this.nodeType === 3 ? this.texto : this.childNodes.map(n => n.textContent).join('') }
  set textContent(v) { if (this.nodeType === 3) this.texto = String(v); else this.childNodes = [texto(v)] }
  append(...nos) { for (const n of nos) this.childNodes.push(typeof n === 'string' ? texto(n) : n) }
  appendChild(n) { this.childNodes.push(n); return n }
  replaceChildren(...nos) { this.childNodes = []; this.append(...nos) }
  setAttribute(k, v) { this.atributos[k] = String(v); if (k === 'class') this.className = String(v) }
  addEventListener(t, f) { this.ouvintes[t] = f }
  removeEventListener() {}
  insertRow() { return this.appendChild(new No('tr')) }
  insertCell() { return this.appendChild(new No('td')) }
  querySelector(s) {
    const casa = n => s.startsWith('#') ? n.atributos.id === s.slice(1) : n.classList.contains(s.slice(1))
    for (const n of this.childNodes) {
      if (n.nodeType !== 1) continue
      if (casa(n)) return n
      const dentro = n.querySelector(s)
      if (dentro) return dentro
    }
    return null
  }
}
const texto = v => { const n = new No('#texto'); n.texto = String(v); return n }

export function instalar() {
  globalThis.document = {
    createElement: t => new No(t),
    createElementNS: (_, t) => new No(t),
    createTextNode: texto,
  }
  globalThis.addEventListener = () => {}
  globalThis.removeEventListener = () => {}
  globalThis.innerWidth = 1200
  globalThis.innerHeight = 800
  globalThis.window = globalThis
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
