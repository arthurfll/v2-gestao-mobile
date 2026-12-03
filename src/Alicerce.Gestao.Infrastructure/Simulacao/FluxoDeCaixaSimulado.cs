using System.Globalization;
using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Financeiro;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Financeiro.FluxoDeCaixa;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>Fluxo de caixa inventado, sem relação com a empresa (docs/adr/0005).</summary>
public sealed class FluxoDeCaixaSimulado(SessaoAtual sessao, TimeProvider relogio) : ILeitorDoFluxoDeCaixa
{
    private static readonly string[] Obras =
        ["Obra Modelo Norte", "Obra Modelo Sul", "Areninha Exemplo", "Matriz", "Escritório Central", "Equipamentos"];

    private static readonly (string Chave, string Nome, string Tipo, string Grupo, string Subgrupo)[] Pagos =
    [
        ("11111111", "PEDREIRA FICTICIA LTDA", "pj", "Materiais de Construção", "Materiais básicos"),
        ("22222222", "ASFALTO EXEMPLO S.A.", "pj", "Materiais de Construção", "Material Betuminoso"),
        ("33333333", "POSTO MODELO", "pj", "Equipamentos", "Combustiveis e lubrificantes"),
        ("44444444", "LOCADORA INVENTADA", "pj", "Equipamentos", "Locações e aluguéis"),
        ("55555555", "CIMENTO DE TESTE LTDA", "pj", "Materiais de Construção", "Materiais básicos"),
        ("66666666666", "PRESTADOR EXEMPLO", "pf", "Despesas Gerais", "Serviços"),
        ("N:FOLHA DE PAGAMENTO FICTICIA", "FOLHA DE PAGAMENTO FICTICIA", "folha", "Pessoal", "Salários"),
        ("77777777", "RECEITA FICTICIA", "imposto", "Tributos", "Impostos"),
        ("88888888", "BANCO FICTICIO", "banco", "Financiamentos", "Parcelas"),
        ("99999999999", "SOCIO INVENTADO", "socios", "Despesas Gerais", "Retirada"),
        ("12121212", "REVENDA DE MAQUINAS TESTE", "pj", "Imobilizado", "Veículos e máquinas"),
        ("13131313", "PAPELARIA SINTETICA", "cupom", "Despesas Gerais", "Material de escritório"),
    ];

    private static readonly string[] Clientes = ["Prefeitura Fictícia", "Secretaria de Exemplo", "Cliente Modelo"];

    public Task<Resultado<DadosDoFluxo>> ObterAsync(CancellationToken cancelamento) =>
        sessao.Responder(Telas.FluxoCaixa, () => Gerar(FusoDaEmpresa.Hoje(relogio)), cancelamento);

    private static DadosDoFluxo Gerar(DateOnly hoje)
    {
        var sorteio = new Sorteio(41);
        // O sorteio arredonda em centavos e pode devolver o próprio máximo, que aqui é exclusivo.
        int Inteiro(int maximo) => Math.Min((int)sorteio.Entre(0, maximo), maximo - 1);
        var saidas = new List<Saida>();
        var entradas = new List<Entrada>();
        var numero = 5000;
        for (var mes = ModeloDoFluxo.Inicio; mes <= hoje; mes = mes.AddMonths(1))
        {
            var dias = mes.Year == hoje.Year && mes.Month == hoje.Month ? hoje.Day : DateTime.DaysInMonth(mes.Year, mes.Month);
            var escala = (decimal)dias / DateTime.DaysInMonth(mes.Year, mes.Month);
            DateOnly Dia() => mes.AddDays(Inteiro(dias));
            string Erp() => Inteiro(3) == 0 ? ErpsDoFluxo.G90 : ErpsDoFluxo.Informakon;
            for (var i = 0; i < Math.Max(4, (int)(55 * escala)); i++)
            {
                var p = Pagos[Inteiro(Pagos.Length)];
                numero++;
                saidas.Add(new(
                    Dia(), sorteio.Entre(300, i % 19 == 0 ? 160_000 : 26_000), p.Chave, Obras[Inteiro(Obras.Length)], p.Grupo,
                    p.Subgrupo, Erp(), p.Tipo, numero.ToString(CultureInfo.InvariantCulture),
                    $"PAGAMENTO FICTICIO Nº {numero.ToString(CultureInfo.InvariantCulture)}"));
            }

            for (var i = 0; i < Math.Max(2, (int)(9 * escala)); i++)
            {
                entradas.Add(new(
                    Dia(), sorteio.Entre(30_000, 190_000), TiposDeEntrada.Obra, "Receitas", Obras[Inteiro(3)], Erp(),
                    "MEDICAO FICTICIA", Clientes[Inteiro(Clientes.Length)]));
            }

            entradas.Add(new(Dia(), sorteio.Entre(500, 18_000), TiposDeEntrada.Outra, "Outras", "Matriz", Erp(), "RECEITA DIVERSA", string.Empty));
            if (mes.Month % 3 == 0)
            {
                entradas.Add(new(
                    Dia(), sorteio.Entre(150_000, 480_000), TiposDeEntrada.Emprestimo, "Emprestimos Bancarios", "Matriz",
                    ErpsDoFluxo.G90, "CAPITAL DE GIRO FICTICIO", "BANCO FICTICIO"));
            }
        }

        var beneficiarios = Pagos.ToDictionary(
            p => p.Chave,
            p => new Beneficiario(
                p.Nome, p.Chave == "11111111" ? ["PEDREIRA FICTICIA FILIAL", "PEDREIRA FICTICIA LTDA"] : [],
                p.Chave == "11111111" ? 84_000 : 0, p.Chave == "11111111" ? 12_000 : 0),
            StringComparer.Ordinal);
        return new(hoje, saidas, entradas, beneficiarios, ["Centro Fictício Desconsiderado"]);
    }
}
