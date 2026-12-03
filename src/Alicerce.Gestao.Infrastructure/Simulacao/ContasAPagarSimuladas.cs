using System.Globalization;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro.ContasAPagar;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>Contas a pagar inventadas, sem relação com a empresa (docs/adr/0005).</summary>
public sealed class ContasAPagarSimuladas(SessaoAtual sessao, TimeProvider relogio) : ILeitorDasContasAPagar
{
    private static readonly string[] Obras =
        ["Obra Modelo Norte", "Obra Modelo Sul", "Areninha Exemplo", "Escritório Central", "Equipamentos"];

    private static readonly (string Grupo, string Subgrupo)[] Naturezas =
    [
        ("Materiais de Construção", "Materiais básicos"), ("Materiais de Construção", "Material Betuminoso"),
        ("Materiais de Construção", "Acessibilidade e Edificações"), ("Equipamentos", "Combustiveis e lubrificantes"),
        ("Equipamentos", "Locações e aluguéis"), ("Despesas Gerais", "Manutenção de Equipamentos"),
        ("Tributos", "Impostos"), ("Pessoal", "Salários"),
    ];

    private static readonly (string Nome, string Documento)[] Fornecedores =
    [
        ("PEDREIRA FICTICIA LTDA", "11111111000101"), ("ASFALTO EXEMPLO S.A.", "22222222000102"),
        ("POSTO MODELO", "33333333000103"), ("LOCADORA INVENTADA", "44444444000104"),
        ("CIMENTO DE TESTE LTDA", "55555555000105"), ("OFICINA IMAGINARIA", "66666666000106"),
        ("RECEITA FICTICIA", ""), ("PRESTADOR EXEMPLO", "00000000000"), ("ACOS DEMONSTRACAO", "77777777000107"),
        ("PAPELARIA SINTETICA", "88888888000108"), ("TRANSPORTES FANTASIA", "99999999000109"),
    ];

    public Task<Resultado<DadosDasContasAPagar>> ObterAsync(CancellationToken cancelamento) =>
        sessao.Responder(Telas.ContasPagar, () => Gerar(FusoDaEmpresa.Hoje(relogio)), cancelamento);

    private static DadosDasContasAPagar Gerar(DateOnly hoje)
    {
        var sorteio = new Sorteio(23);
        // O sorteio arredonda em centavos e pode devolver o próprio máximo, que aqui é exclusivo.
        int Inteiro(int minimo, int maximo) => Math.Min((int)Math.Floor(sorteio.Entre(minimo, maximo)), maximo - 1);
        var titulos = new List<Titulo>();
        for (var i = 0; i < 700; i++)
        {
            var (fornecedor, documento) = Fornecedores[Inteiro(0, Fornecedores.Length)];
            // A maioria vence nos próximos dois meses; uma parte está vencida, uma pequena há muito tempo.
            var vencimento = hoje.AddDays((i % 10) switch
            {
                0 => -Inteiro(91, 300),
                1 or 2 => -Inteiro(1, 90),
                3 => Inteiro(60, 200),
                _ => Inteiro(0, 60),
            });
            var erp = i % 3 == 0 ? Erps.G90 : Erps.Informakon;
            var numero = (1000 + i).ToString(CultureInfo.InvariantCulture);
            // Alguns documentos vêm rateados em várias linhas.
            var partes = i % 11 == 0 ? 3 : 1;
            for (var p = 0; p < partes; p++)
            {
                var (grupo, subgrupo) = Naturezas[Inteiro(0, Naturezas.Length)];
                titulos.Add(new(
                    vencimento, sorteio.Entre(80, i % 25 == 0 ? 180_000 : 14_000), fornecedor, Obras[Inteiro(0, Obras.Length)],
                    grupo, subgrupo, numero, $"{subgrupo.ToUpperInvariant()}: COMPRA FICTICIA Nº {numero}", erp, documento,
                    "1", partes > 1 ? $"{erp}:DOC-{numero}" : string.Empty));
            }
        }

        var credito = new CreditoNoCaixa("BANCO BRADESCO FICTICIO", hoje.AddMonths(-14), 1_500_000);
        void Contrato(string banco, string historico, decimal parcela, int aPagar, bool emprestimo, CreditoNoCaixa? entrou = null)
        {
            for (var i = -1; i < aPagar; i++)
            {
                titulos.Add(new(
                    hoje.AddMonths(i).AddDays(7), parcela, banco, "Escritório Central",
                    emprestimo ? GruposDeTitulo.Emprestimos : GruposDeTitulo.Financiamentos, "Parcelas",
                    (i + 2).ToString(CultureInfo.InvariantCulture), historico, Erps.G90, string.Empty, "1",
                    GrupoNoErp: GruposDeTitulo.Emprestimos, Credito: entrou));
            }
        }

        Contrato(credito.Fornecedor, "REF. CAPITAL DE GIRO FICTICIO R$ 1.500.000,00 EM 36 PARCELAS", 54_300, 22, true, credito);
        Contrato("ITAU FICTICIO", "REF. FINANCIAMENTO DE ESCAVADEIRA FICTICIA R$ 780.000,00 EM 48 PARC", 22_900, 30, false);
        Contrato("BANCO SANTANDER FICTICIO", "REF. FINANCIAMENTO DE CAMINHAO FICTICIO R$ 420.000,00 EM 36 PARCELAS", 14_800, 9, false);
        Contrato("JOHN DEERE FICTICIO", "REF. MOTONIVELADORA FICTICIA", 31_000, 14, false);

        var pagas = new List<PagamentoDeDivida>();
        for (var i = 12; i >= 0; i--)
        {
            var mes = new DateOnly(hoje.Year, hoje.Month, 1).AddMonths(-i);
            pagas.Add(new(mes, credito.Fornecedor, GruposDeTitulo.Emprestimos, 54_300));
            pagas.Add(new(mes, "ITAU FICTICIO", GruposDeTitulo.Financiamentos, sorteio.Entre(22_000, 90_000)));
        }

        return new(
            hoje,
            [.. titulos.OrderBy(t => t.Vencimento)],
            pagas, [credito],
            [
                new("ITAU FICTICIO", "Alicerce", 500_000, 320_000, hoje.AddDays(-1)),
                new("BANCO DO BRASIL FICTICIO", "V2", 300_000, 285_000, hoje.AddDays(-1)),
            ],
            new(640_000, 195_000, hoje.AddDays(-1)),
            21_400_000,
            [
                new("Consórcio Fictício", ["Obra Modelo Norte", "Obra Modelo Sul"], 1_850_000),
                new("Areninha Exemplo", ["Areninha Exemplo"], 95_000),
            ],
            ["Centro Fictício Desconsiderado"]);
    }
}
