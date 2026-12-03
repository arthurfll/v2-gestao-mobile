using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Contratos;

public sealed class PainelDeContratosSimulado(SessaoAtual sessao, TimeProvider relogio) : ILeitorDoPainelDeContratos
{
    // A rota aceita qualquer uma das três (backend/app/rotas/painel_contratos.py).
    private static readonly string[] Permissoes = [Telas.Carteira, Telas.PorObra, Telas.Inicio];

    public Task<Resultado<DadosDeContratos>> ObterAsync(CancellationToken cancelamento)
    {
        var tela = Permissoes.FirstOrDefault(t => sessao.Usuario?.Pode(t) == true) ?? Permissoes[0];
        return sessao.Responder(tela, () => CarteiraInventada.Gerar(FusoDaEmpresa.Hoje(relogio), sessao.Usuario!.Escopo), cancelamento);
    }
}
