using System.Text.RegularExpressions;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Detalhe e gravação.</summary>
internal sealed partial class MedicoesSimuladas
{
    private DetalheDaMedicao Detalhar(int id)
    {
        base_.Exigir(NivelAcesso.Ver, Telas.Medicoes);
        var m = base_.Medicoes.FirstOrDefault(x => x.Id == id
                && base_.NoEscopo(base_.Obras.Single(o => o.Id == x.Dados.ObraId).Dados.ContratoId))
            ?? throw CadastrosEmMemoria.NaoEncontrado("Medição não encontrada.");
        var dados = m.Dados with
        {
            RetencaoInformada = m.Retencao,
            Regime = m.Dados.Regime ?? base_.Obras.Single(o => o.Id == m.Dados.ObraId).Dados.Regime,
        };
        return new(m.Id, dados, [.. Enumerable.Reverse(m.Historico)], m.Notas);
    }

    // Os limites que o servidor valida antes de entrar na rota (422).
    private static void Validar(DadosDaMedicao d)
    {
        var campo = d.Competencia is null ? "competencia"
            : d.Valor < 0 ? "valor"
            : d.Bm < 0 ? "bm"
            : d.StatusProcesso?.Length > 120 ? "status_processo"
            : d.Protocolo?.Length > 40 ? "protocolo"
            : d.SituacaoProtocolo?.Length > 120 ? "situacao_protocolo"
            : d.Observacao?.Length > 400 ? "observacao"
            : d.Nf is { } nf && (nf.Length > 100 || !FormatoDaNf().IsMatch(nf)) ? "nf"
            : null;
        if (campo is not null)
        {
            throw CadastrosEmMemoria.Invalido($"Dados inválidos: {campo}");
        }
    }

    private CalculoDeRetencao Calcular(DadosDaMedicao d)
    {
        var obra = base_.Obras.FirstOrDefault(o => o.Id == d.ObraId)?.Dados
            ?? throw CadastrosEmMemoria.Invalido("Obra não encontrada.");
        return RetencaoSimulada.Calcular(
            d.Regime ?? obra.Regime, d.Valor, d.Pct ?? obra.Pct, obra.AliqIss, obra.AliqInss, obra.AliqIr, d.Composicao,
            d.RetencaoInformada);
    }

    // A obra precisa estar no escopo, o cálculo não pode ter erros e a prefeitura protocolada exige a entrega.
    private (DadosDaMedicao Dados, decimal? Retencao) Conferir(DadosDaMedicao d)
    {
        var obra = base_.Obra(d.ObraId).Dados;
        var calculo = Calcular(d);
        if (calculo.Erros.Count > 0)
        {
            throw CadastrosEmMemoria.Invalido(string.Join(' ', calculo.Erros));
        }

        if (obra.Orgao == OrgaoDaObra.Outro && (Status.FirstOrDefault(s => s.Id == d.IdStatus)?.Protocolada ?? false)
            && d.EntregaPrefeitura is null)
        {
            throw CadastrosEmMemoria.Invalido(
                "Obra de prefeitura marcada como protocolada: informe a data em que a medição foi entregue à prefeitura.");
        }

        if (Status.All(s => s.Id != d.IdStatus))
        {
            throw CadastrosEmMemoria.Conflito("Conflito ao gravar.");
        }

        var regime = d.Regime ?? obra.Regime;
        var competencia = d.Competencia!.Value;
        return (
            d with
            {
                Competencia = new DateOnly(competencia.Year, competencia.Month, 1),
                Regime = regime,
                Pct = regime == RegimeDeRetencao.PercentualFixo ? d.Pct ?? obra.Pct : null,
                Composicao = regime == RegimeDeRetencao.PorServico ? [.. (d.Composicao ?? []).Where(p => p.Valor != 0)] : null,
                RetencaoInformada = regime == RegimeDeRetencao.Informado ? d.RetencaoInformada : null,
                StatusProcesso = CadastrosEmMemoria.Aparado(d.StatusProcesso),
                Protocolo = CadastrosEmMemoria.Aparado(d.Protocolo),
                SituacaoProtocolo = CadastrosEmMemoria.Aparado(d.SituacaoProtocolo),
                Nf = CadastrosEmMemoria.Aparado(d.Nf),
                Observacao = CadastrosEmMemoria.Aparado(d.Observacao),
            },
            calculo.Retencao);
    }

