namespace Alicerce.Gestao.Application.Autenticacao;

/// <summary>Avisado quando o servidor deixa de reconhecer a sessão.</summary>
public interface IExpiracaoDeSessao
{
    void Expirar();
}
