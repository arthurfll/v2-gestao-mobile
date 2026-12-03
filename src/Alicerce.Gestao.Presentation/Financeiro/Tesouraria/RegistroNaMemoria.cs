namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

public sealed record RegistroNaMemoria(string Nome, string Valor, string Apoio, bool Destaque, bool Total) : ItemDaMemoria
{
    public bool TemApoio => Apoio.Length > 0;

    public string Descricao => (Destaque ? "Em destaque. " : string.Empty) + $"{Nome}: {Valor}. {Apoio}";
}
