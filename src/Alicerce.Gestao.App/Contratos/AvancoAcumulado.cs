using System.Windows.Input;
using Alicerce.Gestao.App.Componentes;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Presentation.Contratos.PorObra;

namespace Alicerce.Gestao.App.Contratos;

/// <summary>Medido (linha), recebido e retenção (áreas) acumulados, com a linha tracejada do valor do contrato.</summary>
public sealed class AvancoAcumulado : GraphicsView, IDrawable
{
    private const float Esquerda = 46, Direita = 10, Topo = 16, Base = 18;

    public static readonly BindableProperty DadosProperty = BindableProperty.Create(
        nameof(Dados), typeof(GraficoAcumulado), typeof(AvancoAcumulado),
        propertyChanged: (alvo, _, _) => ((AvancoAcumulado)alvo).Atualizar());

    public static readonly BindableProperty SelecionarProperty = BindableProperty.Create(
        nameof(Selecionar), typeof(ICommand), typeof(AvancoAcumulado));

    private PointF? _inicio;

    public AvancoAcumulado()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;
        StartInteraction += (_, e) => _inicio = e.Touches.Length > 0 ? e.Touches[0] : null;
        EndInteraction += AoSoltar;
    }

    public GraficoAcumulado? Dados
    {
        get => (GraficoAcumulado?)GetValue(DadosProperty);
        set => SetValue(DadosProperty, value);
    }

    public ICommand? Selecionar
    {
        get => (ICommand?)GetValue(SelecionarProperty);
        set => SetValue(SelecionarProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Dados is not { Pontos.Count: > 0 } dados)
        {
            return;
        }

        var pontos = dados.Pontos;
        var maximo = Math.Max(Math.Max(dados.Contrato, pontos[^1].Medido), 1);
        var passo = Texto.Passo(maximo);
        var teto = Math.Ceiling(maximo / passo) * passo;
        var largura = dirtyRect.Width - Esquerda - Direita;
        var altura = dirtyRect.Height - Topo - Base;
        float X(int i) => Esquerda + (largura * (pontos.Count > 1 ? (float)i / (pontos.Count - 1) : 0.5f));
        float Y(decimal v) => Topo + (altura * (float)((teto - v) / teto));

        canvas.FontSize = 10;
        for (var v = 0m; v <= teto; v += passo)
        {
            canvas.StrokeColor = Tokens.Cor(v == 0 ? "Line" : "Line2");
            canvas.StrokeSize = 1;
            canvas.DrawLine(Esquerda, Y(v), dirtyRect.Width - Direita, Y(v));
            canvas.FontColor = Tokens.Cor("Ink2");
            canvas.DrawString(Texto.Eixo(v), 0, Y(v) - 7, Esquerda - 5, 14, HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        void Area(Func<PontoAcumulado, decimal> de, Func<PontoAcumulado, decimal> ate, string cor)
        {
            var caminho = new PathF();
            caminho.MoveTo(X(0), Y(ate(pontos[0])));
            for (var i = 1; i < pontos.Count; i++)
            {
                caminho.LineTo(X(i), Y(ate(pontos[i])));
            }

            for (var i = pontos.Count - 1; i >= 0; i--)
            {
                caminho.LineTo(X(i), Y(de(pontos[i])));
            }

            caminho.Close();
            canvas.FillColor = Tokens.Cor(cor).WithAlpha(0.9f);
            canvas.FillPath(caminho);
        }

        Area(_ => 0, p => p.Recebido, "ContratoPositivo");
        Area(p => p.Recebido, p => p.Recebido + p.Retencao, "ContratoSemPendencia");

        if (dados.Contrato > 0)
        {
            canvas.StrokeColor = Tokens.Cor("Ink");
            canvas.StrokeSize = 1;
            canvas.StrokeDashPattern = [5, 4];
            canvas.DrawLine(Esquerda, Y(dados.Contrato), dirtyRect.Width - Direita, Y(dados.Contrato));
            canvas.StrokeDashPattern = null;
            canvas.FontColor = Tokens.Cor("Ink");
            canvas.DrawString("contrato", Esquerda + 4, Y(dados.Contrato) - 14, 80, 12, HorizontalAlignment.Left, VerticalAlignment.Center);
        }

        canvas.StrokeColor = Tokens.Cor("ContratoRecebido");
        canvas.StrokeSize = 2.2f;
        for (var i = 1; i < pontos.Count; i++)
        {
            canvas.DrawLine(X(i - 1), Y(pontos[i - 1].Medido), X(i), Y(pontos[i].Medido));
        }

        canvas.FillColor = Tokens.Cor("ContratoRecebido");
        canvas.FillCircle(X(pontos.Count - 1), Y(pontos[^1].Medido), 3);

        if (dados.Selecionado >= 0 && dados.Selecionado < pontos.Count)
        {
            canvas.StrokeColor = Tokens.Cor("Destaque");
            canvas.StrokeSize = 1.5f;
            canvas.DrawLine(X(dados.Selecionado), Topo, X(dados.Selecionado), Topo + altura);
        }

        var intervalo = Math.Max(1, (int)Math.Ceiling(pontos.Count / Math.Max(1, largura / 48)));
        canvas.FontColor = Tokens.Cor("Ink2");
        for (var i = 0; i < pontos.Count; i += intervalo)
        {
            var x = Math.Min(X(i) - 22, dirtyRect.Width - 44);
            canvas.DrawString(pontos[i].Rotulo, x, dirtyRect.Height - 15, 44, 14, HorizontalAlignment.Center, VerticalAlignment.Center);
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
        if (Dados is not { Pontos.Count: > 0 } dados || e.Touches.Length == 0 || _inicio is not { } inicio
            || inicio.Distance(e.Touches[0]) > 10)
        {
            return;
        }

        var largura = (float)Width - Esquerda - Direita;
        var posicao = (e.Touches[0].X - Esquerda) / largura * (dados.Pontos.Count - 1);
        var indice = Math.Clamp((int)Math.Round(posicao), 0, dados.Pontos.Count - 1);
        if (Selecionar?.CanExecute(indice) == true)
        {
            Selecionar.Execute(indice);
        }
    }
}
