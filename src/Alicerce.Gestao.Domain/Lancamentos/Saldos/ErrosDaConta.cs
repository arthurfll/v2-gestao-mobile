namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

public sealed record ErrosDaConta(IReadOnlySet<CampoDeSaldo> Campos, IReadOnlyList<string> Mensagens);
