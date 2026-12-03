using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

public sealed class ContaCadastradaViewModel(
    ContaCadastrada conta, bool superadmin, Action<ContaCadastrada> editar, Func<ContaCadastrada, Task> alternar)
{
    public string Nome => conta.Nome;

    public string Detalhe => $"{conta.Dados.Empresa} · gerente {conta.Dados.Gerente ?? "—"} · último saldo: "
        + (conta.UltimoSaldo is { } d ? Formato.Data(d) : "nunca lançado");

    public string Situacao => conta.Dados.Ativa ? "ativa" : "desativada";

    public string RotuloDeSituacao => conta.Dados.Ativa ? "Desativar" : "Reativar";

    // Desativar é remoção lógica: só o Super Admin pode. Reativar e editar seguem normais.
    public bool PodeAlternar => !conta.Dados.Ativa || superadmin;

    public ICommand Editar { get; } = new RelayCommand(() => editar(conta));

    public ICommand Alternar { get; } = new AsyncRelayCommand(() => alternar(conta));
}
