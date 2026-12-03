using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Application.Lancamentos.Medicoes;

/// <summary>Prévia do servidor, sem gravar.</summary>
public interface ICalculadoraDeRetencao
{
    Task<Resultado<CalculoDeRetencao>> CalcularAsync(DadosDaMedicao dados, CancellationToken cancelamento);
}
