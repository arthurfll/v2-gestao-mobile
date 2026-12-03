using System.Windows.Input;
using Alicerce.Gestao.App.Componentes;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

namespace Alicerce.Gestao.App.Financeiro.Tesouraria;

/// <summary>
/// Semanas realizadas e projetadas com as duas linhas de saldo (gProj, tesouraria/desenho.ts). Tocar em uma
/// semana a seleciona. Só desenha.
/// </summary>
public sealed class GraficoDeProjecao : GraphicsView, IDrawable
{
    public static readonly BindableProperty DadosProperty = BindableProperty.Create(
        nameof(Dados), typeof(GraficoDaProjecao), typeof(GraficoDeProjecao),
        propertyChanged: (alvo, _, _) => ((GraficoDeProjecao)alvo).Atualizar());

    public static readonly BindableProperty SelecionarProperty = BindableProperty.Create(
        nameof(Selecionar), typeof(ICommand), typeof(GraficoDeProjecao));

    private const float Esquerda = 48, Direita = 8, Topo = 18, Base = 18;

    public GraficoDeProjecao()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        EndInteraction += AoTocar;
    }

    public GraficoDaProjecao? Dados
    {
        get => (GraficoDaProjecao?)GetValue(DadosProperty);
        set => SetValue(DadosProperty, value);
    }

    public ICommand? Selecionar
    {
        get => (ICommand?)GetValue(SelecionarProperty);
        set => SetValue(SelecionarProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Dados is not { Semanas.Count: > 0 } dados)
        {
            return;
        }

        var semanas = dados.Semanas;
        var realizadas = dados.Realizadas;
        var largura = dirtyRect.Width - Esquerda - Direita;
        var altura = dirtyRect.Height - Topo - Base;
        var saldos = semanas.SelectMany(s => new[] { s.SaldoNoErp, s.SaldoNoCenario }).OfType<decimal>().ToList();
        var topo = Math.Max(0, semanas.Select(s => s.Entradas).Concat(saldos).Max());
        var fundo = semanas.Select(s => -s.Saidas).Concat(saldos).Append(-dados.LimiteLivre).Min();
        var passo = Texto.Passo(topo - fundo);
        var maximo = Math.Ceiling(topo / passo) * passo;
        var minimo = Math.Floor(fundo / passo) * passo;
        var amplitude = maximo - minimo == 0 ? 1 : maximo - minimo;
        float Y(decimal v) => Topo + (altura * (float)((maximo - v) / amplitude));
        var vaga = largura / semanas.Count;
        float X(int i) => Esquerda + (vaga * i) + (vaga / 2);
        var hoje = Esquerda + (vaga * realizadas);

        canvas.FillColor = Tokens.Cor("TesRealizado");
        canvas.FillRectangle(Esquerda, Topo, hoje - Esquerda, altura);
        // Abaixo da linha vermelha o limite acabou: falta dinheiro.
        var limite = Y(-dados.LimiteLivre);
        canvas.FillColor = Tokens.Cor("TesCriticoFundo");
        canvas.FillRectangle(hoje, limite, dirtyRect.Width - Direita - hoje, Math.Max(0, Topo + altura - limite));
        if (dados.Selecionada >= 0)
        {
            canvas.FillColor = Tokens.Cor("DestaqueBg");
            canvas.FillRectangle(Esquerda + (vaga * dados.Selecionada), Topo, vaga, altura);
        }

        canvas.FontSize = 10;
        for (var v = minimo; v <= maximo; v += passo)
        {
            canvas.StrokeColor = Tokens.Cor(v == 0 ? "TesRestoDoEstoque" : "Line2");
            canvas.StrokeSize = 1;
            canvas.DrawLine(Esquerda, Y(v), dirtyRect.Width - Direita, Y(v));
            canvas.FontColor = Tokens.Cor("Ink2");
            canvas.DrawString(Texto.Eixo(v), 0, Y(v) - 7, Esquerda - 5, 14, HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        canvas.StrokeColor = Tokens.Cor("TesCritico");
        canvas.DrawLine(hoje, limite, dirtyRect.Width - Direita, limite);
        canvas.FontColor = Tokens.Cor("TesCritico");
        canvas.DrawString("▼ falta dinheiro", hoje + 4, Topo + altura - 14, largura, 12, HorizontalAlignment.Left, VerticalAlignment.Center);

        var barra = Math.Min(14, vaga * 0.36f);
        for (var i = 0; i < semanas.Count; i++)
        {
            var semana = semanas[i];
            var alfa = semana.Realizada ? 1f : 0.45f;
            canvas.FillColor = Tokens.Cor("TesEntradas").WithAlpha(alfa);
            canvas.FillRectangle(X(i) - barra - 0.5f, Y(semana.Entradas), barra, Math.Max(0, Y(0) - Y(semana.Entradas)));
            canvas.FillColor = Tokens.Cor("TesSaidas").WithAlpha(alfa);
            canvas.FillRectangle(X(i) + 0.5f, Y(0), barra, Math.Max(0, Y(-semana.Saidas) - Y(0)));
        }

        if (realizadas > 0)
        {
            canvas.StrokeColor = Tokens.Cor("Ink");
            canvas.StrokeSize = 1.5f;
            canvas.DrawLine(hoje, Topo - 2, hoje, Topo + altura);
        }

        canvas.FontColor = Tokens.Cor("Ink2");
        canvas.FontSize = 9;
        canvas.DrawString("REALIZADO", Esquerda + 2, 2, Math.Max(0, hoje - Esquerda), 12, HorizontalAlignment.Left, VerticalAlignment.Center);
        canvas.DrawString("PROJEÇÃO · 13 semanas", hoje + 4, 2, dirtyRect.Width - hoje - 4, 12, HorizontalAlignment.Left, VerticalAlignment.Center);

        Tracar(canvas, semanas, s => s.SaldoNoCenario, X, Y, "TesTendencia", tracejada: true);
        Tracar(canvas, semanas, s => s.SaldoNoErp, X, Y, "TesSaldo", tracejada: false);

        var menor = realizadas + dados.SemanaDoMenor;
        if (dados.SemanaDoMenor >= 0 && menor < semanas.Count && semanas[menor].SaldoNoCenario is { } valor)
        {
            var ponto = new PointF(X(menor), Y(valor));
            canvas.FillColor = Tokens.Cor(valor + dados.LimiteLivre < 0 ? "TesCritico" : "TesSaldo");
            canvas.FillCircle(ponto, 5);
            const float caixa = 150;
            var x = Math.Clamp(ponto.X - (caixa / 2), Esquerda, Math.Max(Esquerda, dirtyRect.Width - caixa));
            canvas.FillColor = Colors.White.WithAlpha(0.85f);
            canvas.FillRoundedRectangle(x, ponto.Y - 21, caixa, 13, 3);
            canvas.FontColor = Tokens.Cor("Ink");
            canvas.FontSize = 10;
            canvas.DrawString(dados.TextoDoMenor, x, ponto.Y - 21, caixa, 13, HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        var intervalo = Math.Max(1, (int)Math.Ceiling(34 / vaga));
        canvas.FontColor = Tokens.Cor("Ink2");
        canvas.FontSize = 10;
        for (var i = 0; i < semanas.Count; i += intervalo)
        {
            canvas.DrawString(semanas[i].Rotulo, X(i) - 20, dirtyRect.Height - 14, 40, 13, HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }

    private static void Tracar(
        ICanvas canvas, IReadOnlyList<SemanaNoGrafico> semanas, Func<SemanaNoGrafico, decimal?> saldo, Func<int, float> x,
        Func<decimal, float> y, string cor, bool tracejada)
    {
        canvas.StrokeColor = Tokens.Cor(cor);
        canvas.StrokeSize = 2.2f;
        canvas.StrokeDashPattern = tracejada ? [3, 2] : null;
        PointF? anterior = null;
        for (var i = 0; i < semanas.Count; i++)
        {
            if (saldo(semanas[i]) is not { } valor)
            {
                continue;
            }

            var ponto = new PointF(x(i), y(valor));
            if (anterior is { } de)
            {
                canvas.DrawLine(de, ponto);
            }

            anterior = ponto;
        }

        canvas.StrokeDashPattern = null;
        if (anterior is { } fim)
        {
            canvas.FillColor = Tokens.Cor(cor);
            canvas.FillCircle(fim, 3.5f);
        }
    }

    private void Atualizar()
    {
        SemanticProperties.SetDescription(this, Dados?.Descricao);
        Invalidate();
    }

    private void AoTocar(object? origem, TouchEventArgs e)
    {
        if (Dados is not { Semanas.Count: > 0 } dados || e.Touches.Length == 0)
        {
            return;
        }

        var vaga = ((float)Width - Esquerda - Direita) / dados.Semanas.Count;
        var indice = (int)Math.Floor((e.Touches[0].X - Esquerda) / vaga);
        if (indice >= 0 && indice < dados.Semanas.Count && Selecionar?.CanExecute(indice) == true)
        {
            Selecionar.Execute(indice);
        }
    }
}
