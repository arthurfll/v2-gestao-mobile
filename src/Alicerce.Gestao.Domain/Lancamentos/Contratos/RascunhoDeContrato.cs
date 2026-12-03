using System.Globalization;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

/// <summary>Os dados do contrato como estão digitados (frontend/src/paginas/Contratos.tsx, <c>Painel</c>).</summary>
public sealed record RascunhoDeContrato
{
    public string Num { get; init; } = string.Empty;

    public string NumeroOficial { get; init; } = string.Empty;

    public string Nome { get; init; } = string.Empty;

    public string Contratante { get; init; } = string.Empty;

    public OrgaoDaObra? Orgao { get; init; }

    public string CodigoObraSop { get; init; } = string.Empty;

    public string ValorOriginal { get; init; } = "0,00";

    public string DataAssinatura { get; init; } = string.Empty;

    public string Aliquota { get; init; } = string.Empty;

    public bool FaturaPropria { get; init; } = true;

    public string NumRobo { get; init; } = string.Empty;

    public SituacaoDoContrato Situacao { get; init; }

    public string Observacao { get; init; } = string.Empty;

    public bool PodeSalvar => !string.IsNullOrWhiteSpace(Nome);

    public static RascunhoDeContrato De(DadosDoContrato d) => new()
    {
        Num = d.Num?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        NumeroOficial = d.NumeroOficial ?? string.Empty,
        Nome = d.Nome,
        Contratante = d.Contratante ?? string.Empty,
        Orgao = d.Orgao,
        CodigoObraSop = d.CodigoObraSop ?? string.Empty,
        ValorOriginal = Formato.Numero(d.ValorOriginal),
        DataAssinatura = d.DataAssinatura is { } a ? Formato.Data(a) : string.Empty,
        Aliquota = d.AliquotaImpostos is { } i ? Formato.Numero(i) : string.Empty,
        FaturaPropria = d.FaturaPropria,
        NumRobo = d.NumRobo?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        Situacao = d.Situacao,
        Observacao = d.Observacao ?? string.Empty,
    };

    /// <summary>Devolve o corpo a enviar ou, quando algo não dá para ler, a mensagem.</summary>
    public (DadosDoContrato? Dados, string? Erro) ParaDados()
    {
        var valor = LeitorDeNumero.Ler(ValorOriginal);
        var temAliquota = !string.IsNullOrWhiteSpace(Aliquota);
        var aliquota = temAliquota ? LeitorDeNumero.Ler(Aliquota) : null;
        if (valor is null || (temAliquota && aliquota is null))
        {
            return (null, "Valor ou alíquota inválidos.");
        }

        if (!CamposDigitados.Inteiro(Num, out var num) || !CamposDigitados.Inteiro(NumRobo, out var robo))
        {
            return (null, "Nº interno e Nº no robô SOP só aceitam algarismos.");
        }

        if (!CamposDigitados.Data(DataAssinatura, out var assinatura))
        {
            return (null, "Data de assinatura inválida: use dd/mm/aaaa.");
        }

        return (new(
            num, NumeroOficial.Trim() is { Length: > 0 } oficial ? oficial : null, Nome, OuNulo(Contratante), Orgao,
            OuNulo(CodigoObraSop), valor.Value, assinatura, aliquota, FaturaPropria, robo, Situacao, OuNulo(Observacao)), null);
    }

    private static string? OuNulo(string texto) => texto.Length == 0 ? null : texto;
}
