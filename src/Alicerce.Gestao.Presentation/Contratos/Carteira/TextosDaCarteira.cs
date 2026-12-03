using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Carteira;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;
using Alicerce.Gestao.Presentation.Contratos.Painel;

namespace Alicerce.Gestao.Presentation.Contratos.Carteira;

/// <summary>Os textos de <c>montarCarteira</c> (frontend/src/paginas/contratos/carteira.ts).</summary>
public sealed class TextosDaCarteira(AnaliseDaCarteira analise)
{
    private const string RotuloDeAbrir = "Abrir obra";

    public string Manchete
    {
        get
        {
            var semProtocolo = analise.SemProtocolo.Sum(m => m.Pendente);
            var aReceber = analise.AReceber;
            var parte = aReceber != 0 ? Texto.Porcento(semProtocolo / aReceber) : "0%";
            var texto = $"{Moeda.Compacto(semProtocolo, 1)} medidos ainda sem protocolo ({parte} do a receber)";
            return analise.ComAlerta == 0
                ? texto
                : texto + $" · ⚠ {TextosDeContratos.Plural(analise.ComAlerta, "contrato", "contratos")} com cadastro a corrigir";
        }
    }

    public string TituloDoMapa =>
        $"{analise.MunicipiosComObra().Count} municípios · {analise.Visiveis.Count(k => k.Cidades.Count > 0)} contratos";

    public string TituloDaCarteira => $"{analise.Ordenados.Count} contratos" + (analise.MaiorSaldo is { } maior
        ? $" · maior saldo a medir: {Texto.Apelido(maior.Nome)} ({Moeda.Compacto(maior.Saldo!.Value, 1)})"
        : string.Empty);

    public string ValorDosConcluidos => TextosDeContratos.SemSimbolo(analise.ConcluidosNaLista.Sum(k => k.AReceber));

    public string TituloDosReajustes
    {
        get
        {
            var grupos = analise.Reajustes();
            return grupos.Count == 0
                ? "Nenhum reajuste pendente"
                : $"Reajustes pendentes: {Moeda.Compacto(grupos.Sum(g => g.Pendente), 1)} em {grupos.Count} processos";
        }
    }

    public string TituloDasProtocoladas
    {
        get
        {
            var protocoladas = analise.Protocoladas();
            var paradas = protocoladas.Where(m => m.Nivel == 3).ToList();
            return $"{Moeda.Compacto(protocoladas.Sum(m => m.Pendente), 1)} protocolados"
                + (paradas.Count == 0 ? string.Empty : $" · {Moeda.Compacto(paradas.Sum(m => m.Pendente), 1)} parados há +60 dias");
        }
    }

