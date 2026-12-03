using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.App.Componentes;

/// <summary>Colunas empilhadas com linha tracejada de comparação. Tocar em uma coluna a seleciona. Só desenha.</summary>
public sealed class BarrasEmpilhadas : GraphicsView, IDrawable
{
    public static readonly BindableProperty DadosProperty = BindableProperty.Create(
        nameof(Dados), typeof(GraficoDeColunas), typeof(BarrasEmpilhadas),
        propertyChanged: (alvo, _, _) => ((BarrasEmpilhadas)alvo).Atualizar());

    public static readonly BindableProperty SelecionarProperty = BindableProperty.Create(
        nameof(Selecionar), typeof(ICommand), typeof(BarrasEmpilhadas));

    internal const float Esquerda = 46, Direita = 8;
    private const float Topo = 14, Base = 18;

    public BarrasEmpilhadas()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        EndInteraction += AoTocar;
    }

    public GraficoDeColunas? Dados
    {
        get => (GraficoDeColunas?)GetValue(DadosProperty);
        set => SetValue(DadosProperty, value);
    }

    public ICommand? Selecionar
    {
        get => (ICommand?)GetValue(SelecionarProperty);
        set => SetValue(SelecionarProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Dados is not { Colunas.Count: > 0 } dados)
        {
            return;
        }

        var colunas = dados.Colunas;
        var largura = dirtyRect.Width - Esquerda - Direita;
        var altura = dirtyRect.Height - Topo - Base;
        var maximo = colunas.Max(c => Math.Max(c.Segmentos.Sum(s => Math.Max(s.Valor, 0)), c.Marcador ?? 0));
        maximo = maximo <= 0 ? 1 : maximo;
        var passo = Texto.Passo(maximo);
        var teto = Math.Ceiling(maximo / passo) * passo;
        float Y(decimal v) => Topo + (altura * (1 - (float)(v / teto)));

        canvas.FontSize = 10;
        for (var v = 0m; v <= teto; v += passo)
        {
            canvas.StrokeColor = Tokens.Cor(v == 0 ? "Line" : "Line2");
            canvas.StrokeSize = 1;
            canvas.DrawLine(Esquerda, Y(v), dirtyRect.Width - Direita, Y(v));
            canvas.FontColor = Tokens.Cor("Ink2");
            canvas.DrawString(Texto.Eixo(v), 0, Y(v) - 7, Esquerda - 5, 14, HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        var vaga = largura / colunas.Count;
        var barra = Math.Min(26, vaga * 0.7f);
        // Em tela estreita os rótulos são intercalados para não se sobreporem.
        var intervalo = Math.Max(1, (int)Math.Ceiling(36 / vaga));
        PointF? anterior = null;
        for (var i = 0; i < colunas.Count; i++)
        {
            var coluna = colunas[i];
            var centro = Esquerda + (vaga * i) + (vaga / 2);
            if (i == dados.Selecionada)
            {
                canvas.FillColor = Tokens.Cor("DestaqueBg");
                canvas.FillRectangle(Esquerda + (vaga * i), Topo, vaga, altura);
            }

            var acumulado = 0m;
            foreach (var segmento in coluna.Segmentos.Where(s => s.Valor > 0))
            {
                var area = new RectF(
                    centro - (barra / 2), Y(acumulado + segmento.Valor), barra,
                    Math.Max(0, (altura * (float)(segmento.Valor / teto)) - (acumulado > 0 ? 1.5f : 0)));
                canvas.Alpha = coluna.Parcial ? 0.45f : 1;
                if (segmento.Hachurado)
                {
                    Hachura.Preencher(canvas, area);
                }
                else
                {
                    canvas.FillColor = Tokens.Cor(segmento.Cor);
                    canvas.FillRectangle(area);
                }

                canvas.Alpha = 1;
                acumulado += segmento.Valor;
            }

            if (coluna.Marcador is { } marcador)
            {
                var ponto = new PointF(centro, Y(marcador));
                if (anterior is { } de)
                {
                    canvas.StrokeColor = Tokens.Cor("Ink2");
                    canvas.StrokeSize = 1.5f;
                    canvas.StrokeDashPattern = [4, 3];
                    canvas.DrawLine(de, ponto);
                    canvas.StrokeDashPattern = null;
                }

                anterior = ponto;
            }
            else
            {
                anterior = null;
            }

            if (coluna.Nota is { } nota)
            {
                canvas.FontColor = Tokens.Cor("Ink");
                canvas.FontSize = 9;
                canvas.DrawString(nota, centro - 24, Y(acumulado) - 13, 48, 12, HorizontalAlignment.Center, VerticalAlignment.Center);
            }

            if ((colunas.Count - 1 - i) % intervalo == 0)
            {
                canvas.FontColor = Tokens.Cor("Ink2");
                canvas.FontSize = 10;
                canvas.DrawString(coluna.Rotulo, centro - 24, dirtyRect.Height - 15, 48, 14, HorizontalAlignment.Center, VerticalAlignment.Center);
            }
        }
    }

    private void Atualizar()
    {
        SemanticProperties.SetDescription(this, Dados?.Descricao);
        Invalidate();
    }

    private void AoTocar(object? origem, TouchEventArgs e)
    {
        if (Dados is not { Colunas.Count: > 0 } dados || e.Touches.Length == 0)
        {
            return;
        }

        var vaga = ((float)Width - Esquerda - Direita) / dados.Colunas.Count;
        var indice = (int)Math.Floor((e.Touches[0].X - Esquerda) / vaga);
        if (indice >= 0 && indice < dados.Colunas.Count && Selecionar?.CanExecute(indice) == true)
        {
            Selecionar.Execute(indice);
        }
    }
}
