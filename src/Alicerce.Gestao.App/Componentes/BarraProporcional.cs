using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.App.Componentes;

/// <summary>Uma barra horizontal dividida em partes proporcionais. Só desenha.</summary>
public sealed class BarraProporcional : GraphicsView, IDrawable
{
    public static readonly BindableProperty PartesProperty = BindableProperty.Create(
        nameof(Partes), typeof(IReadOnlyList<Segmento>), typeof(BarraProporcional),
        propertyChanged: (alvo, _, _) => ((BarraProporcional)alvo).Invalidate());

    public BarraProporcional()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        InputTransparent = true;
    }

    public IReadOnlyList<Segmento>? Partes
    {
        get => (IReadOnlyList<Segmento>?)GetValue(PartesProperty);
        set => SetValue(PartesProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var partes = Partes?.Where(p => p.Valor > 0).ToList();
        if (partes is not { Count: > 0 })
        {
            return;
        }

        var total = partes.Sum(p => p.Valor);
        var x = 0f;
        foreach (var parte in partes)
        {
            var largura = dirtyRect.Width * (float)(parte.Valor / total);
            var area = new RectF(x, 0, Math.Max(0, largura - 2), dirtyRect.Height);
            if (parte.Hachurado)
            {
                Hachura.Preencher(canvas, area);
            }
            else
            {
                canvas.FillColor = Tokens.Cor(parte.Cor);
                canvas.FillRectangle(area);
            }

            x += largura;
        }
    }
}
