namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <summary>Um passo da linha do tempo da ficha.</summary>
public sealed record MarcoDaLinha(string Nome, string Nota, bool Feito, bool Atual)
{
    public bool TemNota => Nota.Length > 0;

    public string Marca => Feito ? "●" : Atual ? "◉" : "○";

    public string Descricao => $"{Nome}, {(Feito ? "feito" : Atual ? "etapa atual" : "pendente")}. {Nota}";
}
