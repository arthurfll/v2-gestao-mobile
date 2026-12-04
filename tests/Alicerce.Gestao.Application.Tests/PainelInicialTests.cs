using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Application.Inicio;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;
using Alicerce.Gestao.Domain.Inicio;

namespace Alicerce.Gestao.Application.Tests;

public class PainelInicialTests
{
    private readonly SessaoAtual _sessao = new(new CacheDeConsultas());
    private readonly Fontes _fontes = new();

    private async Task<PainelInicial> Obter(params string[] telas)
    {
        _sessao.Definir(Usuarios.Criar(permissoes: [.. telas.Select(t => (t, NivelAcesso.Ver))]));
        var painel = new PainelInicialComposto(_fontes, _fontes, _fontes, _sessao, TimeProvider.System);
        return (await painel.ObterAsync(default)).Valor;
    }

    [Fact]
    public async Task Cada_parte_falha_sozinha()
    {
        var painel = await Obter(Telas.Inicio, Telas.Tesouraria, Telas.Carteira, Telas.Compras);

        Assert.Equal("tesouraria fora", painel.Financeiro?.Erro);
        Assert.Equal("contratos fora", painel.Contratos?.Erro);
        Assert.Equal(7m, painel.Compras?.Dados?.GastoNoAno);
        Assert.Equal(new DateOnly(2026, 12, 3), painel.Hoje);
    }

    [Theory]
    [InlineData(new[] { Telas.Inicio }, new[] { "inicio" })]
    [InlineData(new[] { Telas.Tesouraria }, new[] { "tesouraria" })]
    [InlineData(new[] { Telas.PorObra }, new[] { "contratos" })]
    [InlineData(new[] { Telas.AReceber, Telas.Inicio }, new[] { "inicio", "contratos" })]
    public async Task Busca_so_o_que_o_perfil_ve(string[] telas, string[] buscas)
    {
        var painel = await Obter(telas);

        Assert.Equal(buscas, _fontes.Buscas);
        Assert.Null(painel.Compras);
    }

    private sealed class Fontes : ILeitorDosNumerosDoInicio, ILeitorDaTesouraria, ILeitorDoPainelDeContratos
    {
        public List<string> Buscas { get; } = [];

        Task<Resultado<NumerosDoInicio>> ILeitorDosNumerosDoInicio.ObterAsync(CancellationToken cancelamento)
        {
            Buscas.Add("inicio");
            return Task.FromResult(Resultado<NumerosDoInicio>.Ok(
                new(new DateOnly(2026, 12, 3), new ResumoCompras(7m, false, "Nenhum atraso"))));
        }

        Task<Resultado<DadosDaTesouraria>> ILeitorDaTesouraria.ObterAsync(CancellationToken cancelamento)
        {
            Buscas.Add("tesouraria");
            return Task.FromResult(Resultado<DadosDaTesouraria>.Erro(TipoDeFalha.Servidor, "tesouraria fora"));
        }

        Task<Resultado<DadosDeContratos>> ILeitorDoPainelDeContratos.ObterAsync(CancellationToken cancelamento)
        {
            Buscas.Add("contratos");
            return Task.FromResult(Resultado<DadosDeContratos>.Erro(TipoDeFalha.Servidor, "contratos fora"));
        }
    }
}
