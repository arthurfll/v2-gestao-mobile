// Gera tests/Dados/relatorio.json: o que o desenho.ts e o filtros.ts ORIGINAIS do Relatório de medições escrevem
// sobre respostas inventadas aqui. Uso: node tests/Paridade/gerar-relatorio.mjs <caminho-do-v2-alicerce> <pasta-temporaria>
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'

const [web, tmp] = process.argv.slice(2)
if (!web || !tmp) throw new Error('informe o v2-alicerce e uma pasta temporária')
const destino = join(tmp, 'relatorio')
mkdirSync(destino, { recursive: true })
const origem = join(web, 'frontend', 'src', 'paginas', 'relatorio-medicoes')
writeFileSync(join(destino, 'filtros.ts'), readFileSync(join(origem, 'filtros.ts'), 'utf8'))
writeFileSync(join(destino, 'desenho.ts'), readFileSync(join(origem, 'desenho.ts'), 'utf8').replaceAll("from './filtros'", "from './filtros.ts'"))
const d = await import(pathToFileURL(join(destino, 'desenho.ts')))

// ---------- dados inventados ----------
const nota = (numero, extra = {}) => ({ numero, data: '2026-10-02', valor: 100000.5, liquido: 93000, aberto: 1500.25, retencao: null, ...extra })
let proximo = 200
const linha = (extra = {}) => {
  const id = ++proximo
  return {
    id, contrato_id: 1, contrato: 'Contrato Alfa', obra_id: 10, obra: 'Obra Um', bm: id - 200, tipo: 'MEDICAO', competencia: '2026-07',
    bruto: 200000 + id, retencao: 13000.4, recebido: 1000, saldo: 150000.25 + id, status: 'Em elaboração', processo: null,
    protocolo: null, unidade: null, situacao: null, tramitou: null, entrega: null, etapa: 'empresa', etapa_n: 1, dias: 40,
    sem_data: false, parado60: false, alerta30: false, idade_txt: 'Medida há 40 dias', sem_nfs: true, notas: [], ...extra,
  }
}
const linhas = [
  linha(),
  linha({ retencao: null, status: null, idade_txt: '', bm: null, competencia: null }),
  linha({ etapa: 'analise', etapa_n: 3, processo: 'Em análise', protocolo: 'P-1', alerta30: true, idade_txt: '45 dias sem andamento', notas: [nota('10'), nota(null, { data: null })], sem_nfs: false }),
  linha({ etapa: 'pagamento', etapa_n: 5, processo: '  ', parado60: true, alerta30: true, retencao: 0, status: '  ' }),
  linha({ tipo: 'REAJUSTE', etapa: 'empenho', etapa_n: 4, processo: 'Aguardando empenho', protocolo: 'R-1' }),
]
const opcoes = {
  contratos: [{ id: 1, nome: 'Contrato Alfa' }],
  obras: [{ id: 10, nome: 'Obra Um', contrato_id: 1 }],
  competencias: ['2026-06', '2026-07'],
}
const nulos = { contrato: null, obra: null, de: null, ate: null, tipo: null, etapa: null, condicao: null, kpi: null }
const filtros = [
  nulos,
  { ...nulos, contrato: 1, obra: 10, de: '2026-06', ate: '2026-07', tipo: 'MEDICAO', etapa: 'empresa', condicao: 'semnfs', kpi: 'protocolo' },
  { ...nulos, contrato: 99, obra: 98, de: '2026-06', tipo: 'REAJUSTE', etapa: 'analise', condicao: 'parado', kpi: 'parado' },
  { ...nulos, ate: '2026-07', etapa: 'empenho', kpi: 'medicao' },
  { ...nulos, etapa: 'pagamento', kpi: 'reajuste' },
]
const resposta = f => ({
  hoje: '2026-12-03', extraido_em: '2026-12-03T14:05:09Z', erp_lido_em: '2026-12-03T09:05:00Z', fonte: 'gold.vw_PrevisaoRecebimento.PendenteLiquido',
  filtros: f, opcoes,
  kpis: { total: 900000.5, medicao: 700000, reajuste: 200000.5, sem_protocolo: 300000, parado60: 150000.75, qtd: 7 },
  lista: { qtd: f.kpi ? 1 : 5, saldo: 123456.78, bruto: 999999.99, retencao_informada: 39001.2, qtd_retencao_nao_informada: f.kpi ? 0 : 1, recebido: 4000 },
  grupos: [{ chave: 'G', tipo: 'MEDICAO', rotulo: 'Contrato Alfa › Obra Um', contrato_id: 1, contrato: 'Contrato Alfa', obra_id: 10, obra: 'Obra Um', nup: null, subtotal_recorte: 123456.78, saldo_nup: null, bms_nup: null, linhas }],
})

const texto = s => s.replaceAll('\u00a0', ' ')
const casos = filtros.map(f => {
  const r = resposta(f)
  const destaque = d.destaque(r)
  const rodape = d.rodape(r.lista)
  return {
    resposta: r,
    web: {
      chips: d.chips(f, opcoes),
      titulo: d.tituloLista(f.kpi),
      destaque: texto(d.moeda(destaque.valor)),
      // o prefixo é escrito pela tela (RelatorioMedicoes.tsx)
      contexto: f.kpi ? `Saldo da lista filtrada · ${destaque.texto}` : destaque.texto,
      cartoes: d.CARTOES_KPI.map(k => texto(d.moeda(d.valorKpi(r.kpis, k)))),
      retencao: texto(rodape.textoRetencao),
      linhas: linhas.map(l => ({
        status: d.linhaStatus(l).status, detalhe: d.linhaStatus(l).detalhe, idade: d.textoIdade(l), classe: d.classeIdade(l),
        retencao: texto(d.textoRetencao(l.retencao)), competencia: d.mesCurto(l.competencia),
      })),
      extraido: d.dataHoraBR(r.extraido_em),
      consulta: d.caminhoRelatorio(f),
    },
  }
})
writeFileSync(join(fileURLToPath(new URL('../Dados/', import.meta.url)), 'relatorio.json'), JSON.stringify(casos, null, 1) + '\n')
console.log(casos.length, 'casos')
