using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Contratos.PorObra;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using Alicerce.Gestao.Presentation.Contratos.Painel;

namespace Alicerce.Gestao.Presentation.Contratos.PorObra;

/// <summary>Os textos de <c>montarPorObra</c> (frontend/src/paginas/contratos/porobra.ts).</summary>
public sealed class TextosDaObra(AnaliseDaObra analise)
{
    private const string SemCentro = "sem centro de custo — ligar em Lançar dados › Obras";

    public string Manchete
    {
        get
        {
            var a = analise;
            var nome = Texto.Apelido(a.Obra?.Nome ?? a.Contrato.Nome);
            string texto;
            if (a.SemProtocolo.Count > 0)
            {
                var obras = a.SemProtocolo.Select(m => Texto.Apelido(m.Obra.Nome)).Distinct().ToList();
                var onde = a.TodasDeVarias
                    ? $" em {TextosDeContratos.Plural(obras.Count, "obra", "obras")}: {string.Join(", ", obras.Take(3))}{(obras.Count > 3 ? "…" : string.Empty)}"
                    : $" ({string.Join(", ", a.SemProtocolo.Select(Rotulo))})";
                texto = $"{nome}: {Moeda.Compacto(a.SemProtocolo.Sum(m => m.Pendente), 1)} medidos ainda sem protocolo{onde}";
            }
            else
            {
                texto = a.Pendentes.Count > 0
                    ? $"{nome}: {Moeda.Compacto(a.Pendente, 1)} a receber em {Itens(a.Pendentes.Count)}"
                    : $"{nome}: nada a receber — tudo recebido";
            }

            return a.Contrato.Alerta is null ? texto : $"{texto} · ⚠ {a.Contrato.Alerta}";
        }
    }

    /// <summary>"⚠ Valor do contrato não cadastrado."; nulo quando o cadastro está em ordem.</summary>
    public string? Aviso => analise.Contrato.Alerta is { } alerta ? $"⚠ {char.ToUpperInvariant(alerta[0])}{alerta[1..]}." : null;

    public string Identificacao
    {
        get
        {
            var a = analise;
            var orgao = a.Orgao == ObraDoContrato.Prefeitura ? "prefeitura"
                : a.Orgao == ObraDoContrato.SopRodovias ? "SOP Rodovias" : "SOP Edificações";
            var cidades = a.Cidades.Count == 0
                ? string.Empty
                : $" · {string.Join(", ", a.Cidades.Take(3))}{(a.Cidades.Count > 3 ? $" +{a.Cidades.Count - 3}" : string.Empty)}";
            return $"{a.Obra?.Nome ?? a.Contrato.Nome} · {orgao}{cidades}";
        }
    }

    public string Erp
    {
        get
        {
            var centros = analise.Centros;
            return centros.Count == 0
                ? "ERP: " + SemCentro
                : "ERP: " + string.Join(' ', centros.Take(2).Select(Centro))
                    + (centros.Count > 2 ? $" +{centros.Count - 2}" : string.Empty);
        }
    }

    public string TituloDoLado => analise.Pendentes.Count > 0
        ? $"A receber: {Moeda.Compacto(analise.Pendente, 1)} em {Itens(analise.Pendentes.Count)}"
        : "Nada a receber";

    public string TituloDasMedicoes
    {
        get
        {
            var a = analise;
            if (a.TodasDeVarias)
            {
                return $"Medido por mês nas {a.Obras.Count} obras (líquido) · escolha uma obra para ver BM a BM";
            }

            var reajustes = a.Medicoes.Count(m => m.Reajuste);
            return $"{a.Medicoes.Count - reajustes} medições{(reajustes > 0 ? $" e {reajustes} reajustes" : string.Empty)} (líquido) · "
                + (a.Pendentes.Count > 0 ? $"{a.Pendentes.Count} ainda a receber" : "tudo recebido");
        }
    }

    public string TituloDoAcumulado
    {
        get
        {
            var meses = analise.Acumulado();
            if (meses.Count == 0)
            {
                return string.Empty;
            }

            var ultimo = meses[^1];
            var referencia = analise.ValorDeReferencia;
            return (referencia != 0
                    ? $"{Texto.Porcento(ultimo.Medido / referencia)} do contrato medido"
                    : $"{Moeda.Compacto(ultimo.Medido, 1)} medidos")
                + " · " + (ultimo.FaltaReceber > 1000 ? $"falta receber {Moeda.Compacto(ultimo.FaltaReceber, 1)}" : "tudo recebido");
        }
    }

