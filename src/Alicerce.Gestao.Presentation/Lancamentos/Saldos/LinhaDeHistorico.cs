using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

public sealed record LinhaDeHistorico(string Quando, string Texto)
{
    public static LinhaDeHistorico De(EventoDeSaldo e)
    {
        var conta = e.Conta is null ? string.Empty : $" · {e.Conta}";
        var valores = (e.Antes, e.Depois) switch
        {
            ({ } a, { } d) => $": {Formato.Reais(a)} → {Formato.Reais(d)}",
            ({ } a, null) => $": {Formato.Reais(a)} (removido)",
            (null, { } d) => $": {Formato.Reais(d)}",
            _ => string.Empty,
        };
        return new(Formato.DataHora(e.Quando), $"{e.Usuario} · dia {Formato.Data(e.Data)}{conta} · {e.Campo}{valores}");
    }
}
