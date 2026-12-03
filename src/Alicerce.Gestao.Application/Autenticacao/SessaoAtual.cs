using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Autenticacao;

/// <summary>Quem está usando o app agora. A memória de leitura é ajustada antes de qualquer aviso.</summary>
public sealed class SessaoAtual(CacheDeConsultas cache) : IExpiracaoDeSessao
{
    public Usuario? Usuario { get; private set; }

    public event EventHandler? Mudou;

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
}