    public static string Rotulo(MedicaoAnalisada m) => (m.Reajuste ? "Reajuste " : string.Empty) + TextosDeContratos.Bm(m.Dados.Bm);

    /// <summary>
    /// O que interessa é o líquido: quanto a nota vale, quanto entrou e quanto falta; bruto e retenção ficam como
    /// referência.
    /// </summary>
    public static Detalhe Coluna(ColunaDeMedicoes c)
    {
        var m = c.Itens[0];
        var uma = c.Itens.Count == 1;
        var mes = Texto.Mes(c.Competencia);
        var linhas = new List<LinhaDeDetalhe>
        {
            new("Líquido da nota", Texto.Reais(c.Liquido)),
            new("Recebido (líquido)", Texto.Reais(c.Recebido), CoresDeContratos.Recebido),
            new("A receber (líquido)", Texto.Reais(c.Pendente), uma ? CoresDeContratos.DoNivel(m.Nivel) : null),
        };
        if (uma)
        {
            linhas.Add(new("Situação", m.Etapa + (m.Pendente != 0 ? " · " + m.Quando : string.Empty)));
            if (!string.IsNullOrEmpty(m.Dados.Protocolo))
            {
                linhas.Add(new("Protocolo", m.Dados.Protocolo));
            }

            if (m.Recebimentos.Count > 0)
            {
                linhas.Add(new("Recebido no ERP em", string.Join(", ", m.Recebimentos.Select(r => TextosDeContratos.DiaEMes(r.Data)))));
            }
        }

        return new(
            uma ? $"{Rotulo(m)} · {mes}" : $"{mes} · {c.Itens.Count} medições",
            linhas,
            $"Bruto {Texto.Reais(c.Itens.Sum(x => x.Dados.Bruto))} − retenção {Texto.Reais(c.Itens.Sum(x => x.Dados.Retencao))}");
    }

    public IReadOnlyList<IndicadorDeContratos> Indicadores()
    {
        var a = analise;
        var k = a.Contrato;
        var medicoes = a.Medicoes.Count(m => !m.Reajuste);
        return
        [
            DoContrato(),
            new(
                "Medido (bruto)",
                Moeda.Compacto(a.Medido),
                !a.Parcial && !k.SemValor && !k.Concluido && k.Total != 0
                    ? $"{Texto.Porcento(a.Medido / k.Total)} do contrato"
                    : $"{medicoes} medições",
                detalhe: new(
                    "Medido (bruto)",
                    [
                        new("Recebido", Texto.Reais(a.Recebido), CoresDeContratos.Recebido),
                        new("A receber", Texto.Reais(a.Pendente), CoresDeContratos.AReceber),
                        new("Retenção (impostos na nota)", Texto.Reais(a.Retencao), CoresDeContratos.SemPendencia),
                    ]),
                barra:
                [
                    new(a.Recebido, CoresDeContratos.Recebido), new(a.Pendente, CoresDeContratos.AReceber),
                    new(a.Retencao, CoresDeContratos.SemPendencia),
                ]),
            new(
                "Recebido (líquido)",
                Moeda.Compacto(a.Recebido),
                a.Medicoes.Any(m => m.Dados.RecebidoErp is { } r && r != 0 && !m.Dados.Paga)
                    ? "inclui pagamento parcial lido do ERP"
                    : $"retenção de impostos: {Moeda.Compacto(a.Retencao)}"),
            new(
                "A receber (líquido)",
                Moeda.Compacto(a.Pendente),
                $"{a.Pendentes.Count(m => !m.Reajuste)} medições · {a.Pendentes.Count(m => m.Reajuste)} reajustes"),
            DoSaldo(),
        ];
    }

    public GraficoDeMedicoes Medicoes(int selecionada)
    {
        var colunas = analise.Colunas();
        var desenhadas = colunas.Select(Desenhar).ToList();
        var descricao = $"Medições e recebimento. {TituloDasMedicoes}. " + string.Join("; ", colunas.Select((c, i) =>
            $"{desenhadas[i].Rotulo} {desenhadas[i].SubRotulo}: líquido {Moeda.Compacto(c.Liquido)}, a receber {Moeda.Compacto(c.Pendente)}"));
        return new(desenhadas, descricao, selecionada);
    }

