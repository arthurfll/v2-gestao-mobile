using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.App.Componentes;

/// <summary>Linhas sobre um eixo comum, com o zero marcado. Tocar em uma posição a seleciona. Só desenha.</summary>
public sealed class LinhasNoTempo : GraphicsView, IDrawable
{
    public static readonly BindableProperty DadosProperty = BindableProperty.Create(
        nameof(Dados), typeof(GraficoDeLinhas), typeof(LinhasNoTempo),
        propertyChanged: (alvo, _, _) => ((LinhasNoTempo)alvo).Atualizar());

    public static readonly BindableProperty SelecionarProperty = BindableProperty.Create(
        nameof(Selecionar), typeof(ICommand), typeof(LinhasNoTempo));

    private const float Esquerda = 52, Direita = 10, Topo = 8, Base = 18;

    public LinhasNoTempo()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        EndInteraction += AoTocar;
    }

    public GraficoDeLinhas? Dados
    {
        get => (GraficoDeLinhas?)GetValue(DadosProperty);
        set => SetValue(DadosProperty, value);
    }

    public ICommand? Selecionar
    {
        get => (ICommand?)GetValue(SelecionarProperty);
        set => SetValue(SelecionarProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Dados is not { Rotulos.Count: > 1 } dados)
        {
            return;
        }

        var valores = dados.Series.SelectMany(s => s.Valores).Append(0).ToList();
        decimal menor = valores.Min(), maior = valores.Max();
        var passo = Texto.Passo(maior - menor == 0 ? 1 : maior - menor);
        var teto = Math.Ceiling(maior / passo) * passo;
        var piso = Math.Floor(menor / passo) * passo;
        var faixa = teto - piso == 0 ? 1 : teto - piso;
        var largura = dirtyRect.Width - Esquerda - Direita;
        var altura = dirtyRect.Height - Topo - Base;
        var vaga = largura / dados.Rotulos.Count;
        float X(int i) => Esquerda + (vaga * i) + (vaga / 2);
        float Y(decimal v) => Topo + (altura * (float)((teto - v) / faixa));

        if (dados.Selecionada >= 0 && dados.Selecionada < dados.Rotulos.Count)
        {
            canvas.FillColor = Tokens.Cor("DestaqueBg");
            canvas.FillRectangle(Esquerda + (vaga * dados.Selecionada), Topo, vaga, altura);
        }

        if (dados.SombrearNegativo && piso < 0)
        {
            canvas.FillColor = Tokens.Cor("FlxNegativo");
            canvas.FillRectangle(Esquerda, Y(0), largura, Y(piso) - Y(0));
        }

        canvas.FontSize = 10;
        for (var v = piso; v <= teto; v += passo)
        {
            canvas.StrokeColor = Tokens.Cor(v == 0 ? "Ink3" : "Line2");
            canvas.StrokeSize = 1;
            canvas.DrawLine(Esquerda, Y(v), dirtyRect.Width - Direita, Y(v));
            canvas.FontColor = Tokens.Cor("Ink2");
            canvas.DrawString(Texto.Eixo(v), 0, Y(v) - 7, Esquerda - 5, 14, HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        var intervalo = Math.Max(1, (int)Math.Ceiling(26 / vaga));
        for (var i = 0; i < dados.Rotulos.Count; i += intervalo)
        {
            canvas.FontColor = Tokens.Cor("Ink2");
            canvas.DrawString(dados.Rotulos[i], X(i) - 20, dirtyRect.Height - 15, 40, 14, HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        foreach (var serie in dados.Series)
        {
            canvas.StrokeColor = Tokens.Cor(serie.Cor);
            canvas.StrokeSize = serie.Tracejada ? 1.6f : 2.2f;
            canvas.StrokeDashPattern = serie.Tracejada ? [4, 3] : null;
            for (var i = 1; i < serie.Valores.Count; i++)
            {
                canvas.DrawLine(X(i - 1), Y(serie.Valores[i - 1]), X(i), Y(serie.Valores[i]));
            }

            canvas.StrokeDashPattern = null;
            if (!serie.Tracejada)
            {
                canvas.FillColor = Tokens.Cor(serie.Cor);
                for (var i = 0; i < serie.Valores.Count; i++)
                {
                    canvas.FillCircle(X(i), Y(serie.Valores[i]), 3);
                }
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
        if (Dados is not { Rotulos.Count: > 1 } dados || e.Touches.Length == 0)
        {
            return;
        }

        var vaga = ((float)Width - Esquerda - Direita) / dados.Rotulos.Count;
        var indice = (int)Math.Floor((e.Touches[0].X - Esquerda) / vaga);
        if (indice >= 0 && indice < dados.Rotulos.Count && Selecionar?.CanExecute(indice) == true)
        {
            Selecionar.Execute(indice);
        }
    }
}
