using System.Windows.Input;
using Alicerce.Gestao.App.Componentes;
using Alicerce.Gestao.Domain.Contratos.Carteira;
using Alicerce.Gestao.Presentation.Contratos.Carteira;

namespace Alicerce.Gestao.App.Contratos;

/// <summary>
/// O mapa do Ceará com uma bolha por contrato. Tocar em uma bolha, ou perto dela, a escolhe. Só ajusta ao
/// tamanho e desenha: a projeção vem pronta do Domain.
/// </summary>
public sealed class MapaDoCeara : GraphicsView, IDrawable
{
    // Folga de toque em volta da bolha: as menores ficam bem abaixo do alvo mínimo.
    private const float AlcanceDoToque = 24;

    public static readonly BindableProperty DesenhoProperty = BindableProperty.Create(
        nameof(Desenho), typeof(DesenhoDoMapa), typeof(MapaDoCeara),
        propertyChanged: (alvo, _, _) => ((MapaDoCeara)alvo).Atualizar());

    public static readonly BindableProperty SelecionarProperty = BindableProperty.Create(
        nameof(Selecionar), typeof(ICommand), typeof(MapaDoCeara));

    private PointF? _inicio;

    public MapaDoCeara()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        StartInteraction += (_, e) => _inicio = e.Touches.Length > 0 ? e.Touches[0] : null;
        EndInteraction += AoSoltar;
    }

    public DesenhoDoMapa? Desenho
    {
        get => (DesenhoDoMapa?)GetValue(DesenhoProperty);
        set => SetValue(DesenhoProperty, value);
    }

    public ICommand? Selecionar
    {
        get => (ICommand?)GetValue(SelecionarProperty);
        set => SetValue(SelecionarProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Desenho is not { Mapa.Municipios.Count: > 0 } desenho)
        {
            return;
        }

        var ajustar = Ajuste(desenho.Mapa, dirtyRect.Width, dirtyRect.Height);
        canvas.StrokeColor = Tokens.Cor("Card");
        canvas.StrokeSize = 0.5f;
        foreach (var municipio in desenho.Mapa.Municipios)
        {
            var caminho = new PathF();
            foreach (var anel in municipio.Aneis.Where(a => a.Count > 0))
            {
                caminho.MoveTo(ajustar(anel[0]));
                for (var i = 1; i < anel.Count; i++)
                {
                    caminho.LineTo(ajustar(anel[i]));
                }

                caminho.Close();
            }

            canvas.FillColor = Tokens.Cor(
                desenho.Selecionados.Contains(municipio.Chave) ? "ContratoAzulClaro"
                : desenho.ComObra.Contains(municipio.Chave) ? "MapaComObra"
                : "MapaMunicipio");
            canvas.FillPath(caminho);
            canvas.DrawPath(caminho);
        }

        foreach (var bolha in desenho.Bolhas)
        {
            var centro = ajustar(bolha.Centro);
            canvas.FillColor = Tokens.Cor(bolha.Cor).WithAlpha(0.85f);
            canvas.FillCircle(centro, (float)bolha.Raio);
            canvas.StrokeColor = Tokens.Cor(bolha.Selecionada ? "Ink" : "Card");
            canvas.StrokeSize = bolha.Selecionada ? 2 : 1.2f;
            canvas.DrawCircle(centro, (float)bolha.Raio);
        }
    }

    private static Func<Coordenada, PointF> Ajuste(MapaProjetado mapa, float largura, float altura)
    {
        var escala = Math.Min(largura / mapa.Largura, altura / mapa.Altura) * 0.97;
        var x0 = (largura - (mapa.Largura * escala)) / 2;
        var y0 = (altura - (mapa.Altura * escala)) / 2;
        return p => new((float)((p.X * escala) + x0), (float)((p.Y * escala) + y0));
    }

    private void Atualizar()
    {
        SemanticProperties.SetDescription(this, Desenho?.Descricao);
        Invalidate();
    }

    private void AoSoltar(object? origem, TouchEventArgs e)
    {
        // Um arrasto é rolagem da tela, não escolha.
        if (Desenho is not { Bolhas.Count: > 0 } desenho || e.Touches.Length == 0 || _inicio is not { } inicio
            || inicio.Distance(e.Touches[0]) > 10)
        {
            return;
        }

        var toque = e.Touches[0];
        var ajustar = Ajuste(desenho.Mapa, (float)Width, (float)Height);
        var perto = desenho.Bolhas
            .Select(b => (Bolha: b, Folga: ajustar(b.Centro).Distance(toque) - (float)b.Raio))
            .Where(p => p.Folga <= AlcanceDoToque)
            .OrderBy(p => p.Folga)
            .FirstOrDefault();
        if (perto.Bolha is { } bolha && Selecionar?.CanExecute(bolha.Contrato) == true)
        {
            Selecionar.Execute(bolha.Contrato);
        }
    }
}
