using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Infrastructure.Financeiro;
using Alicerce.Gestao.Infrastructure.Simulacao;

namespace Alicerce.Gestao.Infrastructure.Tests;

public class TesourariaSimuladaTests
{
    [Theory]
    [InlineData("financeiro@exemplo.com", null)]
    [InlineData("obras@exemplo.com", TipoDeFalha.SemPermissao)]
    public async Task Recusa_como_o_servidor(string email, TipoDeFalha? falha)
    {
        var sessao = new SessaoAtual(new CacheDeConsultas());
        sessao.Definir(ContasSimuladas.Todas.Single(c => c.Usuario.Email == email).Usuario);

        var resposta = await new TesourariaSimulada(sessao, TimeProvider.System).ObterAsync(CancellationToken.None);

        Assert.Equal(falha, resposta.Falha?.Tipo);
    }

    [Fact]
    public async Task Leitura_pela_API_ainda_nao_existe()
    {
        var resposta = await new TesourariaNaoIntegrada().ObterAsync(CancellationToken.None);

        Assert.False(resposta.Sucesso);
    }
}
