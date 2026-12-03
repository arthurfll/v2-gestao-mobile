namespace Alicerce.Gestao.App.Componentes;

/// <summary>Preenchimento listrado do que é "gasto único" ou "à parte" (.hachcss, folha.css).</summary>
internal static class Hachura
{
    public static void Preencher(ICanvas canvas, RectF area)
    {
        canvas.SaveState();
        canvas.FillColor = Tokens.Cor("HachuraFundo");
        canvas.FillRectangle(area);
        canvas.ClipRectangle(area);
        canvas.StrokeColor = Tokens.Cor("Hachura");
        canvas.StrokeSize = 2;
        for (var x = area.Left - area.Height; x < area.Right; x += 5)
        {
            canvas.DrawLine(x, area.Bottom, x + area.Height, area.Top);
        }

        canvas.RestoreState();
    }
}
