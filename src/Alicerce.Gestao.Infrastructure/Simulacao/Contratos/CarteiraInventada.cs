using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Contratos;

/// <summary>Contratos, obras e medições inventados, sem relação com a empresa (docs/adr/0005).</summary>
internal static class CarteiraInventada
{
    private const string EmElaboracao = "Em elaboração";
    private const string AguardandoProtocolo = "Aguardando Protocolo";
    private const string Protocolada = "Protocolada";
    private const string AguardandoFinanceiro = "Aguardando Financeiro";
    private const string Paga = "Paga";

    /// <summary>Os contratos da lista de quem tem escopo LISTA na simulação.</summary>
    private static readonly int[] ContratosDaLista = [2, 3];

    private enum Fase
    {
        Quitada,
        Parcial,
        Preparacao,
        FaltaProtocolar,
        Analise,
        Empenho,
        Pagamento,
        SemData,
    }

    public static int IdDoStatus(string status) => status switch
    {
        EmElaboracao => 1,
        AguardandoProtocolo => 2,
        AguardandoFinanceiro => 13,
        _ => 5,
    };

    public static DadosDeContratos Gerar(DateOnly hoje, EscopoObras escopo)
    {
        ContratoCadastrado[] contratos =
        [
            new(1, "Consorcio Fictício Norte", ContratoCadastrado.Ativa, 12_000_000, 1_500_000),
            new(2, "Areninhas do Programa Exemplo", ContratoCadastrado.Ativa, 3_200_000, 0),
            new(3, "Escola Modelo do Cariri", ContratoCadastrado.Ativa, 5_400_000, 300_000),
            new(4, "Praça Exemplo do Sertão", ContratoCadastrado.Ativa, null, null),
            new(5, "Requalificação Teste do Litoral", ContratoCadastrado.Ativa, 400_000, 0),
            new(6, "Galpão Futuro Fictício", ContratoCadastrado.Ativa, 2_000_000, 0),
            new(7, "Ponte Encerrada Fictícia", ContratoCadastrado.Finalizada, 1_800_000, 0),
            new(8, "Muro Quitado Fictício", ContratoCadastrado.Finalizada, 650_000, 0),
        ];
        CidadeDoContrato[] cidades =
        [
            new(1, "Sobral"), new(1, "Massapê"), new(1, "Meruoca"), new(1, "Forquilha"), new(2, "Fortaleza"), new(2, "Caucaia"),
            new(2, "Maracanaú"), new(3, "Crato"), new(3, "Juazeiro do Norte"), new(4, "Quixadá"), new(5, "Aracati"),
            new(6, "Iguatu"), new(7, "Tauá"), new(8, "Crateús"),
        ];
        ObraDoContrato[] obras =
        [
            new(11, 1, "Pavimentação da Rodovia em Teste Norte", "T-11", ObraDoContrato.SopRodovias, true),
            new(12, 1, "Pavimentação Rodovia Exemplo Sul", "T-12", ObraDoContrato.SopRodovias, true),
            new(21, 2, "Areninha Sitio Exemplo", "T-21", "SOP", true),
            new(22, 2, "Areninha Modelo", "T-22", "SOP", true),
            new(31, 3, "Escola Modelo", "T-31", ObraDoContrato.Prefeitura, true),
            new(41, 4, "Praça Exemplo", null, ObraDoContrato.Prefeitura, true),
            new(51, 5, "Calçadão Teste", "T-51", "SOP", true),
            new(61, 6, "Galpão Futuro", null, "SOP", true),
            new(71, 7, "Ponte Fictícia", "T-71", "SOP", false),
            new(81, 8, "Muro Fictício", "T-81", "SOP", false),
        ];
        var medicoes = new List<MedicaoLancada>();
        var recebimentos = new List<RecebimentoDaMedicao>();
        var inicioDoMes = new DateOnly(hoje.Year, hoje.Month, 1);

        void Medir(int obra, int bm, int mesesAtras, decimal bruto, Fase fase, int diasParada = 0, string? reajuste = null)
        {
            var id = medicoes.Count + 1001;
            var competencia = inicioDoMes.AddMonths(-mesesAtras);
            var tipo = reajuste is null ? TipoDeMedicao.Medicao : TipoDeMedicao.Reajuste;
            var retencao = Math.Round(bruto * (reajuste is null ? 0.065m : 0.03m), 2);
            var liquido = bruto - retencao;
            var daPrefeitura = obras.Single(o => o.Id == obra).Orgao == ObraDoContrato.Prefeitura;
            var noOrgao = fase is Fase.Analise or Fase.Empenho or Fase.Pagamento or Fase.SemData;
            decimal? recebido = fase == Fase.Quitada ? liquido : fase == Fase.Parcial ? Math.Round(liquido * 0.4m, 2) : null;
            var protocolo = !string.IsNullOrEmpty(reajuste) ? reajuste : noOrgao ? $"90000.{id:000000}/{competencia.Year}-11" : null;
            DateOnly? tramitou = noOrgao && fase != Fase.SemData && !daPrefeitura ? hoje.AddDays(-diasParada) : null;
            DateOnly? entrega = noOrgao && fase != Fase.SemData && daPrefeitura ? hoje.AddDays(-diasParada) : null;
            medicoes.Add(new(
                id, obra, tipo, bm, competencia, bruto, retencao,
                fase switch
                {
                    Fase.Preparacao => EmElaboracao,
                    Fase.FaltaProtocolar => AguardandoProtocolo,
                    Fase.Pagamento or Fase.Parcial => AguardandoFinanceiro,
                    Fase.Quitada => Paga,
                    _ => Protocolada,
                },
                noOrgao || fase is Fase.Quitada or Fase.Parcial,
                fase == Fase.Empenho ? "Aguardando Empenho" : fase == Fase.Pagamento ? "Aguardando Pagamento" : null,
                protocolo,
                noOrgao && !daPrefeitura && fase != Fase.SemData ? "SOP/DIRETORIA FICTICIA - Gerência de Obras Exemplo" : null,
                noOrgao && !daPrefeitura ? "Em andamento" : null,
                tramitou, entrega, fase == Fase.Quitada, recebido, fase == Fase.Quitada ? 0 : liquido - (recebido ?? 0)));
            if (recebido is { } valor)
            {
                var data = competencia.AddDays(40) > hoje ? hoje.AddDays(-2) : competencia.AddDays(40);
                recebimentos.Add(new(id, data, valor, "ERP fictício", bm % 4 == 0 ? RecebimentoDaMedicao.BaseBruta : "LIQUIDO"));
            }
        }

        for (var bm = 1; bm <= 8; bm++)
        {
            Medir(11, bm, 13 - bm, 610_000 + (bm * 17_350.25m), Fase.Quitada);
            Medir(12, bm, 13 - bm, 240_000 + (bm * 8_120.4m), Fase.Quitada);
        }

        Medir(11, 9, 4, 702_500.10m, Fase.Pagamento, 74);
        Medir(11, 10, 3, 655_300, Fase.Empenho, 41);
        Medir(11, 11, 2, 590_480.55m, Fase.Analise, 12);
        Medir(11, 12, 1, 481_000, Fase.Preparacao);
        Medir(12, 9, 3, 310_000, Fase.SemData);
        Medir(12, 10, 2, 288_750.8m, Fase.FaltaProtocolar);
        Medir(11, 3, 5, 96_400, Fase.Analise, 66, "90000.700001/2026-22");
        Medir(11, 4, 5, 88_100, Fase.Analise, 66, "90000.700001/2026-22");
        Medir(12, 2, 4, 41_200, Fase.Preparacao, reajuste: string.Empty);
        Medir(11, 2, 8, 52_000, Fase.Quitada, reajuste: "90000.600001/2025-22");
        for (var bm = 1; bm <= 5; bm++)
        {
            Medir(21, bm, 8 - bm, 150_000 + (bm * 4_300), bm <= 3 ? Fase.Quitada : bm == 4 ? Fase.Parcial : Fase.FaltaProtocolar, 20);
            Medir(22, bm, 8 - bm, 118_000 + (bm * 2_150), bm <= 4 ? Fase.Quitada : Fase.Analise, 33);
        }

        for (var bm = 1; bm <= 6; bm++)
        {
            Medir(31, bm, 8 - bm, 410_000 + (bm * 9_999.99m), bm <= 3 ? Fase.Quitada : bm == 4 ? Fase.Analise : bm == 5 ? Fase.SemData : Fase.Preparacao, 95);
        }

        Medir(41, 1, 3, 132_000, Fase.Analise, 18);
        Medir(41, 2, 1, 87_500, Fase.Preparacao);
        Medir(51, 1, 7, 180_000, Fase.Quitada);
        Medir(51, 2, 6, 150_000, Fase.Pagamento, 52);
        Medir(51, 3, 4, 460_000, Fase.Preparacao, reajuste: string.Empty);
        Medir(71, 1, 11, 900_000, Fase.Quitada);
        Medir(71, 2, 9, 780_000, Fase.Pagamento, 130);
        Medir(81, 1, 12, 640_000, Fase.Quitada);

        CentroLigado[] centrosDosContratos =
        [
            new(1, 501, "Centro Fictício Norte", "AMBOS", "1101", "2101"), new(2, 502, "Centro Fictício Areninhas", "NOVO", null, "2102"),
            new(3, 503, "Centro Fictício Escola", "ANTIGO", "AREN#1103", null),
        ];
        CentroLigado[] centrosDasObras =
        [
            new(11, 501, "Centro Fictício Norte", "AMBOS", "1101", "2101"), new(21, 502, "Centro Fictício Areninhas", "NOVO", null, "2102"),
        ];

        bool Visivel(int contrato) => escopo != EscopoObras.Lista || ContratosDaLista.Contains(contrato);
        var obrasVisiveis = obras.Where(o => Visivel(o.Contrato)).ToList();
        var idsDasObras = obrasVisiveis.Select(o => o.Id).ToHashSet();
        var medicoesVisiveis = medicoes.Where(m => idsDasObras.Contains(m.Obra)).ToList();
        var idsDasMedicoes = medicoesVisiveis.Select(m => m.Id).ToHashSet();
        return new(
            hoje,
            [.. contratos.Where(k => Visivel(k.Id))],
            [.. cidades.Where(c => Visivel(c.Contrato))],
            obrasVisiveis,
            medicoesVisiveis,
            [.. recebimentos.Where(r => idsDasMedicoes.Contains(r.Medicao))],
            [.. centrosDosContratos.Where(c => Visivel(c.Dono))],
            [.. centrosDasObras.Where(c => idsDasObras.Contains(c.Dono))]);
    }
}
