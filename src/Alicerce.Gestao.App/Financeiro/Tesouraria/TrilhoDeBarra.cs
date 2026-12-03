using Alicerce.Gestao.App.Componentes;
using Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

namespace Alicerce.Gestao.App.Financeiro.Tesouraria;

/// <summary>Um trecho pintado de um trilho: bancos, cascata, meses e destinos. Só desenha.</summary>
public sealed class TrilhoDeBarra : GraphicsView, IDrawable
{
    public static readonly BindableProperty IntervaloProperty = BindableProperty.Create(
        nameof(Intervalo), typeof(IntervaloDeBarra), typeof(TrilhoDeBarra),
        propertyChanged: (alvo, _, _) => ((TrilhoDeBarra)alvo).Invalidate());

    public TrilhoDeBarra()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        InputTransparent = true;
        HeightRequest = 10;
    }

    public IntervaloDeBarra? Intervalo
    {
        get => (IntervaloDeBarra?)GetValue(IntervaloProperty);
        set => SetValue(IntervaloProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Intervalo is not { } trecho)
        {
            return;
        }

        const float altura = 8;
        var topo = (dirtyRect.Height - altura) / 2;
        canvas.FillColor = Tokens.Cor("TesTrilho");
        canvas.FillRoundedRectangle(0, topo, dirtyRect.Width, altura, 3);

        var inicio = dirtyRect.Width * (float)Math.Clamp(trecho.Inicio, 0, 1);
        var largura = Math.Max(2, (dirtyRect.Width * (float)Math.Clamp(trecho.Fim, 0, 1)) - inicio);
        var cor = Tokens.Cor(trecho.Cor);
        if (trecho.Tracejado)
        {
            // Estimativa: contorno tracejado, como na cascata da web.
            canvas.FillColor = cor.WithAlpha(0.2f);
            canvas.FillRectangle(inicio, topo, largura, altura);
            canvas.StrokeColor = cor;
            canvas.StrokeSize = 1.2f;
            canvas.StrokeDashPattern = [3, 2];
            canvas.DrawRectangle(inicio, topo, largura, altura);
            canvas.StrokeDashPattern = null;
        }
        else
        {
            canvas.FillColor = trecho.Esmaecido ? cor.WithAlpha(0.45f) : cor;
            canvas.FillRoundedRectangle(inicio, topo, largura, altura, 2);
        }

        if (trecho.Marca is { } marca)
        {
            var x = dirtyRect.Width * (float)Math.Clamp(marca, 0, 1);
            canvas.StrokeColor = Tokens.Cor("Ink");
            canvas.StrokeSize = 1;
            canvas.DrawLine(x, 0, x, dirtyRect.Height);
        }
    }
}
