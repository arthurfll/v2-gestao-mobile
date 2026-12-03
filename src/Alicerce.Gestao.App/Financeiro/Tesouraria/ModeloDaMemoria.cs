using Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

namespace Alicerce.Gestao.App.Financeiro.Tesouraria;

/// <summary>Escolhe o desenho de cada posição da memória de cálculo.</summary>
public sealed class ModeloDaMemoria : DataTemplateSelector
{
    public DataTemplate Titulo { get; set; } = new();

    public DataTemplate Conta { get; set; } = new();

    public DataTemplate Nota { get; set; } = new();

    public DataTemplate Registro { get; set; } = new();

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) => item switch
    {
        TituloNaMemoria => Titulo,
        ContaNaMemoria => Conta,
        NotaNaMemoria => Nota,
        _ => Registro,
    };
}
