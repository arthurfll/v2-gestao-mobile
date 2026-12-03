namespace Alicerce.Gestao.Application.Contratos.AReceber;

/// <summary>Leva o protocolo para a consulta no Suite CE: copia o número e abre o site no aparelho.</summary>
public interface IConsultaNoSuite
{
    Task<bool> AbrirAsync(string protocolo, Uri endereco);
}
