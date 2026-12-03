using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;

/// <summary>Os textos dos cartões e da manchete, iguais aos de frontend/src/paginas/folha/desenho.ts.</summary>
public sealed class TextosDaFolha(ModeloDaFolha modelo, AnaliseDaFolha analise)
{
    private int Ano => modelo.Dados.Hoje.Year;

    private FiltroDaFolha Filtro => analise.Filtro;

    public string NomeDoTipo => Filtro.Tipo is null ? "Folha" : analise.Series[0].Nome;

    public string Selecao => string.Join(" · ", new[]
    {
        NomeDoTipo,
        Filtro.Local is null ? null : Categorias.NomeDoLocal(Filtro.Local).ToLowerInvariant(),
        Filtro.Obra,
    }.Where(t => t is not null));

    public string Periodo => Filtro.Ano switch
    {
        null => $"12 meses ({FaixaDeMeses(modelo.Ultimos12)})",
        { } a when a == Ano => $"{FaixaDeMeses(analise.Periodo)} (parcial)",
        { } a => a.ToString("0", System.Globalization.CultureInfo.InvariantCulture),
    };

    public string Manchete
    {
        get
        {
            var c = analise.Comparar();
            var rescisoes = Filtro.Tipo == Categorias.Rescisao ? analise.Rescisoes(analise.Periodo) : 0;
            return $"{Periodo}: {Selecao} {Moeda.Compacto(c.Total)} ({Moeda.Compacto(c.MediaMensal)}/mês)"
                + (c.Variacao is { } v ? $" · {ComSinal(v)} vs {c.AnoAnterior}" : string.Empty)
                + $" · {DeCadaCem(c.SobreMedido)} de cada R$ 100 medidos"
                + (rescisoes > 0
                    ? $" · {rescisoes} rescisões ({Texto.Porcento(analise.RescisoesSobreSalarioDoPeriodo())} do salário)"
                    : string.Empty);
        }
    }

    public IReadOnlyList<IndicadorViewModel> Indicadores() =>
        [PorMes(), SobreMedido(), Estrutura(), DecimoEFerias(), Encargos()];

    public static string DeCadaCem(decimal razao) => "R$ " + Texto.Numero(razao * 100);

    private static string ComSinal(decimal razao) => (razao >= 0 ? "+" : string.Empty) + Texto.Porcento(razao);

    private static string FaixaDeMeses(IReadOnlyList<DateOnly> meses) =>
        meses.Count == 0 ? string.Empty : $"{Texto.Mes(meses[0])}–{Texto.Mes(meses[^1])}";

    private IndicadorViewModel PorMes()
    {
        var c = analise.Comparar();
        var semSalario = c.MesesSemSalario == 0 ? string.Empty
            : $" · {c.MesesSemSalario} {(c.MesesSemSalario > 1 ? "meses" : "mês")} sem salário lançado";
        var comparacao = c.Variacao is { } v ? $" · {ComSinal(v)} vs mesmos meses de {c.AnoAnterior}"
            : c.AnoAnterior is null ? string.Empty : " · sem base no ano anterior";
        return new(
            $"{NomeDoTipo} por mês", Moeda.Compacto(c.MediaMensal),
            $"{Periodo}: total {Moeda.Compacto(c.Total)}{semSalario}{comparacao}",
            c.Variacao > 0.25m ? Tom.Aviso : Tom.Normal,
            new(Selecao, [], $"Média mensal paga no período ({Selecao}), pela data do pagamento."
                + (modelo.SemSalario.Count > 0
                    ? " Meses sem salário de obra lançado ficam fora da comparação com o ano anterior."
                    : string.Empty)));
    }

    private IndicadorViewModel SobreMedido()
    {
        var c = analise.Comparar();
        var contexto = string.Join(" · ", new[]
        {
            c.SobreRecebido is { } r ? $"sobre o recebido: {DeCadaCem(r)}" : null,
            c.SobreMedidoAnterior is { } a ? $"{c.AnoAnterior}: {DeCadaCem(a)}" : null,
        }.Where(t => t is not null));
        return new(
            $"{NomeDoTipo} ÷ medido", $"{DeCadaCem(c.SobreMedido)} de cada R$ 100",
            contexto.Length == 0 ? Periodo : contexto, Tom.Normal,
            new($"{NomeDoTipo} ÷ medido", [], $"{NomeDoTipo} paga no período sobre o medido "
                + $"{(Filtro.Obra is null ? "nas obras" : "da obra")} (parte da Alicerce). Pagamento × medição por "
                + "competência: num período curto a proporção oscila."));
    }

