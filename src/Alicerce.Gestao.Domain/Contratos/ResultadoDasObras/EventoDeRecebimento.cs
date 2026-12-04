namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Evento de recebimento ligado a uma medição (app.RecebimentoVinculo), como o servidor o classificou.</summary>
public sealed record EventoDeRecebimento(int Sk, DateOnly Mes, string? Tipo, string? Regra, bool Bloqueado);
