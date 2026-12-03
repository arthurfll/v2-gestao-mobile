using Alicerce.Gestao.Presentation.Inicio;

namespace Alicerce.Gestao.App.Componentes;

/// <summary>Barras do resultado de caixa por mês (PrevCaixa, frontend/src/paginas/Inicio.tsx). Só desenha.</summary>
public sealed class GraficoDeCaixa : GraphicsView, IDrawable
{
    public static readonly BindableProperty MesesProperty = BindableProperty.Create(
        nameof(Meses), typeof(IReadOnlyList<BarraDoMes>), typeof(GraficoDeCaixa),
        propertyChanged: (alvo, _, _) => ((GraficoDeCaixa)alvo).Invalidate());

    private static readonly Color Positivo = Color.FromArgb("#3FCF8E");
    private static readonly Color Negativo = Color.FromArgb("#FF7A6E");
    private static readonly Color Eixo = Colors.White.WithAlpha(0.3f);
    private static readonly Color Rotulo = Colors.White.WithAlpha(0.7f);

    public GraficoDeCaixa()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
    }

    public IReadOnlyList<BarraDoMes>? Meses
    {
        get => (IReadOnlyList<BarraDoMes>?)GetValue(MesesProperty);
        set => SetValue(MesesProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Meses is not { Count: > 0 } meses)
        {
            return;
        }

        const float topo = 4, base_ = 18;
        var valores = meses.Select(m => (float)m.Liquido).ToArray();
        var maximo = Math.Max(valores.Max(), 0);
        var minimo = Math.Min(valores.Min(), 0);
        var amplitude = maximo - minimo == 0 ? 1 : maximo - minimo;
        var escala = (dirtyRect.Height - topo - base_) / amplitude;
        var zero = topo + (maximo * escala);
        var passo = dirtyRect.Width / meses.Count;
        var largura = Math.Min(26, passo * 0.5f);

        canvas.StrokeColor = Eixo;
        canvas.StrokeSize = 1;
        canvas.DrawLine(0, zero, dirtyRect.Width, zero);

        for (var i = 0; i < meses.Count; i++)
        {
            var valor = valores[i];
            var altura = Math.Max(1.5f, Math.Abs(valor) * escala);
            var centro = (passo * i) + (passo / 2);
            canvas.FillColor = (valor >= 0 ? Positivo : Negativo).WithAlpha(meses[i].Parcial ? 0.45f : 0.9f);
            canvas.FillRoundedRectangle(centro - (largura / 2), valor >= 0 ? zero - altura : zero, largura, altura, 3);

            canvas.FontColor = Rotulo;
            canvas.FontSize = 10;
            canvas.DrawString(
                meses[i].Rotulo, centro - (passo / 2), dirtyRect.Height - 14, passo, 14,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }
}