    private IndicadorViewModel Estrutura()
    {
        var e = analise.CompararEstrutura();
        var (minimo, maximo) = ComparacaoDaEstrutura.FaixaDoTcu;
        var anterior = e.Anterior is { } a ? $" · {e.AnoAnterior}: {Texto.Numero(a * 100)}" : string.Empty;
        return new(
            "Estrutura ÷ medido", $"{DeCadaCem(e.Total)} de cada R$ 100",
            $"escritório {Texto.Numero(e.Escritorio * 100)} · equipamentos {Texto.Numero(e.Equipamentos * 100)}{anterior}"
                + $" · sobre o recebido: {Texto.Numero(e.SobreRecebido * 100)}",
            e.AcimaDoTcu ? Tom.Aviso : Tom.Normal,
            new($"Estrutura administrativa · {Periodo}",
            [
                new("Escritório (Escritório Central + Matriz)", Texto.Reais(e.ValorDoEscritorio), "Escritorio"),
                new("Equipamentos (manutenção)", Texto.Reais(e.ValorDosEquipamentos), "Serie1"),
                new("Medido no período", Texto.Reais(e.Medido)),
                new("À parte · parcelamento Receita", DeCadaCem(e.Parcelamento)),
                new("À parte · processos trabalhistas", DeCadaCem(e.Processos)),
                new("À parte · retirada de sócios", DeCadaCem(e.Retirada)),
            ],
            "Não muda com Tipo, Local e Obra. Referência (TCU, Acórdão 2622/2013): administração central de obra "
                + $"pública ≈ R$ {Texto.Numero(minimo * 100)} a R$ {Texto.Numero(maximo * 100)} de cada R$ 100 do preço — vale para o escritório."));
    }

    private IndicadorViewModel DecimoEFerias()
    {
        var anterior = Ano - 1;
        if (Filtro.Ano is { } a && a != Ano)
        {
            var sufixo = (a % 100).ToString("00", System.Globalization.CultureInfo.InvariantCulture);
            return new(
                $"13º e férias pagos nov–dez/{sufixo}", Moeda.Compacto(analise.PagoNoFimDoAno(a)),
                $"PLR de dez/{sufixo}: {Moeda.Compacto(modelo.Total(new(a, 12, 1), Categorias.Plr))} · realizado (caixa)",
                Tom.Normal,
                new("13º e férias", [], "O que saiu do caixa em novembro e dezembro com 13º salário e férias."));
        }

        var p = analise.PreverPico();
        return new(
            "Pico previsto nov–dez (13º e férias)", Moeda.Compacto(p.Previsto),
            $"lançado no ERP: {Moeda.Compacto(p.LancadoNoErp)} · 2ª parcela {Moeda.Compacto(p.SegundaParcela)} + férias "
                + $"{Moeda.Compacto(p.Ferias)} + FGTS",
            p.PoucoLancado ? Tom.Aviso : Tom.Normal,
            new("Pico previsto nov–dez", [], $"Previsão de caixa para nov–dez/{Ano}: 2ª parcela do 13º ≈ a 1ª já paga em "
                + $"{Ano} ({Texto.Reais(p.PrimeiraParcela)}; as duas são metade do salário) + férias pagas em nov–dez/{anterior} "
                + $"({Texto.Reais(p.FeriasDoAnoAnterior)}, sem o 13º) corrigidas pelo salário (×{Texto.Numero(p.FatorDeSalario)}: "
                + $"3 últimos meses × mesmos meses do ano anterior) + 8% de FGTS. PLR de dez/{anterior}: "
                + $"{Texto.Reais(p.PlrDeDezembroAnterior)} (à parte). Lançado no ERP para nov–dez: {Texto.Reais(p.LancadoNoErp)}. "
                + "Folha toda, não muda com os filtros."));
    }

    private IndicadorViewModel Encargos()
    {
        var e = analise.Encargos();
        var anterior = Ano - 1;
        var (de, para) = (Texto.Numero(e.InssPorFgtsAnterior, 1), Texto.Numero(e.InssPorFgtsAtual, 1));
        string contexto;
        if (e.VencidoDesde is { } desde)
        {
            contexto = $"{Moeda.Compacto(e.InssVencido)} de INSS vencido desde {Formato.Data(desde)}";
        }
        else if (e.MesesComInssBaixo.Count > 0)
        {
            contexto = $"INSS baixo em {string.Join(", ", e.MesesComInssBaixo.Select(Texto.Mes))} (guia atrasada?)"
                + (e.Queda ? $" · INSS ÷ FGTS: {de}× em {anterior} → {para}× em {Ano}" : string.Empty);
        }
        else
        {
            contexto = e.Queda ? $"INSS ÷ FGTS caiu de {de}× em {anterior} para {para}× em {Ano}" : $"do salário pago · {Periodo}";
        }

        return new(
            e.Alerta ? "Alerta: encargos ÷ salário" : "Encargos ÷ salário",
            $"INSS {Texto.Porcento(e.Inss)} · FGTS {Texto.Porcento(e.Fgts)}",
            contexto,
            e.Alerta ? Tom.Alerta : e.Queda ? Tom.Aviso : Tom.Normal,
            new("Encargos ÷ salário, mês a mês",
                [.. e.UltimosMeses.Select(m => new LinhaDeDetalhe(
                    Texto.Mes(m.Mes) + (m.InssBaixo ? " (INSS baixo)" : string.Empty),
                    $"INSS {Moeda.Compacto(m.Inss)} · FGTS {Moeda.Compacto(m.Fgts)} · "
                        + (m.SobreSalario is { } s ? Texto.Porcento(s) : "—"),
                    m.InssBaixo ? "Bad" : null))],
                "Mês marcado: INSS abaixo da metade do normal dos 6 meses anteriores — costuma ser guia paga com atraso. "
                    + $"INSS ÷ FGTS: {de}× em {anterior}, {para}× em {Ano}. Folha toda, não muda com os filtros."));
    }
}