    private void SemBmRepetido(DadosDaMedicao d, int menos)
    {
        if (d.Bm is not null && base_.Medicoes.Any(m => m.Id != menos && m.Dados.ObraId == d.ObraId && m.Dados.Bm == d.Bm
            && m.Dados.Tipo == d.Tipo))
        {
            throw CadastrosEmMemoria.Conflito("Já existe esse BM (mesmo tipo) nesta obra.");
        }
    }

    private int Criar(DadosDaMedicao pedido)
    {
        base_.Exigir(NivelAcesso.Lancar, Telas.Medicoes);
        Validar(pedido);
        var (dados, retencao) = Conferir(pedido);
        SemBmRepetido(dados, 0);
        var nova = new MedicaoGravada(base_.Proximo(base_.Medicoes.Select(m => m.Id)), dados, retencao);
        nova.Historico.Add(base_.Evento("medição registrada"));
        base_.Medicoes.Add(nova);
        return nova.Id;
    }

    private bool Alterar(int id, DadosDaMedicao pedido)
    {
        base_.Exigir(NivelAcesso.Lancar, Telas.Medicoes);
        Validar(pedido);
        var atual = base_.Medicoes.FirstOrDefault(m => m.Id == id) ?? throw CadastrosEmMemoria.NaoEncontrado("Medição não encontrada.");
        base_.Obra(atual.Dados.ObraId); // a medição atual e a obra de destino precisam ser do escopo
        var (dados, retencao) = Conferir(pedido);
        var antes = Campos(atual.Dados, atual.Retencao);
        var depois = Campos(dados, retencao);
        if (antes.Select(c => c.Valor).SequenceEqual(depois.Select(c => c.Valor)))
        {
            return false;
        }

        SemBmRepetido(dados, id);
        foreach (var (a, d) in antes.Zip(depois))
        {
            if (a.Rotulo is not null && !Equals(a.Valor, d.Valor))
            {
                atual.Historico.Add(base_.Evento($"{a.Rotulo}: {CadastrosEmMemoria.Escrito(a.Valor)} → {CadastrosEmMemoria.Escrito(d.Valor)}"));
            }
        }

        (atual.Dados, atual.Retencao) = (dados, retencao);
        return true;
    }

    // Os campos gravados; os com rótulo aparecem no histórico (CAMPOS_HIST).
    private static (string? Rotulo, object? Valor)[] Campos(DadosDaMedicao d, decimal? retencao) =>
    [
        (null, d.ObraId), ("BM", d.Bm), ("Tipo", d.Tipo == TipoDeMedicao.Reajuste ? "REAJUSTE" : "MEDICAO"),
        ("Competência", d.Competencia), ("Valor", d.Valor), (null, d.Regime), (null, d.Pct),
        (null, string.Join(';', (d.Composicao ?? []).Select(p => $"{p.Tipo}={p.Valor:0.00}"))), ("Retenção", retencao),
        ("Status", d.IdStatus), ("Status do processo", d.StatusProcesso), ("Protocolo", d.Protocolo),
        ("Situação do protocolo", d.SituacaoProtocolo), ("Empenho pendente", d.EmpenhoPendente), (null, d.EmpenhadoPendente),
        ("Empenho pago", d.EmpenhoPago), (null, d.Terceirizado), ("Nota paga", d.NotaPaga), ("Nº NF", d.Nf),
        ("Observação", d.Observacao), ("Entregue à prefeitura em", d.EntregaPrefeitura),
    ];

    [GeneratedRegex("^[0-9 ,;/eE.-]*$")]
    private static partial Regex FormatoDaNf();
}
