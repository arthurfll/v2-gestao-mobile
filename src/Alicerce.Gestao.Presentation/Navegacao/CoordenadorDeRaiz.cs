using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Presentation.Navegacao;

/// <summary>Escolhe a tela raiz a partir da sessão. Nenhum ViewModel navega para entrar ou sair.</summary>
public sealed class CoordenadorDeRaiz
{
    private readonly SessaoAtual _sessao;
    private readonly INavegacao _navegacao;

    public CoordenadorDeRaiz(SessaoAtual sessao, INavegacao navegacao)
    {
        _sessao = sessao;
        _navegacao = navegacao;
        sessao.Mudou += (_, _) => Aplicar();
    }

    public void Aplicar() => _navegacao.IrPara(_sessao.Usuario switch
    {
        null => Raiz.Entrada,
        { Etapa: EtapaLogin.Ok } => Raiz.Principal,
        _ => Raiz.TrocaDeSenha,
    });
}
