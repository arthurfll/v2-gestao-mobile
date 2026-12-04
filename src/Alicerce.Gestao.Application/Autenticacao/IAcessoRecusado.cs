namespace Alicerce.Gestao.Application.Autenticacao;

/// <summary>Avisado quando o servidor recusa uma chamada por falta de permissão (403).</summary>
public interface IAcessoRecusado
{
    void Recusar();
}
