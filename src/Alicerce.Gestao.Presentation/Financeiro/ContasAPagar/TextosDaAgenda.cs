using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

/// <summary>Os textos da Agenda, iguais aos da web (frontend/src/paginas/contaspagar/desenho.ts).</summary>
public sealed class TextosDaAgenda(ModeloDasContasAPagar modelo, AnaliseDaAgenda analise)
{
    public const int CredoresVencidosNaTela = 10;

    private static string Comp(decimal valor) => Moeda.Compacto(valor);

    private static decimal Soma(IEnumerable<TituloClassificado> linhas) => linhas.Sum(x => x.Titulo.Valor);

    private EstadoDaAgenda Estado => analise.Estado;

    /// <summary>Descrição do período escolhido, usada no título da lista.</summary>
    public string Periodo => (Estado.Periodo == Periodos.Livre
            ? $"de {(Estado.De is { } de ? Escrita.Dia(de) : "…")} até {(Estado.Ate is { } ate ? Escrita.Dia(ate) : "…")}"
            : Periodos.Nome(Estado.Periodo).ToLowerInvariant())
        + (Estado.Dia is { } dia ? " · " + dia.Rotulo : string.Empty);

    // A manchete olha tudo em aberto, sem os filtros.
    public string Manchete =>
        $"{Comp(Soma(Todos(Periodos.SeteDias)))} em 7 dias · {Comp(Soma(Todos(Periodos.Vencidos)))} vencidos sem baixa";

    public string DetalheDaManchete
    {
        get
        {
            var antigos = Soma(Todos(Periodos.Vencidos).Where(x => modelo.Hoje.DayNumber - x.Titulo.Vencimento.DayNumber > 7));
            var maior = Todos(Periodos.SeteDias).OrderByDescending(x => x.Titulo.Valor).FirstOrDefault()?.Titulo;
            return $"{Texto.Reais(antigos)} dos vencidos têm mais de 7 dias." + (maior is null ? string.Empty
                : $" Maior conta dos próximos 7 dias: {maior.Fornecedor} · {Texto.Reais(maior.Valor)} em {Escrita.Dia(maior.Vencimento)}");
        }
    }

    public IReadOnlyList<CartaoDaAgenda> Cartoes()
    {
        CartaoDaAgenda Cartao(string periodo, string rotulo, Func<IReadOnlyList<TituloClassificado>, string> contexto, bool aviso = false)
        {
            var linhas = analise.DaBaseNoPeriodo(periodo);
            return new(periodo, rotulo, Comp(Soma(linhas)), contexto(linhas), aviso, Estado.Periodo == periodo);
        }

        string PorAtraso(IReadOnlyList<TituloClassificado> linhas)
        {
            string[] nomes = ["≤7d", "8–30d", "31–90d", ">90d"];
            return string.Join(" · ", nomes.Select(
                (nome, i) => $"{nome} {Comp(Soma(linhas.Where(x => analise.FaixaDeAtraso(x.Titulo.Vencimento) == i)))}"));
        }

        static string PorPrioridade(IReadOnlyList<TituloClassificado> linhas)
        {
            var p = AnaliseDaAgenda.PorPrioridade(linhas);
            return $"{linhas.Count} títulos · não adiável {Comp(p[0])} · crítico {Comp(p[2] + p[1] + p[3])}";
        }

        var caixa = modelo.Caixa;
        var emSete = Soma(analise.DaBaseNoPeriodo(Periodos.SeteDias));
        var saldo = modelo.Dados.Caixa;
        return
        [
            Cartao(Periodos.Vencidos, "Vencido sem baixa no ERP", PorAtraso, true),
            Cartao(Periodos.SeteDias, "Vence em 7 dias", PorPrioridade),
            Cartao(Periodos.TrintaDias, "Vence em 30 dias", PorPrioridade),
            new(null, "Caixa disponível hoje", Comp(caixa),
                caixa > 0
                    ? $"em conta {Comp(saldo.EmConta)} + folga {Comp(saldo.Folga)} · 7 dias = {Escrita.Ate(emSete / caixa, 1)}× o caixa"
                    : "saldo bancário não lançado",
                caixa != 0 && emSete > caixa, false,
                "Saldo em conta + o que ainda sobra de limite (cheque especial/conta garantida), pelo saldo lançado em "
                    + (saldo.Data is { } d ? Escrita.Dia(d) : "—") + ". A projeção completa está na Tesouraria."),
        ];
    }