    public IReadOnlyList<IndicadorDeContratos> Indicadores()
    {
        var a = analise;
        var total = a.Total;
        var semValor = a.SemValor;
        var recebido = a.Recebido;
        var aReceberDosVisiveis = a.AReceberDosVisiveis;
        var retencao = a.Retencao;
        var medido = a.Medido;

        var contextoDoMedido = $"{(total != 0 ? Texto.Porcento(a.MedidoComValor / total) : "—")} do valor dos contratos"
            + (semValor.Count == 0 ? string.Empty : $" · + {Moeda.Compacto(semValor.Sum(k => k.Medido), 1)} sem valor de contrato");
        var composicao = new Detalhe(
            "Medido = recebido + a receber + retenção",
            [
                new("Recebido", Texto.Reais(recebido), CoresDeContratos.Recebido),
                new("A receber", Texto.Reais(aReceberDosVisiveis), CoresDeContratos.AReceber),
                new("Retenção", Texto.Reais(retencao), CoresDeContratos.SemPendencia),
                new("Diferença (arredondamentos/ERP)", Texto.Reais(medido - recebido - aReceberDosVisiveis - retencao)),
            ],
            "Retenção: ISS, INSS e IR retidos pelo órgão — não entram no caixa.");

        var faixas = new (string Nome, string Cor, List<MedicaoAnalisada> Medicoes)[]
        {
            ("sem prot.", CoresDeContratos.SemPendencia, [.. a.SemProtocolo]),
            ("órgão", CoresDeContratos.NoOrgao, [.. a.Pendentes.Where(m => !m.Reajuste && m.NoOrgao)]),
            ("reaj.", CoresDeContratos.AReceber, [.. a.Pendentes.Where(m => m.Reajuste)]),
        };
        var legendas = faixas
            .Select(f => new Legenda($"{TextosDeContratos.SemSimbolo(f.Medicoes.Sum(m => m.Pendente), 1)} {f.Nome}", f.Cor))
            .ToList();
        var maiores = new List<LinhaDeDetalhe>();
        foreach (var (nome, cor, medicoes) in faixas.Where(f => f.Medicoes.Sum(m => m.Pendente) > 0))
        {
            maiores.Add(new(nome, Texto.Reais(medicoes.Sum(m => m.Pendente)), cor));
            maiores.AddRange(medicoes.OrderByDescending(m => m.Pendente).Take(8)
                .Select(m => new LinhaDeDetalhe(Rotulo(m), Texto.Reais(m.Pendente))));
        }

        var iniciar = a.ComValor.Where(k => k.AIniciar).ToList();
        var contextoDoSaldo = $"{(total != 0 ? Texto.Porcento(a.Saldo / total) : "—")} do valor"
            + (iniciar.Count == 0
                ? string.Empty
                : $" · {Moeda.Compacto(iniciar.Sum(k => k.Saldo ?? 0), 1)} de {iniciar.Count} a iniciar");

        return
        [
            new("Contratos + aditivos + reajustes", Moeda.Compacto(total),
                $"{a.ComValor.Count} contratos com valor" + (semValor.Count == 0 ? string.Empty : $" · {semValor.Count} sem valor")),
            new("Medido (bruto)", Moeda.Compacto(medido), contextoDoMedido, detalhe: composicao, barra:
            [
                new(recebido, CoresDeContratos.Recebido), new(aReceberDosVisiveis, CoresDeContratos.AReceber),
                new(retencao, CoresDeContratos.SemPendencia),
            ]),
            new("Recebido (líquido)", Moeda.Compacto(recebido), "notas pagas + recebido no ERP"),
            new(
                a.Concluidos.Count > 0 ? $"A receber · inclui {a.Concluidos.Count} concluídos" : "A receber (líquido)",
                Moeda.Compacto(a.AReceber),
                string.Join(" · ", legendas.Select(l => l.Rotulo)),
                detalhe: maiores.Count == 0 ? null : new("A receber, por onde está", maiores, "Até 8 maiores de cada grupo."),
                barra: [.. faixas.Select(f => new Segmento(f.Medicoes.Sum(m => m.Pendente), f.Cor))],
                legendas: legendas),
            new("Saldo a medir", Moeda.Compacto(a.Saldo), contextoDoSaldo),
        ];
    }

