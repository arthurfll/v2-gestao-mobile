using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Estoques;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Estoques;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>Estoque em memória, com obras inventadas e as recusas de backend/app/rotas/estoque.py.</summary>
public sealed class EstoqueSimulado : ILeitorDeEstoque, IGravadorDeEstoque
{
    private static readonly (int Id, string Obra, string Contrato)[] Obras =
    [
        (1, "Obra Modelo Norte", "Consórcio Fictício"), (2, "Obra Modelo Sul", "Consórcio Fictício"),
        (3, "Areninha Exemplo", "Contrato Exemplo"),
    ];

    private readonly SessaoAtual _sessao;
    private readonly TimeProvider _relogio;
    private readonly Dictionary<(int Obra, DateOnly Mes), (decimal Valor, string? Observacao)> _lancados = [];
    private readonly Dictionary<DateOnly, (string Usuario, DateTimeOffset Quando)> _autoria = [];

    public EstoqueSimulado(SessaoAtual sessao, TimeProvider relogio)
    {
        (_sessao, _relogio) = (sessao, relogio);
        var anterior = MesAtual().AddMonths(-1);
        _lancados[(1, anterior)] = (182_300.40m, null);
        _lancados[(2, anterior)] = (64_000m, "cimento e aço");
        _autoria[anterior] = ("Financeiro Fictício", relogio.GetUtcNow().AddDays(-30));
    }

    public Task<Resultado<MesDeEstoque>> ObterAsync(DateOnly mes, CancellationToken cancelamento) =>
        _sessao.Responder(Telas.Saldo, () => Ler(mes), cancelamento);

    public Task<Resultado<ResultadoDoEstoque>> SalvarAsync(GravacaoDeEstoque gravacao, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        return Task.FromResult(Salvar(gravacao));
    }

    private DateOnly MesAtual()
    {
        var hoje = FusoDaEmpresa.Hoje(_relogio);
        return new(hoje.Year, hoje.Month, 1);
    }

    private MesDeEstoque Ler(DateOnly mes)
    {
        var obras = Obras.Select(o =>
        {
            var tem = _lancados.TryGetValue((o.Id, mes), out var atual);
            DateOnly? antes = _lancados.Keys.Where(k => k.Obra == o.Id && k.Mes < mes).Select(k => (DateOnly?)k.Mes).Max();
            return new ObraNoEstoque(
                o.Id, o.Obra, o.Contrato, true, tem ? atual.Valor : null, tem ? atual.Observacao : null,
                antes is { } a ? _lancados[(o.Id, a)].Valor : null, antes);
        }).ToList();
        var quem = _autoria.TryGetValue(mes, out var autoria);
        return new(
            mes, obras, obras.Any(o => o.Valor is not null), quem ? autoria.Usuario : null, quem ? autoria.Quando : null,
            [.. _lancados.Keys.Select(k => k.Mes).Distinct().OrderDescending().Take(18)],
            _sessao.Usuario!.Pode(Telas.Saldo, NivelAcesso.Lancar));
    }

    private Resultado<ResultadoDoEstoque> Salvar(GravacaoDeEstoque gravacao)
    {
        if (_sessao.Recusa(Telas.Saldo, NivelAcesso.Lancar) is { } falha)
        {
            return Resultado<ResultadoDoEstoque>.Erro(falha);
        }

        if (gravacao.Mes > MesAtual())
        {
            return Resultado<ResultadoDoEstoque>.Erro(TipoDeFalha.DadosInvalidos, "Não dá para lançar estoque de mês futuro.");
        }

        if (gravacao.Linhas.Select(l => l.ObraId).Distinct().Count() != gravacao.Linhas.Count)
        {
            return Resultado<ResultadoDoEstoque>.Erro(TipoDeFalha.DadosInvalidos, "Lote com obras repetidas.");
        }

        // O lote inteiro é validado antes da primeira escrita.
        if (gravacao.Linhas.Any(l => Obras.All(o => o.Id != l.ObraId)))
        {
            return Resultado<ResultadoDoEstoque>.Erro(TipoDeFalha.Servidor, "Obra não encontrada.");
        }

        if (gravacao.Linhas.Any(l => l.Valor is < 0 or > 1_000_000_000_000m))
        {
            return Resultado<ResultadoDoEstoque>.Erro(TipoDeFalha.DadosInvalidos, "Valor de estoque fora do intervalo.");
        }

        var (novas, alteradas) = (0, 0);
        foreach (var linha in gravacao.Linhas)
        {
            var observacao = string.IsNullOrWhiteSpace(linha.Observacao) ? null : linha.Observacao.Trim();
            var novo = (Math.Round(linha.Valor, 2, MidpointRounding.AwayFromZero), observacao);
            if (!_lancados.TryGetValue((linha.ObraId, gravacao.Mes), out var atual))
            {
                novas++;
            }
            else if (atual != novo)
            {
                alteradas++;
            }

            _lancados[(linha.ObraId, gravacao.Mes)] = novo;
        }

        if (novas + alteradas > 0)
        {
            _autoria[gravacao.Mes] = (_sessao.Usuario!.Nome, _relogio.GetUtcNow());
        }

        return Resultado<ResultadoDoEstoque>.Ok(new(novas, alteradas));
    }
}
