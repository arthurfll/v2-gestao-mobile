using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Autenticacao;

/// <summary>Quem está usando o app agora. A memória de leitura é ajustada antes de qualquer aviso.</summary>
public sealed class SessaoAtual(CacheDeConsultas cache) : IExpiracaoDeSessao, IAcessoRecusado
{
    public Usuario? Usuario { get; private set; }

    public event EventHandler? Mudou;

    /// <summary>O menu pode estar desatualizado: vale conferir o acesso de novo.</summary>
    public event EventHandler? AcessoRecusado;

    public void Definir(Usuario? usuario)
    {
        var mudou = usuario?.Impressao != Usuario?.Impressao;
        cache.SincronizarSessao(usuario);
        Usuario = usuario;
        if (mudou)
        {
            Mudou?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Expirar() => Definir(null);

    public void Recusar() => AcessoRecusado?.Invoke(this, EventArgs.Empty);
}
