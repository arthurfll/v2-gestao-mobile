// Gera tests/Dados/contratos.json: o que o montarCarteira e o montarPorObra ORIGINAIS da web escrevem sobre
// contratos inventados aqui.
// Uso: node tests/Paridade/gerar-contratos.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { instalar, raiz } from './dom-contratos.mjs'

const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const origem = join(web, 'frontend', 'src', 'paginas', 'contratos')
const destino = join(tmp, 'contratos')
mkdirSync(destino, { recursive: true })
copyFileSync(join(origem, 'modelo.ts'), join(destino, 'modelo.ts'))
writeFileSync(join(destino, 'layout.ts'), 'export const lerCartoes = (..._: unknown[]) => []\n')
for (const tela of ['carteira.ts', 'porobra.ts'])
  writeFileSync(join(destino, tela), readFileSync(join(origem, tela), 'utf8').replace("'../relatorio/layout.ts'", "'./layout.ts'"))

instalar()
const { montarCarteira } = await import(pathToFileURL(join(destino, 'carteira.ts')))
const { montarPorObra } = await import(pathToFileURL(join(destino, 'porobra.ts')))

// ---------- contratos inventados: ativo comum, com várias obras, sem valor, reajuste maior, a iniciar, concluído ----------
const contrato = (id, nome, situacao, valor, aditivo = null) => ({ id, nome, situacao, valor, aditivo })
const obra = (id, c, nome, orgao) => ({ id, contrato: c, nome, codigo: null, orgao, ativa: true })
const mes = n => `${2024 + Math.floor((n - 1) / 12)}-${String(1 + ((n - 1) % 12)).padStart(2, '0')}-01`
let proximo = 0
const medicao = (o, n, extra = {}) => ({
  id: ++proximo, obra: o, tipo: 'MEDICAO', bm: n, comp: mes(n), bruto: 100000 + proximo * 1250.25, ret: 5000 + proximo * 10.5,
  status: 'Lançada', prot: false, processo: null, protocolo: null, unidade: null, situacao: null, tramitou: null, entrega: null,
  paga: false, rec_erp: null, ult_rec: null, pendente: null, ...extra,
})
const paga = (o, n) => medicao(o, n, { paga: true, prot: true, pendente: 0 })
const aberta = (o, n, extra) => { const m = medicao(o, n, extra); m.pendente = m.bruto - m.ret - (m.rec_erp || 0); return m }

