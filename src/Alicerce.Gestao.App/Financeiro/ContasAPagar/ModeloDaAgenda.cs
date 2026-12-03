using Alicerce.Gestao.Presentation.Financeiro.ContasAPagar;

namespace Alicerce.Gestao.App.Financeiro.ContasAPagar;

/// <summary>A lista da Agenda mistura cabeçalhos de dia e títulos.</summary>
public sealed class ModeloDaAgenda : DataTemplateSelector
{
    public DataTemplate? Dia { get; set; }

    public DataTemplate? Titulo { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) =>
        (((ItemDaAgenda)item).EhDia ? Dia : Titulo)!;
}
