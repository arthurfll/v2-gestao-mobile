using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Saldos;

/// <summary>Cadastro de contas bancárias, aberto dentro do lançamento do dia.</summary>
public sealed partial class ContasBancariasViewModel(
    ICadastroDeContasBancarias cadastro, IDialogos dialogos, Usuario usuario, Func<bool> diaNaoSalvo,
    Action<string> avisar, Func<Task> recarregarDia) : ObservableObject
{
    private int? _editando;
    private bool _ativaEmEdicao = true;

    [ObservableProperty]
    public partial bool Aberto { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<ContaCadastradaViewModel> Lista { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    public partial string? Erro { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GravarCommand))]
    public partial bool Ocupado { get; set; }

    [ObservableProperty]
    public partial string Resumo { get; set; } = "…";

    public IReadOnlyList<string> Empresas => DadosDaConta.Empresas;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GravarCommand))]
    public partial string Empresa { get; set; } = DadosDaConta.Empresas[0];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GravarCommand))]
    public partial string Banco { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GravarCommand))]
    public partial string Descricao { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Gerente { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TituloDoFormulario), nameof(RotuloDeGravar))]
    public partial bool Editando { get; set; }

    public bool TemErro => Erro is not null;

    public string TituloDoFormulario => Editando ? "Editar conta" : "Nova conta";

    public string RotuloDeGravar => Editando ? "Salvar" : "+ Criar conta";

    private DadosDaConta Digitada => new(
        Empresa, Banco, Descricao, string.IsNullOrWhiteSpace(Gerente) ? null : Gerente, _ativaEmEdicao);

    private bool PodeGravar => !Ocupado && Digitada.Valida;

    [RelayCommand]
    private async Task AlternarPainelAsync(CancellationToken cancelamento)
    {
        Aberto = !Aberto;
        if (Aberto)
        {
            await ListarAsync(cancelamento);
        }
    }

    [RelayCommand]
    private void CancelarEdicao() => Limpar();

    [RelayCommand(CanExecute = nameof(PodeGravar))]
    private async Task GravarAsync(CancellationToken cancelamento)
    {
        var dados = Digitada;
        var gravou = _editando is { } id
            ? await EnviarAsync(() => cadastro.EditarAsync(id, dados, cancelamento), "Conta atualizada.")
            : await EnviarAsync(
                () => cadastro.CriarAsync(dados, cancelamento),
                $"Conta {dados.Banco.Trim()} · {dados.Descricao.Trim()} criada. Ela já aparece no lançamento do dia.");
        if (gravou)
        {
            Limpar();
        }
    }

    private async Task ListarAsync(CancellationToken cancelamento)
    {
        var resposta = await cadastro.ListarAsync(cancelamento);
        if (!resposta.Sucesso)
        {
            Erro = resposta.Falha!.Mensagem;
            return;
        }

        Lista = [.. resposta.Valor.Select(c => new ContaCadastradaViewModel(c, usuario.Superadmin, Editar, AlternarSituacaoAsync))];
        Resumo = $"{resposta.Valor.Count(c => c.Dados.Ativa)} ativas";
    }

    private void Editar(ContaCadastrada conta)
    {
        _editando = conta.Id;
        _ativaEmEdicao = conta.Dados.Ativa;
        (Empresa, Banco, Descricao, Gerente) =
            (conta.Dados.Empresa, conta.Dados.Banco, conta.Dados.Descricao, conta.Dados.Gerente ?? string.Empty);
        Editando = true;
    }

    private void Limpar()
    {
        _editando = null;
        _ativaEmEdicao = true;
        (Empresa, Banco, Descricao, Gerente) = (DadosDaConta.Empresas[0], string.Empty, string.Empty, string.Empty);
        Editando = false;
    }

    private async Task AlternarSituacaoAsync(ContaCadastrada conta)
    {
        var desativar = conta.Dados.Ativa;
        if (desativar && !await dialogos.ConfirmarAsync(
            $"Desativar {conta.Nome}?",
            "Ela sai do lançamento diário e da Tesouraria. Nada é apagado: os saldos já lançados continuam no "
                + "histórico e dá para reativar depois.",
            "Desativar", "Cancelar"))
        {
            return;
        }

        await EnviarAsync(
            () => cadastro.EditarAsync(conta.Id, conta.Dados with { Ativa = !desativar }, CancellationToken.None),
            $"{conta.Nome} {(desativar ? "desativada" : "reativada")}.");
    }

    private async Task<bool> EnviarAsync(Func<Task<Resultado<ContaCadastrada>>> enviar, string sucesso)
    {
        if (diaNaoSalvo())
        {
            Erro = "Salve o saldo do dia antes de mexer nas contas.";
            return false;
        }

        Ocupado = true;
        Erro = null;
        try
        {
            var resposta = await enviar();
            if (!resposta.Sucesso)
            {
                Erro = resposta.Falha!.Mensagem;
                return false;
            }

            await ListarAsync(CancellationToken.None);
            await recarregarDia();
            avisar(sucesso);
            return true;
        }
        finally
        {
            Ocupado = false;
        }
    }
}
