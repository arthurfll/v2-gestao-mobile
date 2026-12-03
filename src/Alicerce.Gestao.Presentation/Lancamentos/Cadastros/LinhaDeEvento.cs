using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Presentation.Lancamentos.Cadastros;

public sealed record LinhaDeEvento(string Quando, string Usuario, string Texto)
{
    public static IReadOnlyList<LinhaDeEvento> De(IEnumerable<EventoDoHistorico> eventos) =>
        [.. eventos.Select(e => new LinhaDeEvento(Formato.DataHora(e.Quando), e.Usuario, e.Texto))];
}
