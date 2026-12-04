using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using Alicerce.Gestao.Presentation.Contratos.Painel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

/// <summary>A visão da empresa: cascata, resultado mês a mês e as outras obras (<c>macroGeral</c>).</summary>
public sealed partial class PainelDaEmpresa : ObservableObject
{
    private readonly EscolhasDoResultado _escolhas;
    private readonly IReadOnlyList<Detalhe> _meses;
    private readonly GraficoDeColunas _grafico;

    private PainelDaEmpresa(EscolhasDoResultado escolhas, GraficoDeColunas grafico, IReadOnlyList<Detalhe> meses)
    {
        _escolhas = escolhas;
        _grafico = grafico;
        _meses = meses;
        Meses = grafico;
        Marcar(escolhas.MesDaEmpresa < meses.Count ? escolhas.MesDaEmpresa : -1);
    }

    public required string Titulo { get; init; }

    public required string Subtitulo { get; init; }

    public required IReadOnlyList<ItemDeContratos> Cascata { get; init; }

    public required string Nota { get; init; }

    public required string TituloDosMeses { get; init; }

    public required IReadOnlyList<ItemDeContratos> Outras { get; init; }

    public bool SemOutras => Outras.Count == 0;

    [ObservableProperty]
    public partial GraficoDeColunas Meses { get; set; } = GraficoDeColunas.Vazio;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMes))]
    public partial Detalhe? DetalheDoMes { get; set; }

    public bool TemMes => DetalheDoMes is not null;

    internal static (QuadroDoResultado Quadro, PainelDaEmpresa Painel) Montar(
        RecorteDoResultado recorte, EscolhasDoResultado escolhas, Func<int, ICommand> abrir)
    {
        var modelo = recorte.Modelo;
        var eco = recorte.Economica;
        var nomes = NomesDaAnalise.De(recorte.Tipo);
        var empresa = EmpresaNoPeriodo.De(recorte, recorte.NoPeriodo);
        var anterior = recorte.PeriodoAnterior is { } antes ? EmpresaNoPeriodo.De(recorte, antes) : null;
        var bases = modelo.Contratos.Select(k => (k.Ativo, Base: recorte.Base(k.Id, recorte.NoPeriodo))).ToList();
        var baseTotal = bases.Sum(b => b.Base.BaseDoPercentual);
        var baseAtivas = bases.Where(b => b.Ativo).Sum(b => b.Base.BaseDoPercentual);
        var bloqueada = bases.Any(b => b.Base.Bloqueada);
        string Sobre(decimal valor, decimal baseDoPercentual) =>
            TextoDoResultado.Pct(baseDoPercentual > 0 ? valor / baseDoPercentual : null, bloqueada);

        var margemDaEmpresa = Sobre(empresa.MargemNasObras + (eco ? empresa.EquipamentoProprio : 0), baseTotal);
        var margemDasAtivas = Sobre(empresa.MargemEmExecucao, baseAtivas);
        var comparacao = anterior is null ? string.Empty : $" · {modelo.Ano - 1}: ";

        IndicadorViewModel[] indicadores =
        [
            Indicadores.Criar(
                $"{nomes.Receita} · todas as obras", TextoDoResultado.Mi(empresa.Receita),
                $"em execução {TextoDoResultado.Mi(empresa.ReceitaEmExecucao)} · outras {TextoDoResultado.Mi(empresa.ReceitaDasOutras)}"
                    + (anterior is null ? string.Empty : comparacao + TextoDoResultado.Mi(anterior.Receita))),
            Indicadores.Criar(
                "Margem da empresa nas obras", margemDaEmpresa,
                $"nas obras em execução {margemDasAtivas}" + (eco ? " · com o aluguel das máquinas que fica no grupo" : string.Empty),
                bloqueada ? Tom.Aviso : empresa.MargemNasObras < 0 ? Tom.Alerta : Tom.Normal),
            Indicadores.Criar(
                "Estrutura (frota + escritório)", TextoDoResultado.Mi(empresa.Estrutura),
                $"{Sobre(empresa.Estrutura, baseTotal)} do {nomes.ReceitaNoTexto}"),
            Indicadores.Criar(
                "Resultado operacional", TextoDoResultado.Mi(empresa.Operacional),
                $"{Sobre(empresa.Operacional, baseTotal)} do {nomes.ReceitaNoTexto}"
                    + (anterior is null ? string.Empty : comparacao + TextoDoResultado.Mi(anterior.Operacional)),
                bloqueada ? Tom.Aviso : empresa.Operacional < 0 ? Tom.Alerta : Tom.Normal),
            Indicadores.Criar(
                eco ? "Depois da retirada de sócios" : "Resultado final", TextoDoResultado.Mi(empresa.Final),
                eco
                    ? $"retirada {TextoDoResultado.Mi(empresa.Retirada)} · financiamentos e máquinas: ver Financeira"
                    : "depois de dívida, investimentos e retirada",
                empresa.Final < 0 ? Tom.Alerta : Tom.Normal,
                eco
                    ? $"Retirada de sócios {Texto.Reais(empresa.Retirada)}. Parcelas de financiamento e compra de máquinas são caixa: estão na visão Financeira."
                    : $"Financiamentos e juros {Texto.Reais(empresa.Financiamentos)} · investimentos {Texto.Reais(empresa.Investimentos)} · retirada de sócios {Texto.Reais(empresa.Retirada)}"),
        ];

        var manchete = $"{nomes.Tipo} · a empresa {(empresa.Operacional >= 0 ? "gerou" : "perdeu")} {TextoDoResultado.Mi(Math.Abs(empresa.Operacional))} na operação e ficou em {TextoDoResultado.Mi(empresa.Final)} depois "
            + (eco ? "da retirada de sócios" : "de dívida, investimentos e retirada");

        var meses = modelo.Meses.Where(recorte.NoPeriodo)
            .Select(mes => (Mes: mes, Empresa: EmpresaNoPeriodo.De(recorte, m => m == mes), Poucas: eco && modelo.PoucaMedicao(mes)))
            .ToList();
        var noVermelho = meses.Count(m => m.Empresa.Operacional < 0);
        var tituloDosMeses = $"{noVermelho} de {meses.Count} meses no vermelho";
        var grafico = new GraficoDeColunas(
            [.. meses.Select(m => new Coluna(
                Texto.Mes(m.Mes),
                [new(m.Empresa.Operacional, m.Poucas ? CoresDoResultado.Poucas : m.Empresa.Operacional >= 0 ? CoresDoResultado.Positivo : CoresDoResultado.Critico)]))],
            $"Resultado operacional por mês: {tituloDosMeses}. Toque em um mês para ver os valores.");
        var detalhes = meses.Select(m => new Detalhe(
            Texto.Mes(m.Mes),
            [
                new(nomes.Receita, Texto.Reais(m.Empresa.Receita), CoresDoResultado.Medido),
                new("Margem nas obras", Texto.Reais(m.Empresa.MargemNasObras)),
                new("Estrutura (frota + escritório)", Texto.Reais(-m.Empresa.Estrutura)),
                new("Resultado operacional", Texto.Reais(m.Empresa.Operacional)),
            ],
            m.Poucas
                ? $"⚠ Poucas medições lançadas neste mês ({TextoDoResultado.Mi(modelo.MedidoNoMes(m.Mes))} contra a média de {TextoDoResultado.Mi(modelo.MediaDosSeisMeses(m.Mes))}): o custo entrou e a receita ainda não. Confira em Lançamentos › Medições."
                : null)).ToList();

        var painel = new PainelDaEmpresa(escolhas, grafico, detalhes)
        {
            Titulo = $"Resultado {(eco ? "econômico" : "financeiro")} da empresa · operacional {TextoDoResultado.Mi(empresa.Operacional)} ({Sobre(empresa.Operacional, baseTotal)}) · {(eco ? "depois da retirada" : "final")} {TextoDoResultado.Mi(empresa.Final)}",
            Subtitulo = eco
                ? "Tudo o que as obras mediram menos tudo o que foi gasto, pela data da nota (imposto estimado no mês da medição)"
                : "Tudo o que as obras receberam menos tudo o que foi pago",
            Cascata = Passos(empresa, recorte.Tipo, nomes),
            Nota = Explicacao(recorte, empresa, nomes, margemDaEmpresa, margemDasAtivas),
            TituloDosMeses = tituloDosMeses,
            Outras = [.. EmpresaNoPeriodo.Outras(recorte).Select((o, i) => Outra(o, i, nomes, abrir))],
        };
        return (new(manchete, indicadores), painel);
    }

    private static IReadOnlyList<ItemDeContratos> Passos(EmpresaNoPeriodo empresa, TipoDeAnalise tipo, NomesDaAnalise nomes)
    {
        var passos = empresa.Cascata(tipo);
        var extremos = passos.SelectMany(p => new[] { p.De, p.Ate }).Append(0).ToList();
        var menor = extremos.Min();
        var maior = extremos.Max();
        return [.. passos.Select((p, i) =>
        {
            var cor = p.Tipo switch
            {
                TipoDePasso.Total => p.Valor < 0 ? CoresDoResultado.Critico : i == 0 ? CoresDoResultado.Medido : CoresDoResultado.Positivo,
                TipoDePasso.Soma => CoresDoResultado.Entrada,
                _ => CoresDoResultado.Custo,
            };
            var inicio = Math.Min(p.De, p.Ate);
            var fim = Math.Max(p.De, p.Ate);
            var linhas = new List<LinhaDeDetalhe> { new("Valor", Texto.Reais(p.Valor), cor) };
            if (empresa.Receita != 0 && p.Tipo != TipoDePasso.Total)
            {
                linhas.Add(new($"% do {nomes.ReceitaNoTexto} total", TextoDoResultado.Pct(Math.Abs(p.Valor) / empresa.Receita)));
            }

            return new ItemDeContratos
            {
                Chave = $"passo{i}",
                Titulo = p.Nome,
                Valor = (p.Tipo != TipoDePasso.Total && p.Valor >= 0 ? "+" : string.Empty) + TextoDoResultado.Mi(p.Valor),
                Alerta = p.Tipo == TipoDePasso.Total && p.Valor < 0,
                Barra = maior == menor
                    ? []
                    : [new(inicio - menor, CoresDoResultado.Nada), new(fim - inicio, cor), new(maior - fim, CoresDoResultado.Nada)],
                Detalhe = new(p.Nome, linhas),
            };
        })];
    }

    private static string Explicacao(
        RecorteDoResultado recorte, EmpresaNoPeriodo empresa, NomesDaAnalise nomes, string margemDaEmpresa, string margemDasAtivas)
    {
        var mi = TextoDoResultado.Mi;
        var texto = recorte.Economica
            ? $"Por que a margem da empresa nas obras ({margemDaEmpresa}) é maior que a da lista de obras ({margemDasAtivas}): entram as obras que já terminaram ({nomes.ReceitaNoTexto} {mi(empresa.ReceitaDasOutras)}) e o aluguel das máquinas do grupo ({mi(empresa.EquipamentoProprio)}) volta para a empresa — no lugar dele entra o custo real da frota. "
                + $"Financiamentos ({mi(empresa.FinanciamentosLancados)} em parcelas lançadas no período) e compra de máquinas ({mi(empresa.ComprasDeMaquinas)}) não entram na Econômica: são movimento de caixa e estão na visão Financeira. Juros e depreciação entram aqui quando o DataMart separar. "
                + $"Guias de imposto da Matriz ({mi(empresa.GuiasDaMatriz)}) não entram de novo: o imposto está nas obras. Adiantamento a fornecedor ({mi(empresa.Adiantamento)}) vira custo quando chega a nota. "
            : $"As parcelas das máquinas pagas no período ({mi(empresa.ParcelasDaFrota)}) estão em \"Financiamentos e juros\", abaixo do operacional. "
                + $"Adiantamento a fornecedor pago: {mi(empresa.Adiantamento)} (fora do resultado). "
                + $"Escritório e Matriz têm {mi(APagarDaMatriz(recorte.Modelo))} a pagar hoje (parte é imposto): o que está atrasado não aparece no resultado financeiro. ";
        return texto + "Retirada de sócios = lançamentos \"REF. DESPESAS DIRETORIA\".";
    }

    private static decimal APagarDaMatriz(ModeloDoResultado modelo) => modelo.Dados.APagar
        .Where(a => modelo.Tipo(a.Sk) == TipoDeCentro.Administracao)
        .Sum(a => a.Total);

    private static ItemDeContratos Outra(OutraObra o, int posicao, NomesDaAnalise nomes, Func<int, ICommand> abrir) => new()
    {
        Chave = o.Contrato is { } k ? $"obra{k}" : $"centro{posicao}",
        Titulo = o.Nome + (o.RecebidoSemMedicao != 0 ? " ⚠" : string.Empty),
        Subtitulo = o.Situacao switch { "FINALIZADA" => "finalizado", "SUSPENSA" => "suspenso", var s => s },
        Complemento = $"{nomes.Receita} {TextoDoResultado.Mi(o.Receita)} · {nomes.CustoNoTexto} {TextoDoResultado.Mi(o.Custo)}",
        Valor = TextoDoResultado.Mi(o.Receita - o.Custo),
        Alerta = o.Receita - o.Custo < 0,
        Detalhe = o.RecebidoSemMedicao != 0
            ? new(o.Nome, [], $"Recebeu {Texto.Reais(o.RecebidoSemMedicao)} no período, mas não tem medição na base (desde jan/25): o custo entra e a receita não.")
            : null,
        RotuloDaAcao = o.Contrato is null ? string.Empty : "Ver todo o detalhamento",
        Acao = o.Contrato is { } id ? abrir(id) : null,
    };

    [RelayCommand]
    private void SelecionarMes(int indice) => Marcar(_escolhas.MesDaEmpresa == indice ? -1 : indice);

    private void Marcar(int indice)
    {
        _escolhas.MesDaEmpresa = indice;
        Meses = _grafico with { Selecionada = indice };
        DetalheDoMes = indice >= 0 && indice < _meses.Count ? _meses[indice] : null;
    }
}