const medicoes = [
  // contrato 1: obra única, com todas as etapas
  ...[1, 2, 3, 4, 5, 6, 7, 8].map(n => paga(1, n)),
  aberta(1, 9, { prot: true, status: 'Protocolo', protocolo: 'P-100/2026', unidade: 'SOP/DIRETORIA - Gerência de Obras', tramitou: '2026-08-01', rec_erp: 12000 }),
  aberta(1, 10, { prot: true, processo: 'Aguardando empenho', protocolo: 'P-101/2026', unidade: 'SOP/Financeiro', tramitou: '2026-10-20' }),
  aberta(1, 11, { prot: true, processo: 'Aguardando pagamento', entrega: '2026-11-20', situacao: 'Em análise' }),
  aberta(1, 12, { status: 'Falta Protocolo' }),
  aberta(1, 13, {}),
  aberta(1, 14, { tipo: 'REAJUSTE', bm: 3, protocolo: 'R-7/2026', unidade: 'SOP/Reajustes', tramitou: '2026-09-15' }),
  aberta(1, 15, { tipo: 'REAJUSTE', bm: 4, protocolo: 'R-7/2026', unidade: 'SOP/Reajustes', tramitou: '2026-09-15' }),
  // contrato 2: três obras (uma de prefeitura), mais de 24 meses para o corte do gráfico
  ...Array.from({ length: 28 }, (_, i) => paga(2 + (i % 3), i + 1)),
  aberta(2, 29, { prot: true, protocolo: 'P-200', tramitou: '2026-06-01' }),
  aberta(3, 30, { prot: true, entrega: '2026-11-01' }),
  aberta(4, 31, {}),
  aberta(4, 32, { tipo: 'REAJUSTE', bm: 1 }),
  // contrato 3: sem valor cadastrado
  aberta(5, 20, { prot: true, protocolo: 'P-300', tramitou: '2026-11-25', unidade: 'SOP/Medições' }),
  // contrato 4: reajuste maior que o contrato
  paga(6, 5),
  aberta(6, 25, { tipo: 'REAJUSTE', bm: null, bruto: 900000, ret: 0, protocolo: 'R-9', situacao: 'Aguardando' }),
  // contrato 6: finalizado com a receber (concluído) e finalizado quitado
  paga(8, 2), aberta(8, 6, { prot: true, tramitou: '2026-03-10' }), aberta(8, 7, { tipo: 'REAJUSTE', bm: 2 }),
  paga(9, 1),
]
const dados = {
  hoje: '2026-12-03',
  contratos: [
    contrato(1, 'Areninha Sitio Alfa', 'ATIVA', 8000000, 250000),
    contrato(2, 'Consorcio Beta', 'ATIVA', 30000000),
    contrato(3, 'Pavimentação da Rodovia em Gama', 'ATIVA', null),
    contrato(4, 'Delta', 'ATIVA', 500000),
    contrato(5, 'Epsilon a iniciar', 'ATIVA', 1200000),
    contrato(6, 'Zeta concluído', 'FINALIZADA', 2000000),
    contrato(7, 'Eta quitado', 'FINALIZADA', 900000),
  ],
  cidades: [
    { id: 1, cidade: 'Município Um' }, { id: 2, cidade: 'Município Dois' }, { id: 2, cidade: 'Município Três' },
    { id: 2, cidade: 'Município Quatro' }, { id: 2, cidade: 'Município Cinco' }, { id: 6, cidade: 'Município Um' },
  ],
  obras: [
    obra(1, 1, 'Areninha Sitio Alfa', 'RODOVIAS'), obra(2, 2, 'Obra Beta Norte', 'EDIFICACOES'), obra(3, 2, 'Obra Beta Sul', 'OUTRO'),
    obra(4, 2, 'Obra Beta Leste', 'EDIFICACOES'), obra(5, 3, 'INDEPENDENCIA', 'RODOVIAS'), obra(6, 4, 'Obra Delta', 'OUTRO'),
    obra(7, 5, 'Obra Epsilon', 'RODOVIAS'), obra(8, 6, 'Obra Zeta', 'EDIFICACOES'), obra(9, 7, 'Obra Eta', 'RODOVIAS'),
  ],
  medicoes,
  recebimentos: [
    ...[1, 2, 3, 4, 5, 6].map(i => ({ id: i, data: `2026-0${i}-10`, valor: 1500.5 * i, fonte: 'G90', base: i % 2 ? 'BRUTO' : 'LIQUIDO' })),
    { id: 9, data: '2026-09-30', valor: 12000, fonte: 'Informakon', base: 'LIQUIDO' },
  ],
  centros: [
    { contrato: 2, sk: 20, nome: 'Centro E', origem: 'LEGADO', g90: 'AREN#666', informakon: null },
  ],
  obra_centro: [
    { obra: 1, sk: 10, nome: 'Centro A', origem: 'AMBOS', g90: '111', informakon: '222' },
    { obra: 1, sk: 11, nome: 'Centro B', origem: 'LEGADO', g90: 'AREN#333', informakon: null },
    { obra: 1, sk: 12, nome: 'Centro C', origem: 'NOVO', g90: null, informakon: '444' },
    { obra: 3, sk: 13, nome: 'Centro D', origem: 'NOVO', g90: null, informakon: '555' },
  ],
}
const quadrado = x => [[[x, -5], [x + 1, -5], [x + 1, -6], [x, -6]]]
const mapa = ['Município Um', 'Município Dois', 'Município Três'].map((nome, i) => ({ nome, p: quadrado(-40 + i) }))

