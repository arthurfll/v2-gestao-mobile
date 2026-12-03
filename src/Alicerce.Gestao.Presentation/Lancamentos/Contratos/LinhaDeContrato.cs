using System.Globalization;
using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

public sealed class LinhaDeContrato(ResumoDeContrato k, ICommand abrir)
{
    public ICommand Abrir => abrir;

    public string Nome => k.Nome;

    public string? Contratante => k.Contratante;

    public bool TemContratante => !string.IsNullOrEmpty(k.Contratante);

    public string Numeros => $"Nº interno {k.Num?.ToString(CultureInfo.InvariantCulture) ?? "—"} · Nº oficial {k.NumeroOficial ?? "—"}";

    public string Cidades => k.CidadesResumidas;

    public string ValorOriginal => Formato.Reais(k.ValorOriginal);

    public string Aditivos => k.Aditivos != 0 ? Formato.Reais(k.Aditivos) : "—";

    public string ValorAtualizado => Formato.Reais(k.ValorAtualizado);

    public string Centros => k.CentrosResumidos ?? string.Empty;

    public bool TemVinculo => k.CentrosResumidos is not null;

    public bool SemVinculo => !TemVinculo;

    public string Situacao => TextosDeContrato.Situacao(k.Situacao);

    public bool Ativa => k.Situacao == SituacaoDoContrato.Ativa;

    public bool Suspensa => k.Situacao == SituacaoDoContrato.Suspensa;

    public string Descricao => $"{Nome}, {Situacao}, valor atualizado {ValorAtualizado}{(SemVinculo ? ", sem vínculo com o ERP" : string.Empty)}";
}
