using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

public sealed class ItemConferidoViewModel
{
    public ItemConferidoViewModel(ItemDaConferencia item, bool superadmin, Func<ItemDaConferencia, DecisaoDaConferencia, Task> decidir)
    {
        Item = item;
        Opcoes = Pendente
            ?
            [
                .. RegrasDaConferencia.Opcoes(item.Situacao).Select(d => new OpcaoDeDecisao(
                    RegrasDaConferencia.Rotulo(d), superadmin || !RegrasDaConferencia.ExigeSuperadmin(d),
                    new AsyncRelayCommand(() => decidir(item, d)))),
            ]
            : [];
    }

    public ItemDaConferencia Item { get; }

    public string Obra => Item.Obra;

    public string Contrato => Item.Contrato;

    public string Identificacao => $"{TextosDeMedicao.Competencia(Item.Competencia)} · "
        + (Item.Tipo == TipoDeMedicao.Medicao ? "Medição" : "Reajuste");

    public string Valores => $"Lista {Escrito(Item.ValorLista)} · Relatório {Escrito(Item.ValorRelatorio)}";

    public string Explicacao => RegrasDaConferencia.Explicacao(Item.Situacao);

    public bool Pendente => Item.Decisao == DecisaoDaConferencia.Pendente;

    public bool Decidido => !Pendente;

    public string Decisao => RegrasDaConferencia.Rotulo(Item.Decisao);

    public string Autoria => Item.DecididoPor is null ? string.Empty
        : Item.DecididoPor + (Item.DecididoEm is { } quando
            ? $" · {Formato.Data(DateOnly.FromDateTime(FusoDaEmpresa.Converter(quando).DateTime))}"
            : string.Empty);

    public IReadOnlyList<OpcaoDeDecisao> Opcoes { get; }

    public bool TemOpcaoTravada => Opcoes.Any(o => !o.Liberada);

    private static string Escrito(decimal? valor) => valor is { } v ? Formato.Reais(v) : "—";
}
