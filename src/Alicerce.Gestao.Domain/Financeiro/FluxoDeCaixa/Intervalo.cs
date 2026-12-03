namespace Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

public sealed record Intervalo(DateOnly De, DateOnly Ate, string Rotulo)
{
    public bool Contem(DateOnly data) => data >= De && data <= Ate;
}
