using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;
using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

/// <summary>A ficha do beneficiário pronta para a tela.</summary>
public sealed record FichaNaTela(
    string Nome, string Identificacao, IReadOnlyList<QuadroDaFicha> Quadros, GraficoDeColunas MesAMes,
    IReadOnlyList<BarraDaFicha> PorObra, IReadOnlyList<BarraDaFicha> PorTipo, IReadOnlyList<ItemDeLancamento> Lancamentos)
{
    public bool SemPagamentoNoPeriodo => Lancamentos.Count == 0;

    public static FichaNaTela De(ModeloDoFluxo modelo, FichaDoBeneficiario f)
    {
        static List<BarraDaFicha> Barras(IReadOnlyList<ParteDoPago> partes)
        {
            var maior = partes.Count > 0 ? partes[0].Valor : 1;
            return
            [
                .. partes.Select(p => new BarraDaFicha(
                    p.Nome, Moeda.Compacto(p.Valor),
                    [new(p.Valor, CoresDoFluxo.AnoAtual), new(maior - p.Valor, string.Empty)])),
            ];
        }

        var meses = new GraficoDeColunas(
            [
                .. f.Meses.Select(m => new Coluna(
                    Texto.Mes(m.Mes),
                    [new(m.Valor, m.Mes.Year < modelo.Hoje.Year ? "FlxAnoAntigo" : CoresDoFluxo.AnoAtual)])),
            ],
            "Pago mês a mês desde jan/25: " + string.Join("; ", f.Meses.Where(m => m.Valor != 0)
                .Select(m => $"{Texto.Mes(m.Mes)} {Moeda.Compacto(m.Valor)}")));
        return new(
            f.Nome, TextosDaFicha.Identificacao(f),
            [.. TextosDaFicha.Quadros(f).Select(q => new QuadroDaFicha(q.Rotulo, q.Valor, q.Contexto))],
            meses, Barras(f.PorObra), Barras(f.PorTipo),
            [
                .. f.Lancamentos.Select(s => new ItemDeLancamento(
                    Formato.Data(s.Data), Texto.Apelido(s.Obra), Texto.Reais(s.Valor), ErpsDoFluxo.Nome(s.Erp), s.Historico, false, null)),
            ]);
    }
}
