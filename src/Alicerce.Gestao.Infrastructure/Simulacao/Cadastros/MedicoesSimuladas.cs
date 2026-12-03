using System.Text.RegularExpressions;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Medições em memória, com as contas e as recusas de backend/app/rotas/medicoes.py.</summary>
internal sealed partial class MedicoesSimuladas(CadastrosEmMemoria base_)
    : ILeitorDeApoioDeMedicoes, ILeitorDeMedicoes, ICalculadoraDeRetencao, IGravadorDeMedicao, IIgnoradorDeObraDoRobo
{
    private static readonly StatusDeMedicao[] Status =
        [new(1, "Em elaboração", false), new(2, "Aguardando assinatura", false), new(17, "Protocolada", true)];

    public Task<Resultado<ApoioDeMedicoes>> ObterApoioAsync(CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(Apoio, cancelamento);

    public Task<Resultado<ListaDeMedicoes>> ListarAsync(CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(Listar, cancelamento);

    public Task<Resultado<DetalheDaMedicao>> ObterAsync(int id, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(() => Detalhar(id), cancelamento);

    public Task<Resultado<CalculoDeRetencao>> CalcularAsync(DadosDaMedicao dados, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Ver, Telas.Medicoes);
                Validar(dados);
                return Calcular(dados);
            },
            cancelamento);

    public Task<Resultado<int>> CriarAsync(DadosDaMedicao dados, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(() => Criar(dados), cancelamento);

    public Task<Resultado<bool>> AlterarAsync(int id, DadosDaMedicao dados, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(() => Alterar(id, dados), cancelamento);

    public Task<Resultado<bool>> IgnorarAsync(string codigo, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Obras);
                base_.ExigirSuperadmin(true, "Só o Super Admin pode ignorar uma obra do robô.");
                base_.SemCadastro.RemoveAll(o => o.Codigo == codigo);
                return true;
            },
            cancelamento);

    private ApoioDeMedicoes Apoio()
    {
        base_.Exigir(NivelAcesso.Ver, Telas.Medicoes, Telas.Obras);
        var obras = base_.Obras.Where(o => base_.NoEscopo(o.Dados.ContratoId)).Select(Cadastrada)
            .OrderBy(o => o.Contrato, StringComparer.CurrentCulture).ThenBy(o => o.Nome, StringComparer.CurrentCulture);
        var contratos = base_.Contratos.Where(k => k.Dados.Situacao != SituacaoDoContrato.Finalizada && base_.NoEscopo(k.Id))
            .OrderBy(k => k.Dados.Nome, StringComparer.CurrentCulture).Select(k => new ContratoDeApoio(k.Id, k.Dados.Nome));
        return new(
            [.. obras], Status, RetencaoSimulada.Tipos, [.. contratos], base_.Usuario.Pode(Telas.Medicoes, NivelAcesso.Lancar),
            base_.Usuario.Pode(Telas.Obras, NivelAcesso.Lancar), base_.Usuario.Pode(Telas.Conferencia));
    }

    private ObraCadastrada Cadastrada(ObraGravada o)
    {
        var d = o.Dados;
        return new(
            o.Id, d.Nome, d.Codigo, d.Regime, d.Pct, d.AliqIss, d.AliqInss, d.AliqIr, d.Orgao, d.Automacao, d.Ativa, d.ContratoId,
            base_.Contratos.Single(k => k.Id == d.ContratoId).Dados.Nome,
            [.. base_.DataMart.Where(c => d.Centros.Contains(c.Sk)).OrderBy(c => c.Nome, StringComparer.CurrentCulture)],
            d.Centros.Count > 0 ? d.Centros[0] : null, o.ConferirRobo);
    }

    private ListaDeMedicoes Listar()
    {
        base_.Exigir(NivelAcesso.Ver, Telas.Medicoes);
        var linhas = base_.Medicoes.Select(Linha).Where(l => base_.NoEscopo(l.ContratoId))
            .OrderByDescending(l => l.Competencia).ThenBy(l => l.Contrato, StringComparer.CurrentCulture)
            .ThenBy(l => l.Obra, StringComparer.CurrentCulture).ThenBy(l => l.Tipo)
            .ToList();
        var pendentes = base_.Usuario.Pode(Telas.Conferencia)
            ? base_.Conferencia.Count(c => c.Decisao == DecisaoDaConferencia.Pendente)
            : 0;
        return new(linhas, pendentes, NotasSemMedicao(), Robo(linhas));
    }

    private MedicaoDaLista Linha(MedicaoGravada m)
    {
        var d = m.Dados;
        var obra = base_.Obras.Single(o => o.Id == d.ObraId).Dados;
        var contrato = base_.Contratos.Single(k => k.Id == obra.ContratoId);
        var status = Status.Single(s => s.Id == d.IdStatus);
        var protocolada = status.Protocolada
            || (d.StatusProcesso?.StartsWith("Aguardando Empenho", StringComparison.OrdinalIgnoreCase) ?? false)
            || (obra.Orgao != OrgaoDaObra.Outro && !string.IsNullOrWhiteSpace(d.Protocolo));
        var (liquido, pendente, faixa) = SituacaoSimulada.Calcular(
            d.Valor, 100, m.Retencao, d.EmpenhoPago, m.RecebidoErp, d.NotaPaga, d.Tipo, protocolada);
        return new(
            m.Id, d.Competencia!.Value, d.Bm, d.Tipo, d.Valor, m.Retencao, status.Descricao, protocolada, d.ObraId, obra.Nome,
            obra.Codigo, contrato.Id, contrato.Dados.Nome, liquido, pendente, faixa, d.StatusProcesso, d.Protocolo, m.Tramitacao,
            m.RecebidoErp);
    }

    // Some da lista quando o nº da nota é digitado numa medição do contrato.
    private List<NotaSemMedicao> NotasSemMedicao() =>
    [
        .. base_.Notas.Where(n =>
            (base_.Usuario.Escopo == EscopoObras.Todas || (n.ContratoId is { } k && base_.NoEscopo(k)))
            && !base_.Medicoes.Any(m => base_.Obras.Single(o => o.Id == m.Dados.ObraId).Dados.ContratoId == n.ContratoId
                && Numeros().Matches(m.Dados.Nf ?? string.Empty).Any(x => x.Value.TrimStart('0') == n.Numero))),
    ];

    private QuadroDoRobo Robo(List<MedicaoDaLista> linhas) => new(
        [
            .. base_.Obras.Where(o => o.ConferirRobo is not null && base_.NoEscopo(o.Dados.ContratoId))
                .Select(o => new ObraDoRobo(
                    o.Id, o.Dados.Nome, o.Dados.Codigo ?? string.Empty, o.ConferirRobo!,
                    base_.Contratos.Single(k => k.Id == o.Dados.ContratoId).Dados.Nome)),
        ],
        base_.Usuario.Escopo == EscopoObras.Todas ? [.. base_.SemCadastro] : [],
        [
            .. linhas.Where(l => base_.Medicoes.Single(m => m.Id == l.Id).ComposicaoPendente)
                .Select(l => new ComposicaoPendente(l.Id, l.Obra, l.Bm, l.Competencia, l.Valor)),
        ]);

    [GeneratedRegex(@"\d+")]
    private static partial Regex Numeros();
}