    public IReadOnlyList<ItemDeContratos> Etapas() => [.. analise.Etapas().Select(e =>
    {
        var tem = e.Medicoes.Count > 0;
        return new ItemDeContratos
        {
            Chave = e.Etapa,
            Titulo = e.Nome,
            Valor = tem ? Moeda.Compacto(e.Valor) : "—",
            NotaDoValor = tem ? $"{e.Medicoes.Count}" : string.Empty,
            Cor = tem ? CoresDeContratos.DoNivel(e.Nivel) : CoresDeContratos.AMedir,
            Detalhe = tem
                ? new(e.Nome, [.. e.Medicoes.Select(m => new LinhaDeDetalhe(
                    $"{NaObra(m)}{Rotulo(m)} · {m.Quando}", Texto.Reais(m.Pendente), CoresDeContratos.DoNivel(m.Nivel)))])
                : null,
        };
    })];

    public IReadOnlyList<ItemDeContratos> Pendencias() => [.. analise.GruposPendentes().Select(Pendencia)];

    public IReadOnlyList<ItemDeContratos> Recebimentos() => [.. analise.Recebimentos().Select((r, i) => new ItemDeContratos
    {
        Chave = "r" + i,
        Titulo = $"{TextosDeContratos.DiaEMes(r.Recebimento.Data)} · {Rotulo(r.Medicao)}"
            + (analise.TodasDeVarias ? " · " + Texto.Apelido(r.Medicao.Obra.Nome) : string.Empty),
        Subtitulo = r.Recebimento.Fonte + (r.Recebimento.Base == RecebimentoDaMedicao.BaseBruta ? " · valor da nota" : string.Empty),
        Valor = Moeda.Compacto(r.Recebimento.Valor),
    })];

    public GraficoAcumulado Acumulado(int selecionado)
    {
        var meses = analise.Acumulado();
        return new(
            [.. meses.Select(m => new PontoAcumulado(Texto.Mes(m.Mes), m.Medido, m.Recebido, m.Retencao))],
            analise.ValorDeReferencia,
            $"Avanço acumulado. {TituloDoAcumulado}.",
            selecionado);
    }

    public Detalhe Mes(MesAcumulado m)
    {
        var linhas = new List<LinhaDeDetalhe>
        {
            new("Medido acumulado", Texto.Reais(m.Medido), CoresDeContratos.Recebido),
            new("Recebido", Texto.Reais(m.Recebido), CoresDeContratos.Positivo),
            new("Retenção", Texto.Reais(m.Retencao), CoresDeContratos.SemPendencia),
            new("Falta receber", Texto.Reais(m.FaltaReceber)),
        };
        if (analise.ValorDeReferencia != 0)
        {
            linhas.Add(new("% do contrato", Texto.Porcento(m.Medido / analise.ValorDeReferencia)));
        }

        return new(Texto.Mes(m.Mes), linhas);
    }

    private static string Itens(int quantidade) => TextosDeContratos.Plural(quantidade, "item", "itens");

    // Os centros de custo, pelo ERP de origem.
    private static string Centro(CentroLigado c) => c.Origem switch
    {
        "AMBOS" => $"G90 {c.G90} Informakon {c.Informakon}",
        "NOVO" => $"Informakon {c.Informakon}",
        _ => "G90 " + SemPrefixo(c.G90),
    };

    private static string SemPrefixo(string? codigo)
    {
        var texto = codigo ?? string.Empty;
        var posicao = texto.IndexOf("AREN#", StringComparison.Ordinal);
        return posicao < 0 ? texto : texto.Remove(posicao, 5);
    }

