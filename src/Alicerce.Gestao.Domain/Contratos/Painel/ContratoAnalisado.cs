namespace Alicerce.Gestao.Domain.Contratos.Painel;

/// <param name="Total">Contrato + aditivos + reajustes; zero quando não há valor cadastrado ou o contrato não está ativo.</param>
/// <param name="Saldo">Saldo a medir; nulo quando não faz sentido (sem valor ou finalizado).</param>
public sealed record ContratoAnalisado(
    ContratoCadastrado Dados,
    IReadOnlyList<MedicaoAnalisada> Medicoes,
    decimal Medido,
    decimal Reajustes,
    decimal Total,
    decimal Recebido,
    decimal AReceber,
    decimal Retencao,
    decimal? Saldo,
    bool SemValor,
    bool Acima,
    bool ReajusteMaior,
    bool AIniciar,
    bool Concluido,
    string? Alerta,
    IReadOnlyList<string> Cidades)
{
    public int Id => Dados.Id;

    public string Nome => Dados.Nome;
}
