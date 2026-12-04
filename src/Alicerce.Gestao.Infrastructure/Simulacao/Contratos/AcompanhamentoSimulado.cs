using System.Globalization;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Contratos;

/// <summary>Acompanhamento derivado da mesma carteira inventada, com as recusas das rotas.</summary>
public sealed class AcompanhamentoSimulado(SessaoAtual sessao, TimeProvider relogio)
    : ILeitorDoAcompanhamento, ILeitorDeDocumentosDaMedicao, ILeitorDaAtualizacaoDoErp, IPedidoDeAtualizacaoDoErp
{
    private const string Robo = "Robô SOP";
    private PedidoDeAtualizacao? _pedido;

    public Task<Resultado<DadosDoAcompanhamento>> ObterAsync(CancellationToken cancelamento) =>
        sessao.Responder(Telas.AReceber, Gerar, cancelamento);

    public Task<Resultado<IReadOnlyList<NotaFiscalDaMedicao>>> NotasAsync(int medicao, CancellationToken cancelamento) =>
        Documentos(() => Notas(Carteira(), medicao), cancelamento);

    public Task<Resultado<IReadOnlyList<RecebimentoNoErp>>> RecebimentosAsync(int medicao, CancellationToken cancelamento) =>
        Documentos(() => Recebimentos(medicao), cancelamento);

    /// <summary>Cada consulta anda um passo, como o servidor que lê o ERP em um ou dois minutos.</summary>
    public Task<Resultado<EstadoDaAtualizacao>> ObterEstadoAsync(CancellationToken cancelamento) =>
        sessao.Responder(Telas.AReceber, () =>
        {
            var estado = Estado();
            _pedido = _pedido?.Situacao switch
            {
                SituacaoDoPedido.Pedida => _pedido with { Situacao = SituacaoDoPedido.Rodando },
                SituacaoDoPedido.Rodando => _pedido with { Situacao = SituacaoDoPedido.Ok, ConcluidoEm = relogio.GetUtcNow() },
                _ => _pedido,
            };
            return estado;
        }, cancelamento);

    public Task<Resultado<EstadoDaAtualizacao>> PedirAsync(CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        if (sessao.Recusa(Telas.AReceber) is { } falha)
        {
            return Task.FromResult(Resultado<EstadoDaAtualizacao>.Erro(falha));
        }

        if (!sessao.Usuario!.Administrador)
        {
            return Task.FromResult(Resultado<EstadoDaAtualizacao>.Erro(
                TipoDeFalha.SemPermissao, "Só o administrador pode pedir a atualização."));
        }

        // Já há um na fila: não duplica.
        if (_pedido?.EmAndamento != true)
        {
            _pedido = new(SituacaoDoPedido.Pedida, relogio.GetUtcNow(), null, null, sessao.Usuario.Nome);
        }

        return Task.FromResult(Resultado<EstadoDaAtualizacao>.Ok(Estado()));
    }

    private EstadoDaAtualizacao Estado() =>
        new(_pedido?.ConcluidoEm ?? relogio.GetUtcNow().AddHours(-5), sessao.Usuario!.Administrador, _pedido);

    // As rotas das notas e dos recebimentos aceitam quem vê o a receber ou a obra.
    private Task<Resultado<T>> Documentos<T>(Func<T> dados, CancellationToken cancelamento) =>
        sessao.Responder(sessao.Usuario?.Pode(Telas.PorObra) == true ? Telas.PorObra : Telas.AReceber, dados, cancelamento);

    private DadosDeContratos Carteira() => CarteiraInventada.Gerar(FusoDaEmpresa.Hoje(relogio), sessao.Usuario!.Escopo);

    private IReadOnlyList<RecebimentoNoErp> Recebimentos(int medicao) =>
        [.. Carteira().Recebimentos.Where(r => r.Medicao == medicao).OrderBy(r => r.Data)
            .Select(r => new RecebimentoNoErp(r.Data, r.Valor, r.Fonte, r.Base, "T-1", "Recebimento fictício da medição"))];

    internal static IReadOnlyList<NotaFiscalDaMedicao> Notas(DadosDeContratos carteira, int id)
    {
        if (carteira.Medicoes.FirstOrDefault(m => m.Id == id) is not { Protocolada: true } m)
        {
            return [];
        }

        var valor = Math.Round(m.Bruto * 0.9m, 2);
        var liquido = Math.Round(valor * 0.935m, 2);
        return
        [
            new((id - 900).ToString(CultureInfo.InvariantCulture), "TEXTO", m.Competencia.AddDays(32), valor, liquido,
                Math.Max(0, liquido - (m.RecebidoErp ?? 0)), "NOTA FICTICIA REFERENTE A MEDICAO", "2026NE000123"),
        ];
    }

    private DadosDoAcompanhamento Gerar()
    {
        var hoje = FusoDaEmpresa.Hoje(relogio);
        var modelo = new ModeloDeContratos(Carteira());
        var receber = modelo.Medicoes.Where(m => m.Pendente > 0).Select(m => new MedicaoAReceber(
            m.Dados.Id, modelo.Contrato(m.Obra.Contrato)!.Nome, m.Obra.Nome, m.Dados.Bm, m.Dados.Tipo, m.Dados.Competencia,
            m.Dados.Bruto, m.Pendente, m.Dados.RecebidoErp ?? 0,
            m.Recebimentos.Count > 0 ? m.Recebimentos.Max(r => r.Data) : null,
            CarteiraInventada.IdDoStatus(m.Dados.Status), m.Dados.Status, m.Dados.Protocolada, m.Dados.Processo, m.Dados.Protocolo,
            m.Dados.Unidade, m.Dados.Situacao, m.Dados.Tramitou, m.Dados.Entrega, m.Obra.Orgao,
            new UltimaMudanca(
                hoje.AddDays(-(m.Dados.Id % 12)).ToDateTime(new TimeOnly(8, 40)), Robo, "Situação: Em andamento", m.Dados.Id % 7 == 0)))
            .ToList();
        var contratos = modelo.Contratos.Where(k => k.Medicoes.Any(m => !m.Reajuste)).Select(k =>
        {
            var dele = k.Medicoes.Where(m => !m.Reajuste).ToList();
            return new ContratoAReceber(
                k.Id, k.Nome, k.Dados.Valor is { } v ? v + (k.Dados.Aditivo ?? 0) : null,
                dele.Sum(m => m.Dados.Bruto), dele.Sum(m => m.Liquido), dele.Sum(m => m.Recebido));
        }).ToList();
        var inicio = new DateOnly(hoje.Year - 1, hoje.Month, 1);
        var mensal = modelo.Medicoes.Where(m => !m.Reajuste && m.Dados.Competencia >= inicio)
            .GroupBy(m => new DateOnly(m.Dados.Competencia.Year, m.Dados.Competencia.Month, 1))
            .OrderBy(g => g.Key)
            .Select(g => new MesAcompanhado(g.Key, g.Sum(m => m.Liquido), g.Sum(m => m.Recebido)))
            .ToList();
        var recebimentos = modelo.Medicoes.SelectMany(m => m.Recebimentos.Select(r =>
                new RecebimentoRecente(r.Data, r.Valor, r.Fonte, r.Base, m.Dados.Id, m.Obra.Nome, m.Dados.Bm, m.Dados.Tipo)))
            .OrderByDescending(r => r.Data).ThenByDescending(r => r.Valor).Take(12).ToList();
        var eventos = receber.Take(18).Select((r, i) => new EventoDeMedicao(
            hoje.AddDays(-(i / 3)).ToDateTime(new TimeOnly(9, 50 - i)), r.Id, r.Obra, r.Bm, r.Tipo,
            i % 4 == 3 ? "Financeiro Fictício" : Robo, Mudancas(i))).ToList();
        var pagos = modelo.Medicoes.Where(m => m.Reajuste && m.Pendente == 0).Select(m => new ReajustePago(
            m.Dados.Id, modelo.Contrato(m.Obra.Contrato)!.Nome, m.Obra.Nome, m.Dados.Bm, m.Dados.Competencia, m.Liquido,
            m.Dados.Protocolo, null)).ToList();
        return new(
            hoje, receber, contratos, mensal, recebimentos, relogio.GetUtcNow().AddHours(-5), eventos,
            hoje.ToDateTime(new TimeOnly(7, 15)), pagos.Count, pagos);
    }

    private static IReadOnlyList<Mudanca> Mudancas(int i) => (i % 3) switch
    {
        0 => [new("processo", "Tramitou em data fictícia"), new("processo", "Situação: Em andamento")],
        1 => [new("status", "Status: Em elaboração → Aguardando Protocolo")],
        _ => [new("valor", "Valor: R$ 1.000,00 → R$ 1.200,00")],
    };
}
