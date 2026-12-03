using System.Globalization;
using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.App.Componentes;

/// <summary>Linhas de percentual sob um gráfico de colunas, alinhadas a elas. Só desenha.</summary>
public sealed class FaixaDeRazao : GraphicsView, IDrawable
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    public static readonly BindableProperty DadosProperty = BindableProperty.Create(
        nameof(Dados), typeof(GraficoDeRazao), typeof(FaixaDeRazao),
        propertyChanged: (alvo, _, _) => ((FaixaDeRazao)alvo).Atualizar());

    public FaixaDeRazao()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        InputTransparent = true;
    }

    public GraficoDeRazao? Dados
    {
        get => (GraficoDeRazao?)GetValue(DadosProperty);
        set => SetValue(DadosProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Dados is not { } dados || !dados.Linhas.Any(l => l.Valores.Count(v => v is not null) >= 2))
        {
            return;
        }

        var todos = dados.Linhas.SelectMany(l => l.Valores).OfType<decimal>().ToList();
        if (dados.Faixa is { } limites)
        {
            todos.Add(limites.Minimo);
            todos.Add(limites.Maximo);
        }

        var baixo = (float)(todos.Min() * 0.85m);
        var alto = (float)(todos.Max() * 1.08m);
        var amplitude = alto - baixo == 0 ? 1 : alto - baixo;
        const float topo = 16;
        float Y(decimal v) => topo + ((dirtyRect.Height - topo - 4) * (1 - (((float)v - baixo) / amplitude)));
        var largura = dirtyRect.Width - BarrasEmpilhadas.Esquerda - BarrasEmpilhadas.Direita;

        if (dados.Faixa is { } faixa)
        {
            canvas.FillColor = Tokens.Cor("GoodBg");
            canvas.FillRectangle(BarrasEmpilhadas.Esquerda, Y(faixa.Maximo), largura, Y(faixa.Minimo) - Y(faixa.Maximo));
            canvas.FontColor = Tokens.Cor("Good");
            canvas.FontSize = 9;
            canvas.DrawString(faixa.Rotulo, BarrasEmpilhadas.Esquerda + 4, Y(faixa.Minimo) - 12, largura, 12, HorizontalAlignment.Left, VerticalAlignment.Center);
        }

        canvas.FontColor = Tokens.Cor("Ink2");
        canvas.FontSize = 10;
        canvas.DrawString(dados.Rotulo, 4, 0, dirtyRect.Width - 8, 13, HorizontalAlignment.Left, VerticalAlignment.Center);

        foreach (var linha in dados.Linhas)
        {
            var vaga = largura / linha.Valores.Count;
            var pontos = linha.Valores
                .Select((v, i) => (Valor: v, X: BarrasEmpilhadas.Esquerda + (vaga * i) + (vaga / 2)))
                .Where(p => p.Valor is not null)
                .Select(p => (Valor: p.Valor!.Value, Ponto: new PointF(p.X, Y(p.Valor!.Value))))
                .ToList();
            if (pontos.Count < 2)
            {
                continue;
            }

            var cor = Tokens.Cor(linha.Cor);
            canvas.StrokeColor = cor;
            canvas.StrokeSize = 2;
            for (var i = 1; i < pontos.Count; i++)
            {
                canvas.DrawLine(pontos[i - 1].Ponto, pontos[i].Ponto);
            }

            var ultimo = pontos[^1];
            canvas.FillColor = cor;
            canvas.FillCircle(ultimo.Ponto, 3);
            canvas.FontColor = cor;
            canvas.FontSize = 10;
            canvas.DrawString(
                (ultimo.Valor * 100).ToString("0.#", Cultura) + "%", ultimo.Ponto.X - 45, ultimo.Ponto.Y - 15, 42, 12,
                HorizontalAlignment.Right, VerticalAlignment.Center);
        }
    }

    private void Atualizar()
    {
        SemanticProperties.SetDescription(this, Dados?.Rotulo);
        Invalidate();
    }
}