    private IndicadorDeContratos DoContrato()
    {
        const string rotulo = "Contrato + aditivos + reajustes";
        var k = analise.Contrato;
        if (k.Concluido)
        {
            return new("Contrato", "concluído", "obra executada · só falta receber");
        }

        if (k.SemValor)
        {
            return new(rotulo, "não cadastrado", "cadastre em Lançar dados › Contratos", Tom.Alerta);
        }

        var valor = k.Dados.Valor is { } v && v != 0 ? Moeda.Compacto(v) : string.Empty;
        return new(
            analise.Parcial ? "Contrato inteiro (+ aditivos + reajustes)" : rotulo,
            Moeda.Compacto(k.Total),
            analise.Parcial
                ? $"contrato com {analise.Obras.Count} obras"
                : $"contrato {valor} + aditivos {Moeda.Compacto(k.Dados.Aditivo ?? 0)} + reaj. {Moeda.Compacto(k.Reajustes)}");
    }

    private IndicadorDeContratos DoSaldo()
    {
        const string rotulo = "Saldo a medir";
        var k = analise.Contrato;
        if (k.Concluido)
        {
            return new(rotulo, "—", "contrato concluído");
        }

        if (analise.Parcial)
        {
            return new(rotulo, "—", "o saldo é do contrato, não da obra");
        }

        if (k.SemValor)
        {
            return new(rotulo, "—", "sem valor de contrato não há saldo");
        }

        var contexto = k.Acima
            ? $"⚠ medido passa o contrato em {Moeda.Compacto(k.Medido - k.Total)}"
            : $"{(k.Total != 0 ? Texto.Porcento((k.Saldo ?? 0) / k.Total) : "—")} do contrato";
        return new(rotulo, Moeda.Compacto(k.Saldo ?? 0), contexto, k.Acima || k.ReajusteMaior ? Tom.Alerta : Tom.Normal);
    }

    private ColunaNoGrafico Desenhar(ColunaDeMedicoes c)
    {
        var segmentos = new List<Segmento>();
        var empilhado = 0m;

        // Pedaços de até um real não são desenhados, como na web.
        void Empilhar(decimal valor, string cor)
        {
            if (valor > 1)
            {
                segmentos.Add(new(valor, cor));
                empilhado += valor;
            }
        }

        Empilhar(c.Recebido, CoresDeContratos.Recebido);
        foreach (var nivel in new[] { 0, 1, 2, 3 })
        {
            Empilhar(c.PendenteDoNivel(nivel), CoresDeContratos.DoNivel(nivel));
        }

        Empilhar(c.Liquido - empilhado, CoresDeContratos.Recebido);
        var primeira = c.Itens[0];
        var porMes = analise.TodasDeVarias;
        var bm = (primeira.Reajuste ? "R" : string.Empty) + (primeira.Dados.Bm?.ToString(CultureInfo.InvariantCulture) ?? "—");
        return new(
            porMes ? Texto.Mes(c.Competencia) : bm,
            porMes ? null : Texto.Mes(c.Competencia),
            segmentos,
            c.SoReajuste,
            c.Liquido,
            c.Pendente > 1 ? Texto.Eixo(c.Pendente) : null);
    }

    private ItemDeContratos Pendencia(IReadOnlyList<MedicaoAnalisada> grupo)
    {
        var m = grupo[0];
        var onde = TextosDeContratos.Unidade(m.Dados.Unidade)
            ?? (m.Obra.Orgao == ObraDoContrato.Prefeitura && m.Dados.Protocolada ? "prefeitura" : null);
        var jaRecebido = m.Dados.RecebidoErp is { } recebido && recebido != 0 && !m.Dados.Paga
            ? $"já recebido {Moeda.Compacto(recebido)}"
            : null;
        string?[] partes = [m.Etapa, string.IsNullOrEmpty(m.Dados.Protocolo) ? null : m.Dados.Protocolo, onde, m.Quando, jaRecebido];
        return new()
        {
            Chave = "p" + m.Dados.Id,
            Titulo = (grupo.Count > 1 ? $"Reajustes · {grupo.Count} BMs" : $"{Rotulo(m)} · {Texto.Mes(m.Dados.Competencia)}")
                + (analise.TodasDeVarias ? " · " + Texto.Apelido(m.Obra.Nome) : string.Empty),
            Subtitulo = string.Join(" · ", partes.OfType<string>()),
            Valor = Moeda.Compacto(grupo.Sum(x => x.Pendente)),
            Cor = CoresDeContratos.DoNivel(m.Nivel),
        };
    }

    private string NaObra(MedicaoAnalisada m) => analise.TodasDeVarias ? Texto.Apelido(m.Obra.Nome) + " · " : string.Empty;
}
