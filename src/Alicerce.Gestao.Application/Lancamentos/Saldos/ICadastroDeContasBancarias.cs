using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;

namespace Alicerce.Gestao.Application.Lancamentos.Saldos;

/// <summary>O financeiro cria, renomeia, desativa e reativa contas sem depender de ninguém.</summary>
public interface ICadastroDeContasBancarias
{
    Task<Resultado<IReadOnlyList<ContaCadastrada>>> ListarAsync(CancellationToken cancelamento);

    Task<Resultado<ContaCadastrada>> CriarAsync(DadosDaConta dados, CancellationToken cancelamento);

    Task<Resultado<ContaCadastrada>> EditarAsync(int id, DadosDaConta dados, CancellationToken cancelamento);
}
