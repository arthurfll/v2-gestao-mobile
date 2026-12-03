using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.Tesouraria;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>Tesouraria inventada, sem relação com a empresa (docs/adr/0005).</summary>
public sealed class TesourariaSimulada(SessaoAtual sessao, TimeProvider relogio) : ILeitorDaTesouraria
{
    private static readonly string[] Obras =
        ["Consorcio Fictício Norte", "Pavimentação da Rodovia em Vila Exemplo", "Areninha Exemplo (CEASA)", "Obra Modelo Sul"];

    private static readonly string[] Grupos =
    [
        "Insumos e materiais", "Serviços e subempreiteiros", "Folha e pró-labore", "Impostos", "Equipamentos",
        "Combustível", "Dívida bancária", "Demais",
    ];

    public Task<Resultado<DadosDaTesouraria>> ObterAsync(CancellationToken cancelamento) =>
        sessao.Responder(Telas.Tesouraria, () => Gerar(FusoDaEmpresa.Hoje(relogio), relogio.GetUtcNow()), cancelamento);

    private static DadosDaTesouraria Gerar(DateOnly hoje, DateTimeOffset agora)
    {
        var sorteio = new Sorteio(23);
        var mesAtual = new DateOnly(hoje.Year, hoje.Month, 1);
        var saldoDe = hoje.AddDays(-1);
        ContaNaTesouraria Conta(string banco, string descricao, decimal limite, decimal uso, decimal bloqueado = 0) => new(
            "Empresa Fictícia", banco, descricao, limite, uso, sorteio.Entre(40_000, 260_000), bloqueado,
            sorteio.Entre(20_000, 180_000), saldoDe);
        ContaNaTesouraria[] contas =
        [
            Conta("Banco Alfa", "Conta movimento", 900_000, 780_000),
            Conta("Banco Beta", "Conta garantida", 600_000, 600_000, 120_000),
            Conta("Banco Gama", "Cheque especial", 400_000, 110_000),
            Conta("Banco Delta", "Conta salário", 0, 0),
        ];

        // Meses fechados, do mais antigo ao anterior ao atual.
        var fechados = Enumerable.Range(1, 12).Select(i => mesAtual.AddMonths(i - 13)).ToList();
        var saidas = fechados.Select(m =>
        {
            var total = sorteio.Entre(3_800_000, 6_200_000);
            return new SaidaDoMes(m, total, sorteio.Entre(300_000, 600_000));
        }).ToList();
        var medido = fechados.TakeWhile(m => m < mesAtual.AddMonths(-1))
            .Select(m => new MedidoNoMes(m, sorteio.Entre(4_000_000, 6_500_000), 9)).ToList();
        var gastoDasObras = Obras.SelectMany(o => fechados.Select(m => new ValorDaObraNoMes(o, m, sorteio.Entre(180_000, 700_000)))).ToList();
        var medidoDasObras = Obras.SelectMany(o => medido.Select(m => new ValorDaObraNoMes(o, m.Mes, sorteio.Entre(250_000, 900_000)))).ToList();

        var titulos = new List<TituloAPagar>();
        for (var i = 0; i < 220; i++)
        {
            var dias = (int)sorteio.Entre(-150, 90);
            var divida = i % 11 == 0;
            var obra = i % Obras.Length;
            titulos.Add(new(
                hoje.AddDays(dias), $"Fornecedor Fictício {i % 23 + 1:00}", sorteio.Entre(1_500, 140_000),
                divida ? "Emprestimos Bancarios" : "Material de obra", $"Centro Fictício {obra + 1}",
                i % 5 == 0 ? "G90" : "Informakon", "PAGAMENTO FICTICIO", divida));
        }

        var semanas = Enumerable.Range(0, ProjecaoDeCaixa.Semanas).Select(w =>
        {
            var daSemana = titulos.Where(t => t.Data >= hoje && (t.Data.DayNumber - hoje.DayNumber) / 7 == w).Sum(t => t.Valor);
            var fixo = Math.Round(daSemana * 0.3m, 2);
            return new SemanaAPagar(daSemana - fixo, fixo);
        }).ToList();
        var totalLancado = semanas.Sum(s => s.Adiavel + s.NaoAdiavel);
        var grupos = Grupos.Select((g, i) => new GrupoDeDespesa(g, Math.Round(totalLancado * (8 - i) / 36, 2))).ToList();

        var vencidos = titulos.Where(t => t.Data < hoje)
            .GroupBy(t => (t.Erp, Idade: (hoje.DayNumber - t.Data.DayNumber) switch
            {
                <= 30 => "até 30 dias",
                <= 90 => "31 a 90 dias",
                _ => "mais de 90 dias",
            }))
            .Select(g => new Vencido(g.Key.Erp, g.Key.Idade, false, g.Sum(t => t.Valor)))
            .ToList();

        var receber = Enumerable.Range(0, 24).Select(i =>
        {
            var bruto = sorteio.Entre(80_000, 620_000);
            var reajuste = i % 6 == 5;
            return new ItemAReceber(
                Obras[i % Obras.Length], i % 7 == 0 ? null : $"{100 + (i % 4):000}/2025", Obras[i % Obras.Length], (i % 9) + 1,
                reajuste ? ItemAReceber.Reajuste : ItemAReceber.Medicao, i % 3 != 0, mesAtual.AddMonths(-1 - (i % 3)),
                bruto, Math.Round(bruto * 0.93m, 2));
        }).ToList();

        var realizado = Enumerable.Range(0, 7)
            .Select(i => new MesRealizado(mesAtual.AddMonths(i - 6), sorteio.Entre(3_500_000, 6_500_000), sorteio.Entre(3_800_000, 6_200_000)))
            .ToList();
        var passadas = Enumerable.Range(0, 8)
            .Select(i => new SemanaRealizada(hoje.AddDays(-56 + (7 * i)), sorteio.Entre(500_000, 1_600_000), sorteio.Entre(700_000, 1_500_000)))
            .ToList();

        return new(
            hoje, contas,
            [
                .. Obras.Select((o, i) => new EstoqueNaObra(
                    o, "Contrato Fictício", sorteio.Entre(40_000, 380_000), i == 3 ? mesAtual.AddMonths(-2) : mesAtual.AddMonths(-1))),
            ],
            receber, vencidos, semanas, grupos, realizado, passadas, titulos, saidas, medido,
            [new(18, 600_000), new(34, 2_100_000), new(47, 2_800_000), new(63, 1_900_000), new(82, 900_000), new(118, 500_000), new(165, 200_000)],
            gastoDasObras, medidoDasObras,
            Obras.Select((o, i) => (Centro: $"Centro Fictício {i + 1}", Obra: o)).ToDictionary(x => x.Centro, x => x.Obra),
            ["Centro Fictício Desconsiderado"], agora.AddHours(-5));
    }
}
