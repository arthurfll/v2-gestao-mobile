using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.Painel;
using Alicerce.Gestao.Domain.Inicio;

namespace Alicerce.Gestao.Application.Inicio;

/// <summary>
/// O Início não é uma rota só (frontend/src/paginas/Inicio.tsx): junta Tesouraria, painel de contratos e os
/// números do próprio Início, buscando apenas o que o perfil vê.
/// </summary>
public sealed class PainelInicialComposto(
    ILeitorDosNumerosDoInicio numeros, ILeitorDaTesouraria tesouraria, ILeitorDoPainelDeContratos contratos,
    SessaoAtual sessao, TimeProvider relogio) : ILeitorDoPainelInicial
{
    public async Task<Resultado<PainelInicial>> ObterAsync(CancellationToken cancelamento)
    {
        var usuario = sessao.Usuario;
        if (usuario is null)
        {
            return Resultado<PainelInicial>.Erro(TipoDeFalha.NaoAutenticado, "Não autenticado");
        }

        var veContratos = usuario.Pode(Telas.Carteira) || usuario.Pode(Telas.AReceber) || usuario.Pode(Telas.PorObra);
        var doInicio = usuario.Pode(Telas.Inicio) ? numeros.ObterAsync(cancelamento) : null;
        var daTesouraria = usuario.Pode(Telas.Tesouraria) ? tesouraria.ObterAsync(cancelamento) : null;
        var dosContratos = veContratos ? contratos.ObterAsync(cancelamento) : null;
        await Task.WhenAll(((Task?[])[doInicio, daTesouraria, dosContratos]).OfType<Task>());

        var inicio = doInicio is null ? null : await doInicio;
        return Resultado<PainelInicial>.Ok(new(
            inicio is { Sucesso: true } ? inicio.Valor.Hoje : FusoDaEmpresa.Hoje(relogio),
            daTesouraria is null ? null : Parte(await daTesouraria, ResumoFinanceiro.De),
            dosContratos is null
                ? null
                : Parte(await dosContratos, (DadosDeContratos d) => ResumoContratos.De(new ModeloDeContratos(d))),
            usuario.Pode(Telas.Compras) && inicio is not null ? Compras(inicio) : null));
    }

    private static ParteDoPainel<TResumo> Parte<TDados, TResumo>(Resultado<TDados> resposta, Func<TDados, TResumo> resumir)
        where TResumo : class => resposta.Sucesso
            ? ParteDoPainel<TResumo>.Com(resumir(resposta.Valor))
            : ParteDoPainel<TResumo>.ComFalha(resposta.Falha!.Mensagem);

    private static ParteDoPainel<ResumoCompras>? Compras(Resultado<NumerosDoInicio> inicio) =>
        !inicio.Sucesso ? ParteDoPainel<ResumoCompras>.ComFalha(inicio.Falha!.Mensagem)
        : inicio.Valor.Compras is { } compras ? ParteDoPainel<ResumoCompras>.Com(compras)
        : null;
}
