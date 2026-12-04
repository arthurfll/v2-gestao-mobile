using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Lancamentos.Saldos;

public sealed class SaldoApi(ClienteApi api, TimeProvider relogio)
    : ILeitorDeSaldo, IGravadorDeSaldo, ICadastroDeContasBancarias
{
    private const string Rota = "/api/saldo";
    private const string RotaDasContas = "/api/saldo/contas";

    // O mesmo recorte que a web pede.
    private const string RotaDoHistorico = "/api/saldo/historico?dias=30";

    private static JsonDoSaldo Json => JsonDoSaldo.Default;

    public Task<Resultado<DiaDeSaldo>> ObterDiaAsync(DateOnly? data, CancellationToken cancelamento)
    {
        // A data é obrigatória na rota e a resposta não traz "hoje".
        var dia = data ?? FusoDaEmpresa.Hoje(relogio);
        return api.LerAsync($"{Rota}?data={DataDaApi.Escrever(dia)}", Json.DiaDeSaldoDto, Mapear, cancelamento);
    }

    public Task<Resultado<IReadOnlyList<EventoDeSaldo>>> ObterHistoricoAsync(CancellationToken cancelamento) =>
        api.LerAsync(
            RotaDoHistorico, Json.ListEventoDeSaldoDto,
            IReadOnlyList<EventoDeSaldo> (lista) => [.. lista.Select(e => new EventoDeSaldo(
                DataDaApi.Instante(e.Quando), e.Usuario, DataDaApi.Dia(e.Data), e.Conta, e.Campo, e.Antes, e.Depois))],
            cancelamento);

    public async Task<Resultado<ResultadoDaGravacao>> SalvarDiaAsync(GravacaoDoDia dia, CancellationToken cancelamento)
    {
        var corpo = new GravacaoDoDiaDto(
            DataDaApi.Escrever(dia.Data),
            [.. dia.Linhas.Select(l => new LinhaDeSaldoDto(
                l.ContaId, l.Valores.LimiteChequeEspecial, l.Valores.LimiteContaGarantida,
                l.Valores.UtilizadoChequeEspecial, l.Valores.UtilizadoContaGarantida, l.Valores.AplicadoBloqueado,
                l.Valores.AplicadoLivre, l.Valores.SaldoEmConta))],
            [.. dia.Ajustes.Select(a => new AjusteDto(a.Id, a.Descricao, a.Valor))]);
        var resposta = await api.EscreverAsync(
            HttpMethod.Put, Rota, corpo, Json.GravacaoDoDiaDto, Json.GravacaoFeitaDto, cancelamento);
        return resposta.Sucesso
            ? Resultado<ResultadoDaGravacao>.Ok(new(resposta.Valor.Novas, resposta.Valor.Alteradas))
            : Resultado<ResultadoDaGravacao>.Erro(resposta.Falha!);
    }

    public Task<Resultado<IReadOnlyList<ContaCadastrada>>> ListarAsync(CancellationToken cancelamento) =>
        api.LerAsync(
            RotaDasContas, Json.ListContaBancariaDto,
            IReadOnlyList<ContaCadastrada> (lista) => [.. lista.Select(c => new ContaCadastrada(
                c.ContaId, new DadosDaConta(c.Empresa, c.Banco, c.Descricao, c.Gerente, c.Ativa),
                DataDaApi.DiaOpcional(c.UltimoSaldo)))],
            cancelamento);

    public async Task<Resultado<ContaCadastrada>> CriarAsync(DadosDaConta dados, CancellationToken cancelamento)
    {
        var resposta = await api.EscreverAsync(
            HttpMethod.Post, RotaDasContas, Corpo(dados), Json.DadosDaContaDto, Json.ContaCriadaDto, cancelamento);
        return resposta.Sucesso
            ? await GravadaAsync(resposta.Valor.ContaId, dados, cancelamento)
            : Resultado<ContaCadastrada>.Erro(resposta.Falha!);
    }

    public async Task<Resultado<ContaCadastrada>> EditarAsync(int id, DadosDaConta dados, CancellationToken cancelamento)
    {
        var resposta = await api.EscreverAsync(
            HttpMethod.Put, $"{RotaDasContas}/{id}", Corpo(dados), Json.DadosDaContaDto, Json.ContaEditadaDto,
            cancelamento);
        return resposta.Sucesso
            ? await GravadaAsync(id, dados, cancelamento)
            : Resultado<ContaCadastrada>.Erro(resposta.Falha!);
    }

    private static DadosDaContaDto Corpo(DadosDaConta d) => new(d.Empresa, d.Banco, d.Descricao, d.Gerente, d.Ativa);

    // As rotas de escrita não devolvem a conta. Se a releitura falhar, a gravação já aconteceu: devolver erro
    // faria a pessoa repetir e receber "conta duplicada".
    private async Task<Resultado<ContaCadastrada>> GravadaAsync(int id, DadosDaConta dados, CancellationToken cancelamento)
    {
        var contas = await ListarAsync(cancelamento);
        var gravada = contas.Sucesso ? contas.Valor.FirstOrDefault(c => c.Id == id) : null;
        return Resultado<ContaCadastrada>.Ok(gravada ?? new ContaCadastrada(id, dados, null));
    }

    private DiaDeSaldo Mapear(DiaDeSaldoDto d) => new(
        DataDaApi.Dia(d.Data), d.Lancado, d.SalvoPor, DataDaApi.InstanteOpcional(d.SalvoEm),
        DataDaApi.DiaOpcional(d.DataAnterior),
        [.. d.Contas.Select(c => new ContaDoDia(
            c.ContaId, c.Empresa, c.Banco, c.Descricao, c.Gerente, Valores(c.Valores), Valores(c.Anterior)))],
        [.. d.Ajustes.Select(a => new AjusteDoDia(a.Id, a.Descricao, a.Valor))],
        [.. d.DiasLancados.Select(DataDaApi.Dia)],
        d.PodeEditar && !api.SomenteLeitura);

    // Nulo (não lançado) continua nulo: é diferente de zero.
    private static ValoresDeSaldo? Valores(ValoresDeSaldoDto? v) =>
        v is null ? null : new(v.Lce, v.Lcg, v.Uce, v.Ucg, v.Apb, v.Apl, v.Sc);
}
