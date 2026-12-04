// Gera tests/Dados/inicio.json: os números das portas do Início pelo resumoTesouraria e pelo modelo ORIGINAIS da
// web, sobre dados sintéticos (as bases de tesouraria.json e contratos inventados aqui).
// Uso: node tests/Paridade/gerar-inicio.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'

const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const paginas = join(web, 'frontend', 'src', 'paginas')
const destino = join(tmp, 'inicio')
mkdirSync(destino, { recursive: true })
copyFileSync(join(paginas, 'tesouraria', 'receber.ts'), join(destino, 'receber.ts'))
copyFileSync(join(paginas, 'contratos', 'modelo.ts'), join(destino, 'modelo.ts'))
writeFileSync(join(destino, 'conferir.ts'), 'export const botaoConferir = (..._: unknown[]) => {}\n')
writeFileSync(join(destino, 'desenho.ts'), readFileSync(join(paginas, 'tesouraria', 'desenho.ts'), 'utf8')
  .replace("'../../conferir'", "'./conferir.ts'")
  .replace("'./receber'", "'./receber.ts'"))

const { resumoTesouraria } = await import(pathToFileURL(join(destino, 'desenho.ts')))
const { modelo, soma, comp, dBR } = await import(pathToFileURL(join(destino, 'modelo.ts')))

const dados = nome => fileURLToPath(new URL(`../Dados/${nome}`, import.meta.url))
const bases = JSON.parse(readFileSync(dados('tesouraria.json'), 'utf8')).bases

// Textos da porta Financeiro (paginas/Inicio.tsx).
const tesouraria = Object.fromEntries(Object.entries(bases).map(([nome, D]) => {
  const r = resumoTesouraria(D)
  return [nome, {
    posicao: comp(r.posicao, 1),
    situacao: r.falta ? `Falta de caixa de ${comp(r.falta, 1)} na semana de ${dBR(r.semana)}` : 'O caixa cobre as próximas 13 semanas',
  }]
}))

// ---------- contratos inventados ----------
const obra = (id, contrato) => ({ id, contrato, nome: `Obra ${id}`, codigo: null, orgao: id % 2 ? 'RODOVIAS' : 'OUTRO', ativa: true })
const medicao = (i) => ({
  id: i, obra: 1 + (i % 4), tipo: i % 5 === 0 ? 'REAJUSTE' : 'MEDICAO', bm: i % 7 === 0 ? null : i,
  comp: `2026-${String(1 + (i % 11)).padStart(2, '0')}-01`, bruto: 100000 + i * 1234.56, ret: 5000 + i * 10.5,
  status: 'Protocolo', prot: i % 3 === 0, processo: i % 4 === 0 ? 'Aguardando empenho' : null,
  protocolo: i % 10 === 0 ? 'P-1' : null, unidade: null, situacao: null,
  tramitou: i % 6 === 0 ? `2026-${String(1 + (i % 9)).padStart(2, '0')}-15` : null, entrega: null,
  paga: i % 8 === 0, rec_erp: i % 9 === 0 ? 2000 : null, ult_rec: null,
  pendente: i % 8 === 0 ? 0 : i % 13 === 0 ? null : 40000 + i * 987.65,
})
const contratos = {
  hoje: '2026-12-03',
  contratos: [
    { id: 1, nome: 'Contrato Teste Um', situacao: 'ATIVA', valor: 5000000, aditivo: null },
    { id: 2, nome: 'Contrato Teste Dois', situacao: 'FINALIZADA', valor: null, aditivo: 100000 },
  ],
  cidades: [{ id: 1, cidade: 'Cidade Teste' }],
  obras: [obra(1, 1), obra(2, 1), obra(3, 2), obra(4, 2)],
  medicoes: Array.from({ length: 40 }, (_, i) => medicao(i + 1)),
  recebimentos: [{ id: 1, data: '2026-11-10', valor: 1500.5, fonte: 'G90', base: 'BRUTO' }],
  centros: [{ contrato: 1, sk: 10, nome: 'Centro Teste', origem: 'AMBOS', g90: '111', informakon: '222' }],
  obra_centro: [{ obra: 1, sk: 11, nome: 'Centro da Obra', origem: 'NOVO', g90: null, informakon: '333' }],
}
const M = modelo(contratos).M, P = M.filter(m => m.pend > 0)
const porta = {
  aReceber: comp(soma(P, m => m.pend), 1),
  alerta: `${comp(soma(P.filter(m => m.nivel === 3), m => m.pend), 1)} parados há +60 dias no órgão`,
  etapas: [P.filter(m => m.tipo === 'MEDICAO' && !m.noOrgao), P.filter(m => m.tipo === 'MEDICAO' && m.noOrgao), P.filter(m => m.tipo === 'REAJUSTE')]
    .map(L => soma(L, m => m.pend)),
}

writeFileSync(dados('inicio.json'), JSON.stringify({ tesouraria, contratos, porta }))
console.log(tesouraria, porta)
