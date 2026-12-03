using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;

namespace Alicerce.Gestao.Application.Contratos.AReceber;

/// <summary>Pede a releitura do ERP fora do horário automático (só o perfil ADMIN).</summary>
public interface IPedidoDeAtualizacaoDoErp
{
    Task<Resultado<EstadoDaAtualizacao>> PedirAsync(CancellationToken cancelamento);
}