    public static string TituloDoGrafico(UnidadeDoBalde unidade) => unidade switch
    {
        UnidadeDoBalde.Dia => "Quanto vence por dia",
        UnidadeDoBalde.Semana => "Quanto vence por semana",
        _ => "Quanto vence por mês",
    };

    public const string TituloDosVencidos = "Vencidos sem baixa: com quem e há quanto tempo";

    public static string RotuloDoBalde(Balde balde, UnidadeDoBalde unidade) => unidade switch
    {
        UnidadeDoBalde.Dia => Escrita.Dia(balde.De),
        UnidadeDoBalde.Semana => "sem. " + Escrita.Dia(balde.De),
        _ => Texto.Mes(balde.De),
    };

    /// <summary>Onde a agenda acumulada a partir de hoje passa o caixa; vazio quando não há o que dizer.</summary>
    public string AvisoDoCaixa(IReadOnlyList<Balde> baldes, UnidadeDoBalde unidade)
    {
        var (indice, acumulado) = analise.PassaOCaixa(baldes);
        if (indice >= 0)
        {
            return $"▶ a partir de {RotuloDoBalde(baldes[indice], unidade)} a agenda passa o caixa disponível ({Comp(modelo.Caixa)})";
        }

        return modelo.Caixa > 0 && acumulado > 0
            ? $"a agenda do período cabe no caixa disponível ({Comp(modelo.Caixa)})"
            : string.Empty;
    }

    public static Detalhe DetalheDoBalde(Balde balde, UnidadeDoBalde unidade)
    {
        var prefixo = unidade switch { UnidadeDoBalde.Dia => "Dia ", UnidadeDoBalde.Semana => "Semana de ", _ => string.Empty };
        var linhas = Prioridades.Todas
            .Select((p, i) => (p.Nome, Valor: balde.Partes[i], Cor: CoresDasContasAPagar.DaPrioridade(i)))
            .Where(p => p.Valor != 0)
            .Select(p => new LinhaDeDetalhe(p.Nome, Texto.Reais(p.Valor), p.Cor))
            .ToList();
        linhas.Add(new("Total", Texto.Reais(balde.Total)));
        if (balde.NoG90 != 0)
        {
            linhas.Add(new("no G90", Texto.Reais(balde.NoG90)));
        }

        if (balde.NoInformakon != 0)
        {
            linhas.Add(new("no Informakon", Texto.Reais(balde.NoInformakon)));
        }

        linhas.AddRange(balde.MaioresCredores.Select(
            c => new LinhaDeDetalhe("· " + (c.Nome.Length <= 32 ? c.Nome : c.Nome[..32]), Comp(c.Valor))));
        return new($"{prefixo}{RotuloDoBalde(balde, unidade)} · {balde.Quantidade} títulos", linhas);
    }

    public Detalhe DetalheDoVencido(CredorVencido credor)
    {
        string[] nomes = ["até 7 d", "8–30 d", "31–90 d", "mais de 90 d"];
        var linhas = nomes.Select((nome, i) => (nome, Valor: credor.Faixas[i])).Where(f => f.Valor != 0)
            .Select(f => new LinhaDeDetalhe("vencido há " + f.nome, Texto.Reais(f.Valor))).ToList();
        if (credor.NoG90 != 0)
        {
            linhas.Add(new("no G90", Texto.Reais(credor.NoG90)));
        }

        if (credor.NoInformakon != 0)
        {
            linhas.Add(new("no Informakon", Texto.Reais(credor.NoInformakon)));
        }

        var nota = modelo.Ativos.Contains(credor.Credor)
            ? "Ainda vende para a obra (tem título a vencer): atraso aqui pode parar o fornecimento."
            : "Sem título a vencer: pode ser só baixa pendente no ERP.";
        return new($"{modelo.NomeDoCredor(credor.Credor)} · {credor.Quantidade} títulos", linhas, nota + OutrosNomes(credor.Credor));
    }

