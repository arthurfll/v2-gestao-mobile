using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <param name="Nota">O texto da mudança percebida, sob o valor.</param>
public sealed record DataDaFicha(string Rotulo, string Valor, Tom Tom = Tom.Normal, string Nota = "")
{
    public bool TemNota => Nota.Length > 0;

    public bool EmAviso => Tom == Tom.Aviso;

    public bool EmAlerta => Tom == Tom.Alerta;
}
