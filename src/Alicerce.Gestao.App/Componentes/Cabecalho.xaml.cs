namespace Alicerce.Gestao.App.Componentes;

public partial class Cabecalho : ContentView
{
    public static readonly BindableProperty TituloProperty =
        BindableProperty.Create(nameof(Titulo), typeof(string), typeof(Cabecalho), string.Empty);

    public Cabecalho()
    {
        InitializeComponent();
    }

    public string Titulo
    {
        get => (string)GetValue(TituloProperty);
        set => SetValue(TituloProperty, value);
    }
}
