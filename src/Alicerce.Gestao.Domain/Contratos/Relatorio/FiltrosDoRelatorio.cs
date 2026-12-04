using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.Relatorio;

/// <summary>
/// Os oito filtros do relatório (frontend/src/paginas/relatorio-medicoes/filtros.ts). Nulo é "todos".
/// A competência é o primeiro dia do mês. A parte de ler e escrever a URL da web não existe no app.
/// </summary>
public sealed record FiltrosDoRelatorio(
    int? Contrato = null,
    int? Obra = null,
    DateOnly? De = null,
    DateOnly? Ate = null,
    TipoDeMedicao? Tipo = null,
    EtapaDoRelatorio? Etapa = null,
    CondicaoDoRelatorio? Condicao = null,
    IndicadorDoRelatorio? Indicador = null)
{
    public const string AvisoDeIntervalo =
        "Competência inicial posterior à final; os filtros aplicados foram restaurados.";

    public static FiltrosDoRelatorio Padrao { get; } = new();

    /// <summary>Liga, desliga ou troca o indicador, preservando os outros sete (<c>alternarKpi</c>).</summary>
    public FiltrosDoRelatorio Alternar(IndicadorDoRelatorio indicador) =>
        this with { Indicador = Indicador == indicador ? null : indicador };

    /// <summary>
    /// Aplica o rascunho do formulário. Período invertido recusa a submissão inteira; obra de outro contrato
    /// sai; o indicador ativo nunca é perdido pelo formulário (<c>aplicarFormulario</c> e <c>validar</c>).
    /// </summary>
    public (FiltrosDoRelatorio Filtros, string? Aviso) Aplicar(FiltrosDoRelatorio rascunho, OpcoesDoRelatorio opcoes)
    {
        if (rascunho.De > rascunho.Ate)
        {
            return (this, AvisoDeIntervalo);
        }

        var novos = rascunho with { Indicador = Indicador };
        var deOutroContrato = novos is { Contrato: { } contrato, Obra: { } obra }
            && !opcoes.Obras.Any(o => o.Id == obra && o.Contrato == contrato);
        return (deOutroContrato ? novos with { Obra = null } : novos, null);
    }
}
