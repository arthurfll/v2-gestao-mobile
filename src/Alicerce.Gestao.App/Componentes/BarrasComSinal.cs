using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Presentation.Comum.Graficos;

namespace Alicerce.Gestao.App.Componentes;

/// <summary>
/// Uma barra por posição, acima do zero quando positiva e abaixo quando negativa. Tocar em uma posição a seleciona. Só
/// desenha.
/// </summary>
public sealed class BarrasComSinal : GraphicsView, IDrawable
{
    public static readonly BindableProperty DadosProperty = BindableProperty.Create(
        nameof(Dados), typeof(GraficoDeColunas), typeof(BarrasComSinal),
        propertyChanged: (alvo, _, _) => ((BarrasComSinal)alvo).Atualizar());

    public static readonly BindableProperty SelecionarProperty = BindableProperty.Create(
        nameof(Selecionar), typeof(ICommand), typeof(BarrasComSinal));

    private const float Esquerda = 52, Direita = 8, Topo = 8, Base = 18;

    public BarrasComSinal()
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

        var valores = dados.Colunas.Select(c => c.Segmentos.Sum(s => s.Valor)).ToList();
        var maior = Math.Max(valores.Max(), 0);
        var menor = Math.Min(valores.Min(), 0);
        var passo = Texto.Passo(maior - menor == 0 ? 1 : maior - menor);
        var teto = Math.Ceiling(maior / passo) * passo;
        var piso = Math.Floor(menor / passo) * passo;
        var faixa = teto - piso == 0 ? 1 : teto - piso;
        var largura = dirtyRect.Width - Esquerda - Direita;
        var altura = dirtyRect.Height - Topo - Base;
        var vaga = largura / valores.Count;
        var barra = Math.Min(18, vaga * 0.65f);
        float Y(decimal v) => Topo + (altura * (float)((teto - v) / faixa));

        if (dados.Selecionada >= 0 && dados.Selecionada < valores.Count)
        {
            canvas.FillColor = Tokens.Cor("DestaqueBg");
            canvas.FillRectangle(Esquerda + (vaga * dados.Selecionada), Topo, vaga, altura);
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

        // Em tela estreita os rótulos são intercalados para não se sobreporem.
        var intervalo = Math.Max(1, (int)Math.Ceiling(36 / vaga));
        for (var i = 0; i < valores.Count; i++)
        {
            var centro = Esquerda + (vaga * i) + (vaga / 2);
            if (dados.Colunas[i].Segmentos is [var segmento, ..])
            {
                var topoDaBarra = Y(Math.Max(valores[i], 0));
                canvas.FillColor = Tokens.Cor(segmento.Cor);
                canvas.FillRoundedRectangle(
                    centro - (barra / 2), topoDaBarra, barra, Math.Max(1.5f, Y(Math.Min(valores[i], 0)) - topoDaBarra), 2);
            }

            if ((valores.Count - 1 - i) % intervalo == 0)
            {
                canvas.FontColor = Tokens.Cor("Ink2");
                canvas.FontSize = 10;
                canvas.DrawString(
                    dados.Colunas[i].Rotulo, centro - 24, dirtyRect.Height - 15, 48, 14, HorizontalAlignment.Center, VerticalAlignment.Center);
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