    public string NomeNoMapa(string credor) => (modelo.Ativos.Contains(credor) ? "● " : string.Empty) + modelo.NomeDoCredor(credor);

    public static string RodapeDosVencidos(IReadOnlyList<CredorVencido> credores)
    {
        var total = credores.Sum(c => c.Total);
        var maiores = Math.Min(CredoresVencidosNaTela, credores.Count);
        return credores.Count > maiores
            ? $"Os {maiores} maiores somam {Comp(credores.Take(maiores).Sum(c => c.Total))} de {Comp(total)} · "
                + $"+ {credores.Count - maiores} credores menores: {Comp(credores.Skip(maiores).Sum(c => c.Total))}"
            : $"{credores.Count} credores · {Comp(total)}";
    }

    public string ResumoDeOnde => Estado.Dimensao == "r"
        ? "Por contrato · em aberto sem dívida bancária × a receber das medições · toque para filtrar"
        : "No período escolhido · toque para filtrar";

    public string NomeDaParte(ParteDoGasto parte) => Estado.Dimensao switch
    {
        "p" => Prioridades.Nome(parte.Chave),
        "c" => Texto.Apelido(parte.Chave),
        "f" => modelo.NomeDoCredor(parte.Chave),
        _ => parte.Chave,
    };

    /// <summary>Participação no período; por credor, a acumulada (Pareto).</summary>
    public string ParticipacaoDaParte(IReadOnlyList<ParteDoGasto> partes, int indice)
    {
        var total = TotalSelecionado;
        return Estado.Dimensao == "f"
            ? Texto.Porcento(partes.Take(indice + 1).Sum(p => p.Total) / total) + " acum."
            : Texto.Porcento(partes[indice].Total / total);
    }

    public Detalhe DetalheDaParte(IReadOnlyList<ParteDoGasto> partes, int indice)
    {
        var parte = partes[indice];
        var linhas = Prioridades.Todas
            .Select((p, i) => (p.Nome, Valor: parte.Partes[i], Cor: CoresDasContasAPagar.DaPrioridade(i)))
            .Where(p => p.Valor != 0)
            .Select(p => new LinhaDeDetalhe(p.Nome, Texto.Reais(p.Valor), p.Cor))
            .ToList();
        linhas.Add(new("% do período", Texto.Porcento(parte.Total / TotalSelecionado)));
        var porCredor = Estado.Dimensao == "f";
        if (porCredor)
        {
            linhas.Add(new($"Os {indice + 1} maiores credores somam", Texto.Porcento(partes.Take(indice + 1).Sum(p => p.Total) / TotalSelecionado)));
        }

        var titulo = porCredor ? modelo.NomeDoCredor(parte.Chave) : Estado.Dimensao == "p" ? Prioridades.Nome(parte.Chave) : parte.Chave;
        return new(titulo, linhas, porCredor && modelo.NomesNoErp(parte.Chave).Count > 0 ? OutrosNomes(parte.Chave).Trim(' ', '·') : null);
    }

    public string NotaDeOnde(IReadOnlyList<ParteDoGasto> partes, int naTela)
    {
        if (Estado.Dimensao == "f")
        {
            var total = TotalSelecionado;
            var acumulado = 0m;
            var quantos = 0;
            foreach (var parte in partes)
            {
                acumulado += parte.Total;
                quantos++;
                if (acumulado >= total * 0.8m)
                {
                    break;
                }
            }

            return $"{quantos} de {partes.Count} credores = 80% do período";
        }

        return partes.Count > naTela ? $"+ {partes.Count - naTela} outros: {Comp(partes.Skip(naTela).Sum(p => p.Total))}" : string.Empty;
    }

    public static string Cobertura(CoberturaDaObra obra) => Escrita.Ate(obra.Cobertura, 2) + "×";

