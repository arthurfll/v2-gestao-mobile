using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

public sealed class ModuloLancamentos : IModuloDeMenu
{
    public int Ordem => 60;

    public Area Area { get; } = new("Lançamentos", "lancamentos", TipoDeArea.Lancamento,
    [
        new Pagina("saldo", "Saldo bancário", Telas.Saldo),
        new Pagina("estoque", "Estoque das obras", Telas.Saldo),
        new Pagina("medicoes", "Medições", Telas.Medicoes),
        new Pagina("obras", "Obras", Telas.Obras),
        new Pagina("contratos", "Contratos", Telas.Contratos),
    ]);
}
