namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Comparação dos eventos com o caixa do mês; bloqueada deixa o percentual "a conferir".</summary>
public sealed record ConciliacaoDoCentro(int Sk, DateOnly Mes, bool Bloqueada, IReadOnlyList<string> Motivos);
