using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Dados sintéticos: nomes, números e valores inventados.</summary>
internal sealed partial class CadastrosEmMemoria
{
    private void Semear()
    {
        DataMart.AddRange(
        [
            new(101, "Obra Modelo Norte", "AMBOS", "1001", "ALI.01.0001"),
            new(102, "Obra Modelo Sul", "NOVO", null, "ALI.01.0002"),
            new(103, "Areninha Exemplo", "ARENINHA", "AREN#12"),
            new(104, "Centro Livre Leste", "NOVO", null, "ALI.01.0004"),
            new(105, "Centro Livre Oeste", "ANTIGO", "1005"),
        ]);

        var fundacao = _relogio.GetUtcNow().AddDays(-200);
        ContratoGravado Novo(int id, int? num, string? oficial, string nome, string? contratante, decimal valor,
            SituacaoDoContrato situacao, int[] centros, params string[] cidades)
        {
            var k = new ContratoGravado(id, new(
                num, oficial, nome, contratante, id == 1 ? OrgaoDaObra.Rodovias : null, null, valor,
                new DateOnly(2025, id, 10), id == 1 ? 5.53m : null, true, id == 1 ? 16 : null, situacao, null));
            foreach (var sk in centros)
            {
                k.Centros[sk] = true;
            }

            foreach (var cidade in cidades)
            {
                k.Cidades[cidade] = true;
            }

            k.Historico.Add(new(fundacao, "Administração Fictícia", "contrato cadastrado"));
            Contratos.Add(k);
            return k;
        }

        var consorcio = Novo(1, 1, "009/2026", "Consórcio Fictício", "SOP", 12_500_000m, SituacaoDoContrato.Ativa, [101, 102],
            "Cidade Alfa", "Cidade Beta", "Cidade Gama", "Cidade Delta");
        consorcio.Aditivos.Add(new(1, 1, new DateOnly(2026, 3, 12), 1_200_000m, "acréscimo fictício"));
        consorcio.Aditivos.Add(new(2, 2, null, -150_000m, "supressão fictícia"));
        Novo(2, 2, null, "Contrato Exemplo", "Prefeitura Fictícia", 3_400_000m, SituacaoDoContrato.Ativa, [103], "Cidade Exemplo");
        Novo(3, null, null, "Contrato sem Vínculo", null, 800_000m, SituacaoDoContrato.Ativa, []);
        Novo(4, 4, "004/2024", "Contrato Encerrado", "DER", 950_000m, SituacaoDoContrato.Finalizada, [], "Cidade Beta");

        void NovaObra(int id, int contrato, string nome, string? codigo, OrgaoDaObra orgao, RegimeDeRetencao regime,
            decimal? pct, int[] centros, string? conferir = null) =>
            Obras.Add(new(id, new(contrato, nome, codigo, orgao, orgao != OrgaoDaObra.Outro, regime, pct, 5, 11, 1.2m, true, centros))
            {
                ConferirRobo = conferir,
            });

        NovaObra(1, 1, "Obra Modelo Norte", "OBR-NORTE", OrgaoDaObra.Rodovias, RegimeDeRetencao.PorServico, null, [101]);
        NovaObra(2, 1, "Obra Modelo Sul", "OBR-SUL", OrgaoDaObra.Edificacoes, RegimeDeRetencao.PercentualFixo, 10m, [102]);
        NovaObra(3, 2, "Areninha Exemplo", null, OrgaoDaObra.Outro, RegimeDeRetencao.Informado, null, [103]);
        NovaObra(4, 1, "Obra criada pelo robô", "ROBO-01", OrgaoDaObra.Edificacoes, RegimeDeRetencao.PercentualFixo, 12.8m, [],
            "Conferir nome e percentual de retenção");

        var mes = new DateOnly(Hoje.Year, Hoje.Month, 1);
        void NovaMedicao(int id, int obra, int bm, int mesesAtras, decimal valor, decimal retencao, int status,
            TipoDeMedicao tipo = TipoDeMedicao.Medicao, string? processo = null, string? protocolo = null,
            decimal? recebido = null, bool paga = false, bool pendente = false, string? nf = null)
        {
            var o = Obras.Single(x => x.Id == obra).Dados;
            var composicao = o.Regime == RegimeDeRetencao.PorServico ? new[] { new ParcelaDeServico(3, valor) } : null;
            var m = new MedicaoGravada(
                id,
                new(obra, bm, tipo, mes.AddMonths(-mesesAtras), valor, status, processo, protocolo, null, null, null, nf, null,
                    paga, false, false, o.Regime, o.Regime == RegimeDeRetencao.PercentualFixo ? o.Pct : null, composicao,
                    o.Regime == RegimeDeRetencao.Informado ? retencao : null,
                    status == 17 && o.Orgao == OrgaoDaObra.Outro ? mes.AddMonths(-mesesAtras).AddDays(20) : null),
                retencao)
            {
                RecebidoErp = recebido,
                ComposicaoPendente = pendente,
                Tramitacao = protocolo is null ? null : mes.AddMonths(-mesesAtras).AddDays(12),
                Notas = nf is null ? [] : [new(nf, "DIGITADA", valor / 2, valor / 2 - (recebido ?? 0), "4042")],
            };
            m.Historico.Add(new(_relogio.GetUtcNow().AddDays(-30 * (mesesAtras + 1)), "Administração Fictícia", "medição registrada"));
            Medicoes.Add(m);
        }

        NovaMedicao(1, 1, 7, 0, 486_320.15m, 38_662.45m, 1, pendente: true);
        NovaMedicao(2, 1, 6, 1, 512_000m, 40_704m, 17, protocolo: "SOP-000123/2026", processo: "Em análise", nf: "318");
        NovaMedicao(3, 2, 4, 1, 230_450.70m, 23_045.07m, 17, protocolo: "SOP-000098/2026", processo: "Pago");
        NovaMedicao(4, 2, 3, 3, 198_000m, 19_800m, 17, recebido: 178_200m);
        NovaMedicao(5, 3, 2, 2, 94_800m, 8_532m, 17);
        NovaMedicao(6, 3, 1, 5, 120_000m, 10_800m, 1, paga: true);
        NovaMedicao(7, 1, 2, 4, 61_700m, 4_905.15m, 1, TipoDeMedicao.Reajuste);

        SemearPendencias(mes);
    }
}
