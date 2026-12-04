using System.Windows.Input;
using Alicerce.Gestao.App.Componentes;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Presentation.Contratos.PorObra;

namespace Alicerce.Gestao.App.Contratos;

/// <summary>Medições e recebimento: uma coluna por medição ou por mês; reajuste com contorno tracejado.</summary>
public sealed class ColunasDasMedicoes : GraphicsView, IDrawable
{
    private const float Esquerda = 46, Direita = 8, Topo = 16, Base = 32;

    public static readonly BindableProperty DadosProperty = BindableProperty.Create(
        nameof(Dados), typeof(GraficoDeMedicoes), typeof(ColunasDasMedicoes),
        propertyChanged: (alvo, _, _) => ((ColunasDasMedicoes)alvo).Atualizar());

    public static readonly BindableProperty SelecionarProperty = BindableProperty.Create(
        nameof(Selecionar), typeof(ICommand), typeof(ColunasDasMedicoes));

    private PointF? _inicio;

    public ColunasDasMedicoes()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        StartInteraction += (_, e) => _inicio = e.Touches.Length > 0 ? e.Touches[0] : null;
        EndInteraction += AoSoltar;
    }

    public GraficoDeMedicoes? Dados
    {
        get => (GraficoDeMedicoes?)GetValue(DadosProperty);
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

        var largura = dirtyRect.Width - Esquerda - Direita;
        var altura = dirtyRect.Height - Topo - Base;
        var maximo = Math.Max(dados.Colunas.Max(c => c.Total), 1);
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

        var vaga = largura / dados.Colunas.Count;
        var barra = Math.Min(26, vaga * 0.6f);
        // Em tela estreita os rótulos são intercalados para não se sobreporem.
        var intervalo = Math.Max(1, (int)Math.Ceiling(36 / vaga));
        for (var i = 0; i < dados.Colunas.Count; i++)
        {
            var coluna = dados.Colunas[i];
            var centro = Esquerda + (vaga * i) + (vaga / 2);
            if (i == dados.Selecionada)
            {
                canvas.FillColor = Tokens.Cor("DestaqueBg");
                canvas.FillRectangle(Esquerda + (vaga * i), Topo, vaga, altura);
            }

            var acumulado = 0m;
            foreach (var segmento in coluna.Segmentos)
            {
                canvas.FillColor = Tokens.Cor(segmento.Cor);
                canvas.FillRectangle(
                    centro - (barra / 2), Y(acumulado + segmento.Valor), barra,
                    Math.Max(1, Y(acumulado) - Y(acumulado + segmento.Valor)));
                acumulado += segmento.Valor;
            }

            if (coluna.Contorno)
            {
                canvas.StrokeColor = Tokens.Cor("Ink2");
                canvas.StrokeSize = 1.5f;
                canvas.StrokeDashPattern = [3, 2];
                canvas.DrawRectangle(centro - (barra / 2), Y(coluna.Total), barra, Math.Max(1, Y(0) - Y(coluna.Total)));
                canvas.StrokeDashPattern = null;
            }

            var comRotulo = (dados.Colunas.Count - 1 - i) % intervalo == 0;
            if (coluna.Nota is { } nota && (comRotulo || i == dados.Selecionada))
            {
                canvas.FontColor = Tokens.Cor("Ink");
                canvas.FontSize = 9;
                canvas.DrawString(nota, centro - 24, Y(coluna.Total) - 13, 48, 12, HorizontalAlignment.Center, VerticalAlignment.Center);
            }

            if (comRotulo)
            {
                canvas.FontColor = Tokens.Cor("Ink2");
                canvas.FontSize = 10;
                canvas.DrawString(coluna.Rotulo, centro - 24, dirtyRect.Height - Base + 2, 48, 14, HorizontalAlignment.Center, VerticalAlignment.Center);
                if (coluna.SubRotulo is { } sub)
                {
                    canvas.FontSize = 9;
                    canvas.DrawString(sub, centro - 24, dirtyRect.Height - Base + 16, 48, 13, HorizontalAlignment.Center, VerticalAlignment.Center);
                }
            }
        }
    }

    private void Atualizar()
    {
        SemanticProperties.SetDescription(this, Dados?.Descricao);
        Invalidate();
    }

    private void AoSoltar(object? origem, TouchEventArgs e)
    {
        // Um arrasto é rolagem da tela, não escolha.
        if (Dados is not { Colunas.Count: > 0 } dados || e.Touches.Length == 0 || _inicio is not { } inicio
            || inicio.Distance(e.Touches[0]) > 10)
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