    public ItemDeContratos Contrato(ContratoAnalisado k, Func<int, ICommand?> abrir)
    {
        var referencia = Math.Max(k.Total, k.Medido) is var maior && maior != 0 ? maior : 1;
        var resto = Math.Max(0, k.Medido - k.Recebido - k.AReceber - k.Retencao);
        var pendentes = k.Medicoes.Where(m => m.Pendente > 0).ToList();
        var semProtocolo = pendentes.Count(m => !m.Reajuste && !m.NoOrgao);
        var noOrgao = pendentes.Count(m => !m.Reajuste && m.NoOrgao);
        var reajustes = pendentes.Count(m => m.Reajuste);
        var etiquetas = new List<Etiqueta>();
        if (k.AIniciar)
        {
            etiquetas.Add(new("a iniciar"));
        }

        if (semProtocolo > 0)
        {
            etiquetas.Add(new($"{semProtocolo} sem prot."));
        }

        if (noOrgao > 0)
        {
            etiquetas.Add(new($"{noOrgao} no órgão", CoresDeContratos.EtiquetaAzul, CoresDeContratos.Recebido));
        }

        if (reajustes > 0)
        {
            etiquetas.Add(new($"{reajustes} reaj.", CoresDeContratos.EtiquetaAmbar, CoresDeContratos.TextoAmbar));
        }

        var linhas = new List<LinhaDeDetalhe>
        {
            new("Contrato", k.Dados.Valor is { } v && v != 0 ? Texto.Reais(v) : "não cadastrado"),
            new("Aditivos", Texto.Reais(k.Dados.Aditivo ?? 0)),
            new("Reajustes", Texto.Reais(k.Reajustes)),
            new("Medido (bruto)", Texto.Reais(k.Medido)),
            new("Recebido", Texto.Reais(k.Recebido), CoresDeContratos.Recebido),
            new("A receber", Texto.Reais(k.AReceber), CoresDeContratos.AReceber),
            new("Retenção", Texto.Reais(k.Retencao), CoresDeContratos.SemPendencia),
            new("Saldo a medir", k.Saldo is { } s ? Texto.Reais(s) : "—"),
        };
        var abrirObra = abrir(k.Id);
        return new ItemDeContratos
        {
            Chave = "k" + k.Id,
            Titulo = (k.Alerta is null ? string.Empty : "⚠ ") + Texto.Apelido(k.Nome),
            Subtitulo = k.Alerta ?? Municipios(k),
            Complemento = Medido(k),
            Valor = k.AReceber != 0 ? TextosDeContratos.SemSimbolo(k.AReceber) : "—",
            NotaDoValor = "a medir " + (k.Saldo is not { } saldo ? "—" : saldo != 0 ? TextosDeContratos.SemSimbolo(saldo) : "0"),
            Alerta = k.Alerta is not null,
            // A barra inteira é contrato + aditivos + reajustes, na escala do maior da lista.
            Barra =
            [
                new(k.Recebido, CoresDeContratos.Recebido), new(k.AReceber, CoresDeContratos.AReceber),
                new(k.Retencao + resto, CoresDeContratos.SemPendencia),
                new(Math.Max(0, referencia - k.Recebido - k.AReceber - k.Retencao - resto), CoresDeContratos.AMedir),
                new(Math.Max(0, analise.Escala - referencia), string.Empty),
            ],
            Etiquetas = etiquetas,
            Detalhe = new(k.Nome, linhas, k.Alerta is null ? null : "⚠ " + k.Alerta),
            RotuloDaAcao = RotuloDeAbrir,
            Acao = abrirObra,
        };
    }

    public ItemDeContratos Concluido(ContratoAnalisado k, Func<int, ICommand?> abrir)
    {
        var pendentes = k.Medicoes.Where(m => m.Pendente > 0).ToList();
        var reajustes = pendentes.Count(m => m.Reajuste);
        var medicoes = pendentes.Count - reajustes;
        var etiquetas = new List<Etiqueta>();
        if (medicoes > 0)
        {
            etiquetas.Add(new($"{medicoes} med."));
        }

        if (reajustes > 0)
        {
            etiquetas.Add(new($"{reajustes} reaj.", CoresDeContratos.EtiquetaAmbar, CoresDeContratos.TextoAmbar));
        }

        return new ItemDeContratos
        {
            Chave = "c" + k.Id,
            Titulo = Texto.Apelido(k.Nome),
            Subtitulo = "obra executada · pendência financeira",
            Valor = TextosDeContratos.SemSimbolo(k.AReceber),
            Etiquetas = etiquetas,
            Detalhe = new(k.Nome + " · concluído", [.. pendentes.Select(m => new LinhaDeDetalhe(
                $"{(m.Reajuste ? "Reajuste " : string.Empty)}{TextosDeContratos.Bm(m.Dados.Bm)} · {m.Quando}",
                Texto.Reais(m.Pendente), CoresDeContratos.DoNivel(m.Nivel)))]),
            RotuloDaAcao = RotuloDeAbrir,
            Acao = abrir(k.Id),
        };
    }

