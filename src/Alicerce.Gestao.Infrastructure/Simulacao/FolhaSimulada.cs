using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>Folha inventada, sem relação com a empresa (docs/adr/0005).</summary>
public sealed class FolhaSimulada(SessaoAtual sessao, TimeProvider relogio) : ILeitorDaFolha
{
    private static readonly (string Nome, string Local)[] Centros =
    [
        ("Escritório Central", Categorias.LocalEscritorio), ("Matriz", Categorias.LocalEscritorio),
        ("Equipamentos", Categorias.LocalEquipamentos), ("Manutenção de Obras", Categorias.LocalManutencao),
        ("Obra Modelo Norte", Categorias.LocalObra), ("Obra Modelo Sul", Categorias.LocalObra),
        ("Areninha Exemplo", Categorias.LocalObra),
    ];

    public Task<Resultado<DadosDaFolha>> ObterAsync(CancellationToken cancelamento) =>
        sessao.Responder(Telas.Folha, () => Gerar(FusoDaEmpresa.Hoje(relogio)), cancelamento);

    private static DadosDaFolha Gerar(DateOnly hoje)
    {
        var sorteio = new Sorteio(11);
        var lancamentos = new List<LancamentoDaFolha>();
        var porCentro = new List<ValorPorCentro>();
        var medido = new List<MedidoMensal>();
        var inicio = new DateOnly(2025, 1, 1);
        for (var mes = inicio; mes <= hoje; mes = mes.AddMonths(1))
        {
            foreach (var (centro, local) in Centros)
            {
                void Lancar(string categoria, decimal minimo, decimal maximo, string historico = "PAGAMENTO FICTICIO")
                {
                    var valor = sorteio.Entre(minimo, maximo);
                    lancamentos.Add(new(mes.AddDays(1), categoria, local, centro, "Fornecedor Fictício", valor, historico, "Informakon"));
                    if (Categorias.Folha.Contains(categoria))
                    {
                        porCentro.Add(new(mes, centro, categoria, valor));
                    }
                }

                switch (local)
                {
                    case Categorias.LocalEscritorio:
                        Lancar(Categorias.SalarioDoEscritorio, 60_000, 90_000);
                        Lancar(Categorias.DespesaDoEscritorio, 9_000, 20_000);
                        Lancar(Categorias.Inss, 40_000, 80_000);
                        Lancar(Categorias.Fgts, 8_000, 14_000);
                        Lancar(Categorias.Beneficios, 3_000, 6_000);
                        break;
                    case Categorias.LocalEquipamentos:
                        Lancar(Categorias.Equipamentos, 20_000, 50_000);
                        Lancar(Categorias.SalarioDeObra, 9_000, 12_000);
                        break;
                    default:
                        Lancar(Categorias.SalarioDeObra, 70_000, 140_000);
                        Lancar(Categorias.Terceirizado, 8_000, 20_000);
                        Lancar(Categorias.Inss, 15_000, 30_000);
                        Lancar(Categorias.Fgts, 5_000, 9_000);
                        Lancar(Categorias.Rescisao, 1_000, 15_000);
                        break;
                }

                if (mes.Month >= 11)
                {
                    Lancar(Categorias.DecimoEFerias, 20_000, 45_000, "13 SALARIO 2A PARCELA");
                }

                if (mes.Month == 6)
                {
                    Lancar(Categorias.DecimoEFerias, 20_000, 30_000, "PRIMEIRA PARCELA 13 SALARIO");
                }

                if (mes.Month == 12 && local == Categorias.LocalObra)
                {
                    Lancar(Categorias.Plr, 30_000, 40_000);
                }

                if (centro == "Matriz")
                {
                    Lancar(Categorias.Parcelamento, 10_000, 12_000);
                    Lancar(Categorias.ProcessoTrabalhista, 1_000, 9_000);
                    Lancar(Categorias.DepositoRecursal, 1_000, 5_000);
                    Lancar(Categorias.Retirada, 20_000, 30_000);
                }
            }

            medido.Add(new(mes, "Consórcio Fictício", sorteio.Entre(900_000, 1_600_000)));
            medido.Add(new(mes, "Areninha Exemplo", sorteio.Entre(90_000, 200_000)));
        }

        // O recebido não é lançamento de despesa: só entra no agregado mensal.
        var mensal = lancamentos
            .GroupBy(l => (Mes: new DateOnly(l.Data.Year, l.Data.Month, 1), l.Categoria, l.Local))
            .Select(g => new ValorMensal(g.Key.Mes, g.Key.Categoria, g.Key.Local, g.Sum(l => l.Valor)))
            .Concat(medido.GroupBy(m => m.Mes)
                .Select(g => new ValorMensal(g.Key, Categorias.Recebido, Categorias.LocalEscritorio, Math.Round(g.Sum(m => m.Valor) * 1.4m, 2))))
            .ToList();

        return new DadosDaFolha(
            hoje, mensal, porCentro,
            [new("Consórcio Fictício", "Obra Modelo Norte"), new("Consórcio Fictício", "Obra Modelo Sul")],
            medido,
            [
                new(new(hoje.Year, 11, 1), Categorias.DecimoEFerias, 40_000, new(hoje.Year, 11, 30)),
                new(new(hoje.Year, 12, 1), Categorias.DecimoEFerias, 55_000, new(hoje.Year, 12, 20)),
                new(new(hoje.Year, 10, 1), Categorias.Inss, 18_500.55m, new(hoje.Year, 10, 20)),
            ],
            lancamentos, ["Centro Fictício Desconsiderado"],
            new Dictionary<int, DecimoTerceiroPago> { [hoje.Year - 1] = new(210_000, 260_000) });
    }
}
