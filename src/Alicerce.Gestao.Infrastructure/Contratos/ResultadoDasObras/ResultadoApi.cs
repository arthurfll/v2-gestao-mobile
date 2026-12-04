using System.Globalization;
using System.Text.Json;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;
using Alicerce.Gestao.Infrastructure.Api;

namespace Alicerce.Gestao.Infrastructure.Contratos.ResultadoDasObras;

public sealed class ResultadoApi(ClienteApi api) : ILeitorDoResultado
{
    public Task<Resultado<DadosDoResultado>> ObterAsync(CancellationToken cancelamento) =>
        api.LerAsync("/api/resultado", JsonDoResultado.Default.ResultadoDto, Mapear, cancelamento);

    internal static DadosDoResultado Mapear(ResultadoDto d) => new(
        DataDaApi.Dia(d.Hoje),
        d.Restrito,
        [.. d.Contratos.Select(Contrato)],
        [.. d.Centros.Select(c => Centro(c.Key, c.Value))],
        [.. d.Medicoes.Select(Medicao)],
        [.. d.Economico.Select(Economico)],
        [.. d.Pagos.Select(Pago)],
        [.. d.Recebidos.Select(r => new LinhaPosicional(r, 3))
            .Select(l => new RecebidoNoMes(l.Inteiro(0), l.Mes(1), l.Valor(2)))],
        [.. d.APagar.Select(a => APagar(a.Key, a.Value))],
        [.. d.Fornecedores.Select(f => new LinhaPosicional(f, 5))
            .Select(l => new CompraDeFornecedor(l.Inteiro(0), l.Mes(1), l.Texto(2), l.Texto(3), l.Valor(4)))],
        d.CentrosExcluidos,
        [.. (d.Eventos ?? []).Select(Evento)],
        d.LiquidosRecebidos?.Select(Liquido).ToList(),
        d.Conciliacao?.Select(Conciliacao).ToList(),
        [.. (d.Estoque ?? []).Select(Estoque)]);

    // [id, nome, situação, nº, contratante, valor, aditivo, assinatura, fatura própria, aparece por padrão]
    private static ContratoNoResultado Contrato(JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 10);
        return new(l.Inteiro(0), l.Texto(1), l.Texto(2), l.TextoOpcional(4), l.Valor(5), l.Valor(6), l.Marca(8), l.Marca(9));
    }

    // sk → [nome, ADM|EQUIP|OBRA, contrato]
    private static CentroDoResultado Centro(string sk, JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 3);
        var tipo = l.Texto(1) switch
        {
            "OBRA" => TipoDeCentro.Obra,
            "ADM" => TipoDeCentro.Administracao,
            "EQUIP" => TipoDeCentro.Equipamentos,
            _ => throw new FormatException("Tipo de centro desconhecido."),
        };
        return new(Numero(sk), l.Texto(0), tipo, l.InteiroOpcional(2));
    }

    // [contrato, id, BM, M|R, competência, valor, status, recebido líq., último receb., líquido, retido,
    //  retido pela regra, a receber]
    private static MedicaoNoResultado Medicao(JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 13);
        var reajuste = l.Texto(3) switch
        {
            "M" => false,
            "R" => true,
            _ => throw new FormatException("Tipo de medição desconhecido."),
        };
        return new(
            l.Inteiro(0), l.Inteiro(1), l.InteiroOpcional(2), reajuste, l.Mes(4), l.Valor(5), l.Texto(6), l.Valor(7),
            DataDaApi.DiaOpcional(l.TextoOpcional(8)), l.Valor(9), l.ValorOpcional(10), l.Marca(11), l.ValorOpcional(12));
    }

    // [sk, mês, grupo, categoria, tipo de gasto, do grupo, retirada, valor, imposto da nota]
    private static LancamentoEconomico Economico(JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 9);
        return new(
            l.Inteiro(0), l.Mes(1), l.Texto(2), l.Texto(3), l.Texto(4), l.Marca(5), l.Marca(6), l.Valor(7), l.Marca(8));
    }

    // [sk, mês, grupo, categoria, retirada, valor, subtipo]
    private static LancamentoPago Pago(JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 7);
        return new(l.Inteiro(0), l.Mes(1), l.Texto(2), l.Texto(3), l.Marca(4), l.Valor(5), l.Texto(6));
    }

    private static APagarNoCentro APagar(string sk, JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 2);
        return new(Numero(sk), l.Valor(0), l.Valor(1));
    }

    // [sk, mês, Medicao_Id, tipo, valor, base, regra, líquido, status]
    private static EventoDeRecebimento Evento(JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 9);
        return new(l.Inteiro(0), l.Mes(1), l.TextoOpcional(3), l.TextoOpcional(6), l.Texto(8) == "bloqueado");
    }

    private static LiquidoRecebido Liquido(JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 4);
        return new(l.Inteiro(0), l.Mes(1), l.TextoOpcional(2), l.Valor(3));
    }

    // [sk, mês, líquido, caixa, diferença, bloqueado, motivos]
    private static ConciliacaoDoCentro Conciliacao(JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 7);
        return new(l.Inteiro(0), l.Mes(1), l.Marca(5), l.Textos(6));
    }

    // [Obra_Id, Contrato_Id, valor, competência]
    private static EstoqueNoResultado Estoque(JsonElement linha)
    {
        var l = new LinhaPosicional(linha, 4);
        return new(l.Inteiro(0), l.Inteiro(1), l.Valor(2), DataDaApi.MesOpcional(l.TextoOpcional(3)));
    }

    private static int Numero(string chave) => int.Parse(chave, CultureInfo.InvariantCulture);
}