    public static Detalhe DetalheDaObra(CoberturaDaObra obra)
    {
        List<LinhaDeDetalhe> linhas = [new("Deve (em aberto)", Texto.Reais(obra.Deve), CoresDasContasAPagar.Deve)];
        if (obra.Vencido != 0)
        {
            linhas.Add(new("· dos quais vencidos", Texto.Reais(obra.Vencido)));
        }

        linhas.Add(new("Tem a receber", Texto.Reais(obra.Obra.AReceber), CoresDasContasAPagar.AReceber));
        linhas.Add(new("Cobertura", Cobertura(obra)));
        return new(obra.Obra.Contrato, linhas,
            (obra.Cobertura < 1 ? "A obra deve mais do que tem a receber." : "O que a obra tem a receber cobre o que ela deve.")
            + " Centros: " + string.Join(", ", obra.Obra.Centros));
    }

    public string TituloDaLista => "Títulos · " + Periodo;

    public static string Rodape(IReadOnlyList<ResumoDaAgenda<TituloClassificado>> tabela)
    {
        var linhas = tabela.Sum(r => r.Linhas.Count);
        return $"{tabela.Count} {Escrita.Plural(tabela.Count, "linha-resumo", "linhas-resumo")} · "
            + Texto.Reais(Agrupamento.SomaEmCentavos(tabela.Select(r => r.Resumo.Valor)) / 100)
            + (linhas > tabela.Count ? $" · {linhas} títulos" : string.Empty);
    }

    public string CabecalhoDoDia(DateOnly dia)
    {
        var distancia = dia.DayNumber - modelo.Hoje.DayNumber;
        return $"{Escrita.DiaComAno(dia)} · {Escrita.DiaDaSemana(dia)}"
            + (distancia < 0 ? $" · vencido há {-distancia} dias" : distancia == 0 ? " · hoje" : string.Empty);
    }

    /// <summary>Vencimento na linha; a seta avisa que a conta foi levada ao próximo dia útil.</summary>
    public string Vencimento(ResumoDeTitulos titulo) =>
        Escrita.Dia(titulo.Vencimento) + (analise.Dia(titulo.Vencimento) != titulo.Vencimento ? " →" : string.Empty);

    public static string RotuloParcial(ResumoDaAgenda<TituloClassificado> resumo) =>
        resumo.Parcial ? "parcial · total da conta " + Texto.Reais(resumo.ValorTotal) : string.Empty;

    public string RotuloDoValor => (Estado.Filtros.Minimo, Estado.Filtros.Maximo) switch
    {
        ({ } min, { } max) => $"Valor {Comp(min)} a {Comp(max)}",
        (null, { } max) => $"Valor até {Comp(max)}",
        ({ } min, null) => $"Valor a partir de {Comp(min)}",
        _ => string.Empty,
    };

    /// <summary>O que está ligado na barra de filtros.</summary>
    public IReadOnlyList<string> FiltrosLigados()
    {
        var f = Estado.Filtros;
        string?[] itens =
        [
            f.Erp is null ? null : "ERP: " + Erps.Nome(f.Erp),
            f.Obra is null ? null : "Obra: " + f.Obra,
            f.Grupo is null ? null : "Grupo: " + f.Grupo,
            f.Subgrupo is null ? null : "Subgrupo: " + f.Subgrupo,
            f.Credor is null ? null : "Credor: " + modelo.NomeDoCredor(f.Credor),
            f.Prioridade is null ? null : "Prioridade: " + Prioridades.Nome(f.Prioridade),
            f.Busca.Length == 0 ? null : $"Busca: \"{f.Busca}\"",
            RotuloDoValor.Length == 0 ? null : RotuloDoValor,
            Estado.Dia is null ? null : "Só " + Estado.Dia.Rotulo,
        ];
        return [.. itens.OfType<string>()];
    }

    private decimal TotalSelecionado => Soma(analise.Selecionados) is var total && total != 0 ? total : 1;

    private IEnumerable<TituloClassificado> Todos(string periodo) =>
        modelo.Titulos.Where(x => analise.NoPeriodo(x.Titulo.Vencimento, periodo));

    private string OutrosNomes(string credor) => modelo.NomesNoErp(credor) is { Count: > 0 } nomes
        ? " · nomes no ERP: " + string.Join(" / ", nomes)
        : string.Empty;
}
