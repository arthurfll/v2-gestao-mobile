using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using Alicerce.Gestao.Presentation.Lancamentos.Saldos;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.Presentation.Tests;

public class SaldoTests
{
    private static (PrincipalViewModel Principal, SaldoViewModel Saldo, DialogosFalsos Dialogos) Abrir(
        string email = "admin@exemplo.com")
    {
        var dialogos = new DialogosFalsos();
        var principal = Telas.Principal(email, dialogos: dialogos);
        principal.Mais.Abrir.Execute(null);
        principal.MenuMais.Areas.Single(a => a.Titulo == "Lançamentos").Abrir.Execute(null);
        return (principal, Assert.IsType<SaldoViewModel>(principal.Tela), dialogos);
    }

    private static CampoViewModel PrimeiroSaldo(SaldoViewModel tela) =>
        tela.Empresas[0].Contas[0].Campos[(int)CampoDeSaldo.SaldoEmConta];

    [Fact]
    public void Dia_de_hoje_abre_em_branco_e_sem_nada_a_salvar()
    {
        var (_, tela, _) = Abrir();

        Assert.True(tela.TemDados);
        Assert.Equal("Dia não lançado", tela.Situacao);
        Assert.True(tela.PodeCopiar);
        Assert.Equal(string.Empty, PrimeiroSaldo(tela).Texto);
        Assert.False(tela.SalvarCommand.CanExecute(null));
    }

    [Fact]
    public async Task Copiar_o_dia_anterior_salvar_e_reler()
    {
        var (_, tela, dialogos) = Abrir();

        tela.CopiarAnteriorCommand.Execute(null);
        PrimeiroSaldo(tela).Texto = "1.000";
        await tela.SalvarCommand.ExecuteAsync(null);

        Assert.Empty(dialogos.Perguntas);
        Assert.StartsWith("Salvo: ", tela.Mensagem, StringComparison.Ordinal);
        Assert.False(tela.Sujo);
        Assert.StartsWith("Salvo por ", tela.Situacao, StringComparison.Ordinal);
        Assert.Equal("1.000,00", PrimeiroSaldo(tela).Texto);
    }

    [Fact]
    public async Task Conta_em_branco_pede_confirmacao_antes_de_gravar_zero()
    {
        var (_, tela, dialogos) = Abrir();
        dialogos.Resposta = false;
        PrimeiroSaldo(tela).Texto = "10";

        await tela.SalvarCommand.ExecuteAsync(null);

        Assert.Equal(["Contas em branco"], dialogos.Perguntas);
        Assert.True(tela.Sujo);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("999.999.999")]
    public void Erro_de_digitacao_nao_deixa_salvar(string utilizado)
    {
        var (_, tela, _) = Abrir();
        tela.CopiarAnteriorCommand.Execute(null);

        tela.Empresas[0].Contas[0].Campos[(int)CampoDeSaldo.UtilizadoChequeEspecial].Texto = utilizado;

        Assert.True(tela.Empresas[0].TemErros);
        Assert.False(tela.SalvarCommand.CanExecute(null));
    }

    [Fact]
    public void Sair_com_digitacao_pendente_pede_confirmacao()
    {
        var (principal, tela, dialogos) = Abrir();
        PrimeiroSaldo(tela).Texto = "10";
        dialogos.Resposta = false;

        principal.Inicio.Abrir.Execute(null);
        Assert.Same(tela, principal.Tela);
        Assert.True(principal.Voltar());
        Assert.Same(tela, principal.Tela);

        dialogos.Resposta = true;
        principal.Inicio.Abrir.Execute(null);
        Assert.True(principal.MostrandoInicio);
        Assert.False(tela.Sujo);
    }

    [Fact]
    public async Task Conta_criada_aparece_no_lancamento_e_duplicada_e_recusada()
    {
        var (_, tela, _) = Abrir();
        await tela.Contas.AlternarPainelCommand.ExecuteAsync(null);
        tela.Contas.Banco = "Banco Novo";
        tela.Contas.Descricao = "Teste";

        await tela.Contas.GravarCommand.ExecuteAsync(null);
        Assert.Contains(tela.Empresas[0].Contas, c => c.Nome == "Banco Novo · Teste");

        tela.Contas.Banco = "Banco Novo";
        tela.Contas.Descricao = "Teste";
        await tela.Contas.GravarCommand.ExecuteAsync(null);
        Assert.StartsWith("Já existe a conta", tela.Contas.Erro, StringComparison.Ordinal);
    }
}
