using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Contratos;

public sealed class ResultadoSimulado(SessaoAtual sessao, TimeProvider relogio) : ILeitorDoResultado
{
    public Task<Resultado<DadosDoResultado>> ObterAsync(CancellationToken cancelamento) => sessao.Responder(
        Telas.Resultado,
        () => ResultadoInventado.Gerar(FusoDaEmpresa.Hoje(relogio), sessao.Usuario!.Escopo),
        cancelamento);
}
