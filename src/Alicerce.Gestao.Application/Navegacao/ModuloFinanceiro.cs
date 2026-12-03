using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

public sealed class ModuloFinanceiro : IModuloDeMenu
{
    public int Ordem => 20;

    public Area Area { get; } = new("Financeiro", "financeiro", TipoDeArea.Analise,
    [
        new Pagina("tesouraria", "Tesouraria", Telas.Tesouraria),
        new Pagina("fluxo", "Fluxo de caixa", Telas.FluxoCaixa),
        new Pagina("contaspagar", "Contas a pagar", Telas.ContasPagar),
        new Pagina("folha", "Folha e estrutura", Telas.Folha),
    ]);
}
