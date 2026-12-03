namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

public sealed record ContaCadastrada(int Id, DadosDaConta Dados, DateOnly? UltimoSaldo)
{
    public string Nome => $"{Dados.Banco} · {Dados.Descricao}";
}
