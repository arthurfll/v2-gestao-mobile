using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>
/// Contratos, obras e medições inventados, compartilhados pelas três telas: o que se grava numa aparece nas
/// outras. Repete as recusas de permissão e de escopo das rotas.
/// </summary>
internal sealed partial class CadastrosEmMemoria
{
    // O contrato que a conta de escopo LISTA enxerga.
    private const int ContratoDaLista = 2;

    private readonly SessaoAtual _sessao;
    private readonly TimeProvider _relogio;

    public CadastrosEmMemoria(SessaoAtual sessao, TimeProvider relogio)
    {
        (_sessao, _relogio) = (sessao, relogio);
        Semear();
    }

    public List<CentroDeCusto> DataMart { get; } = [];

    public List<ContratoGravado> Contratos { get; } = [];

    public List<ObraGravada> Obras { get; } = [];

    public List<MedicaoGravada> Medicoes { get; } = [];

    public Usuario Usuario => _sessao.Usuario!;

    public DateOnly Hoje => FusoDaEmpresa.Hoje(_relogio);

    public static Task<Resultado<T>> Executar<T>(Func<T> operacao, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        try
        {
            return Task.FromResult(Resultado<T>.Ok(operacao()));
        }
        catch (RecusaSimulada recusa)
        {
            return Task.FromResult(Resultado<T>.Erro(recusa.Falha));
        }
    }

    /// <summary>Como <c>exigir(...)</c>: basta uma das telas no nível pedido.</summary>
    public void Exigir(NivelAcesso nivel, params string[] telas)
    {
        var recusas = telas.Select(t => _sessao.Recusa(t, nivel)).ToList();
        if (recusas.All(r => r is not null))
        {
            throw new RecusaSimulada(recusas[0]!);
        }
    }

    public void ExigirSuperadmin(bool preciso, string mensagem)
    {
        if (preciso && !Usuario.Superadmin)
        {
            throw new RecusaSimulada(TipoDeFalha.SemPermissao, mensagem);
        }
    }

    public bool NoEscopo(int contrato) => Usuario.Escopo == EscopoObras.Todas || contrato == ContratoDaLista;

    public static RecusaSimulada Invalido(string mensagem) => new(TipoDeFalha.DadosInvalidos, mensagem);

    public static RecusaSimulada Conflito(string mensagem) => new(TipoDeFalha.Conflito, mensagem);

    public static RecusaSimulada NaoEncontrado(string mensagem) => new(TipoDeFalha.Servidor, mensagem);

    public ContratoGravado Contrato(int id) =>
        Contratos.FirstOrDefault(k => k.Id == id && NoEscopo(k.Id)) ?? throw NaoEncontrado("Contrato não encontrado.");

    public ObraGravada Obra(int id) =>
        Obras.FirstOrDefault(o => o.Id == id && NoEscopo(o.Dados.ContratoId)) ?? throw NaoEncontrado("Obra não encontrada.");

    public ContratoGravado? DonoDoCentro(int sk) => Contratos.FirstOrDefault(k => k.CentrosAtivos.Contains(sk));

    public EventoDoHistorico Evento(string texto) => new(_relogio.GetUtcNow(), Usuario.Nome, texto);

    public static string? Aparado(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    /// <summary>Valor como o histórico do servidor o escreve.</summary>
    public static string Escrito(object? valor) => valor switch
    {
        null => "—",
        bool b => b ? "sim" : "não",
        decimal d => Formato.Numero(d),
        DateOnly d => Formato.Data(d),
        _ => Convert.ToString(valor, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty,
    };

    public int Proximo(IEnumerable<int> usados) => usados.DefaultIfEmpty(0).Max() + 1;
}
