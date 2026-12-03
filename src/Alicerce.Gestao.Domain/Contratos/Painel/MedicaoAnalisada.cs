namespace Alicerce.Gestao.Domain.Contratos.Painel;

/// <summary>Uma medição com o que o modelo das telas de contratos deriva dela.</summary>
/// <param name="Nivel">0 sem pendência no órgão; 1 até 30 dias; 2 de 31 a 60; 3 mais de 60.</param>
public sealed record MedicaoAnalisada(
    MedicaoLancada Dados,
    ObraDoContrato Obra,
    decimal Liquido,
    decimal Recebido,
    decimal Pendente,
    bool NoOrgao,
    int Dias,
    int Nivel,
    string Etapa,
    IReadOnlyList<RecebimentoDaMedicao> Recebimentos,
    string Quando)
{
    public bool Reajuste => Dados.Tipo == TipoDeMedicao.Reajuste;
}