    public ItemDeContratos Reajuste(GrupoDeReajuste grupo, Func<int, ICommand?> abrir)
    {
        var m = grupo.Medicoes[0];
        var protocolo = string.IsNullOrEmpty(m.Dados.Protocolo) ? null : m.Dados.Protocolo;
        var situacao = string.IsNullOrEmpty(m.Dados.Situacao) ? null : m.Dados.Situacao;
        var linhas = new List<LinhaDeDetalhe> { new("Processo", protocolo ?? "sem protocolo") };
        if (situacao is not null)
        {
            linhas.Add(new("Situação", situacao));
        }

        linhas.AddRange(grupo.Medicoes.Select(x => new LinhaDeDetalhe(
            $"{TextosDeContratos.Bm(x.Dados.Bm)} · {Texto.Mes(x.Dados.Competencia)}", Texto.Reais(x.Pendente))));
        var onde = TextosDeContratos.Unidade(m.Dados.Unidade) ?? situacao ?? (protocolo is null ? "sem protocolo" : "protocolado");
        return new ItemDeContratos
        {
            Chave = "r" + grupo.Chave,
            Titulo = (grupo.ReajusteMaiorQueOContrato ? "⚠ " : string.Empty) + Texto.Apelido(m.Obra.Nome)
                + (grupo.Medicoes.Count > 1 ? $" · {grupo.Medicoes.Count} BMs" : string.Empty),
            Subtitulo = grupo.ReajusteMaiorQueOContrato
                ? "reajuste maior que o contrato — conferir"
                : protocolo ?? $"sem protocolo · {Texto.Mes(m.Dados.Competencia)}",
            Complemento = $"{onde} · {m.Quando}",
            Valor = TextosDeContratos.SemSimbolo(grupo.Pendente),
            Alerta = grupo.ReajusteMaiorQueOContrato,
            Cor = CoresDeContratos.DoNivel(m.Nivel),
            Detalhe = new($"{m.Obra.Nome} · reajuste", linhas),
            RotuloDaAcao = RotuloDeAbrir,
            Acao = abrir(m.Obra.Contrato),
        };
    }

    public IReadOnlyList<ItemDeContratos> PorUnidade()
    {
        var grupos = analise.PorUnidade();
        var maior = grupos.Select(g => g.Pendente).Append(1).Max();
        return [.. grupos.Select(g => new ItemDeContratos
        {
            Chave = "u" + g.Unidade,
            Titulo = g.Unidade,
            Subtitulo = TextosDeContratos.Plural(g.Medicoes.Count, "medição", "medições"),
            Valor = TextosDeContratos.SemSimbolo(g.Pendente),
            Barra =
            [
                .. new[] { 1, 2, 3 }.Select(n => new Segmento(g.DoNivel(n), CoresDeContratos.DoNivel(n))),
                new(Math.Max(0, maior - g.Pendente), string.Empty),
            ],
            Detalhe = new(g.Unidade, [.. g.Medicoes.OrderByDescending(m => m.Pendente).Select(m => new LinhaDeDetalhe(
                $"{Texto.Apelido(m.Obra.Nome)} · {TextosDeContratos.Bm(m.Dados.Bm)} · {m.Quando}", Texto.Reais(m.Pendente),
                CoresDeContratos.DoNivel(m.Nivel)))]),
        })];
    }

    public Detalhe DoMapa(ContratoNoMapa ponto)
    {
        var k = ponto.Contrato;
        return new(
            k.Nome,
            [
                new("Saldo a medir", k.Saldo is { } s ? Texto.Reais(s) : "—"),
                new("A receber", Texto.Reais(k.AReceber)),
                new("Municípios", $"{k.Cidades.Count}"),
            ],
            k.Alerta is null ? null : "⚠ " + k.Alerta);
    }

    public static string Municipios(ContratoAnalisado k) =>
        string.Join(", ", k.Cidades.Take(3)) + (k.Cidades.Count > 3 ? $" +{k.Cidades.Count - 3}" : string.Empty);

    // Na web é a coluna "medido": em branco no contrato a iniciar.
    private static string Medido(ContratoAnalisado k) =>
        k.SemValor || k.Total == 0 ? "medido —" : k.AIniciar ? string.Empty : $"medido {Texto.Porcento(k.Medido / k.Total)}";

    private static string Rotulo(MedicaoAnalisada m) =>
        $"{Texto.Apelido(m.Obra.Nome)} · {(m.Reajuste ? "reaj. " : string.Empty)}{TextosDeContratos.Bm(m.Dados.Bm)}";
}