// ---------- leitura do que as telas escreveram ----------
const t = n => n?.textContent ?? ''
const cartoes = r => ['k1', 'k2', 'k3', 'k4', 'k5'].map(id => {
  const e = r.querySelector('#' + id), ctx = e.querySelector('.ctx')
  return { rot: t(e.querySelector('.rot')), val: t(e.querySelector('.val')), ctx: t(ctx), legendas: ctx.querySelectorAll('.leg').map(t) }
})
const filhos = (r, id) => r.querySelector('#' + id).children
const soTexto = n => n.childNodes.filter(c => c.nodeType === 3).map(t).join('')

const carteira = {}
const tela = raiz()
montarCarteira(tela, dados, mapa, () => {})
const botoes = filhos(tela, 's-sit')
for (const [i, situacao] of ['Ativos', 'Finalizados', 'Todos'].entries()) {
  botoes[i].onclick()
  const linhas = filhos(tela, 'cart').filter(d => !d.classList.contains('cab'))
  const concluidas = linhas.filter(d => !d.querySelector('.pilha'))
  carteira[situacao] = {
    manchete: t(tela.querySelector('#manchete')),
    cartoes: cartoes(tela),
    titulos: ['t-map', 't-cart', 't-reaj', 't-prot'].map(id => t(tela.querySelector('#' + id))),
    contratos: linhas.filter(d => d.querySelector('.pilha')).map(d => ({
      nome: soTexto(d.querySelector('.n')), sub: t(d.querySelector('small')), pct: t(d.querySelector('.pc')),
      valores: d.querySelectorAll('.r').map(t), tags: d.querySelectorAll('.tag').map(t),
    })),
    concluidos: concluidas.map(d => ({ nome: t(d.querySelector('.n')), valor: t(d.querySelectorAll('.r')[0]), tags: d.querySelectorAll('.tag').map(t) })),
    reajustes: filhos(tela, 'reaj').map(d => ({
      nome: soTexto(d.querySelector('.n')), sub: t(d.querySelector('.n').querySelector('small')),
      onde: soTexto(d.querySelector('.o')), quando: t(d.querySelector('.o').querySelector('small')), valor: t(d.querySelector('.r')),
    })),
    unidades: filhos(tela, 'prot').map(d => ({ nome: soTexto(d.querySelector('.n')), qtd: t(d.querySelector('small')), valor: t(d.querySelector('.r')) })),
  }
}

const porobra = []
for (const [kId, oId] of [[1, 0], [2, 0], [2, 3], [2, 4], [3, 0], [4, 0], [5, 0], [6, 0]]) {
  const r = raiz()
  montarPorObra(r, dados, kId, () => {})
  if (oId) { const s = r.querySelector('#s-o'); s.value = String(oId); s.onchange() }
  const lado = r.querySelector('#lado'), secoes = lado.children
  porobra.push({
    contrato: kId, obra: oId,
    manchete: t(r.querySelector('#manchete')),
    cartoes: cartoes(r),
    titulos: ['t-bm', 't-lado', 't-acum'].map(id => t(r.querySelector('#' + id))),
    cadastro: filhos(r, 'cad').map(t),
    aviso: t(lado.querySelector('.aviso-l')) || null,
    etapas: secoes.flatMap(s => s.querySelectorAll('.et')).map(d => {
      const v = d.querySelector('.v')
      return { nome: t(d.querySelector('span')), valor: soTexto(v), qtd: t(v.querySelector('small')) }
    }),
    pendencias: secoes.flatMap(s => s.querySelectorAll('.pi')).map(d => ({
      titulo: t(d.querySelector('.l1').querySelector('span')), valor: t(d.querySelector('b')), sub: t(d.querySelector('.l2')),
    })),
    recebimentos: secoes.flatMap(s => s.querySelectorAll('.rc')).filter(d => d.querySelector('time')).map(d => ({
      texto: `${t(d.querySelector('time'))} · ${soTexto(d.querySelector('span')).trim()}`, fonte: t(d.querySelector('small')), valor: t(d.querySelector('b')),
    })),
    opcoes: filhos(r, 's-k').map(t),
  })
}

writeFileSync(fileURLToPath(new URL('../Dados/contratos.json', import.meta.url)), JSON.stringify({ dados, mapa, carteira, porobra }))
console.log(carteira.Ativos, porobra[0])
