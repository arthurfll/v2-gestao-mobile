using System.Globalization;
using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

/// <param name="Remover">Nulo para quem não é o Super Admin.</param>
public sealed record LinhaDeAditivo(Aditivo Aditivo, ICommand? Remover)
{
    public string Identificacao => $"Nº {Aditivo.Numero?.ToString(CultureInfo.InvariantCulture) ?? "—"} · "
        + (Aditivo.Data is { } d ? Formato.Data(d) : "sem data");

    public string Valor => Formato.Reais(Aditivo.Valor);

    public bool Negativo => Aditivo.Valor < 0;

    public string Descricao => Aditivo.Descricao ?? string.Empty;

    public bool PodeRemover => Remover is not null;
}
