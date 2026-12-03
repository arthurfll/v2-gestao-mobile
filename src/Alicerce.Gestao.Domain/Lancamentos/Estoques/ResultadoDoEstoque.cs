namespace Alicerce.Gestao.Domain.Lancamentos.Estoques;

public sealed record ResultadoDoEstoque(int Novas, int Alteradas)
{
    public string Mensagem => Novas + Alteradas == 0
        ? "Nada mudou — nada foi gravado."
        : $"Salvo: {Novas} novo(s), {Alteradas} alterado(s).";
}
