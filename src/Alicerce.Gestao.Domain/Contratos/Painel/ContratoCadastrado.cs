namespace Alicerce.Gestao.Domain.Contratos.Painel;

public sealed record ContratoCadastrado(int Id, string Nome, string Situacao, decimal? Valor, decimal? Aditivo)
{
    public const string Ativa = "ATIVA";
    public const string Finalizada = "FINALIZADA";
}
