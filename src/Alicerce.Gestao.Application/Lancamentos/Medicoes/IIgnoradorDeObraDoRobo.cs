using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Application.Lancamentos.Medicoes;

public interface IIgnoradorDeObraDoRobo
{
    /// <summary>Obra do SIGSOP que não vai ser cadastrada: sai do quadro. Só o Super Admin.</summary>
    Task<Resultado<bool>> IgnorarAsync(string codigo, CancellationToken cancelamento);
}
