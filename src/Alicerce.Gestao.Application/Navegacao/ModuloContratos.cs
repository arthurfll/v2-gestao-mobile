using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

public sealed class ModuloContratos : IModuloDeMenu
{
    public int Ordem => 30;

    public Area Area { get; } = new("Contratos", "contratos", TipoDeArea.Analise,
    [
        new Pagina("carteira", "Carteira", Telas.Carteira),
        new Pagina("acompanhamento", "Medições a receber", Telas.AReceber),
        new Pagina("acompanhamento/relatorio", "Relatório", Telas.AReceber),
        new Pagina("porobra", "Por obra", Telas.PorObra),
        new Pagina("resultado", "Resultado", Telas.Resultado),
    ]);
}
