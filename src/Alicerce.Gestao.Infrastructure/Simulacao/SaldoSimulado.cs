using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Saldos;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Saldos;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

/// <summary>
/// Saldo bancário em memória, com contas e valores inventados e as mesmas recusas de
/// backend/app/rotas/saldo.py (docs/adr/0005).
/// </summary>
public sealed class SaldoSimulado : ILeitorDeSaldo, IGravadorDeSaldo, ICadastroDeContasBancarias
{
    // Rótulos do histórico, como o servidor os devolve (CAMPOS, backend/app/rotas/saldo.py).
    private static readonly string[] Rotulos =
    [
        "Limite ch. especial", "Limite c. garantida", "Utilizado ch. especial", "Utilizado c. garantida",
        "Aplicado bloqueado", "Aplicado livre", "Saldo em conta",
    ];

    private readonly SessaoAtual _sessao;
    private readonly TimeProvider _relogio;
    private readonly List<ContaCadastrada> _contas = [];
    private readonly Dictionary<DateOnly, Dictionary<int, ValoresDeSaldo>> _dias = [];
    private readonly Dictionary<DateOnly, List<AjusteDoDia>> _ajustes = [];
    private readonly Dictionary<DateOnly, (string Usuario, DateTimeOffset Quando)> _autoria = [];
    private readonly List<EventoDeSaldo> _historico = [];
    private int _proximoAjuste = 1;

    public SaldoSimulado(SessaoAtual sessao, TimeProvider relogio)
    {
        (_sessao, _relogio) = (sessao, relogio);
        Semear();
    }

    private Usuario? Usuario => _sessao.Usuario;

    public Task<Resultado<DiaDeSaldo>> ObterDiaAsync(DateOnly? data, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        if (Recusa(NivelAcesso.Ver) is { } falha)
        {
            return Task.FromResult(Resultado<DiaDeSaldo>.Erro(falha));
        }

        var dia = data ?? FusoDaEmpresa.Hoje(_relogio);
        var doDia = _dias.GetValueOrDefault(dia);
        DateOnly? anterior = _dias.Keys.Where(d => d < dia).Order().Select(d => (DateOnly?)d).LastOrDefault();
        var doAnterior = anterior is { } a ? _dias[a] : null;
        var autoria = _autoria.TryGetValue(dia, out var quem) ? quem : default;

        return Task.FromResult(Resultado<DiaDeSaldo>.Ok(new DiaDeSaldo(
            dia,
            doDia is not null,
            autoria.Usuario,
            autoria.Usuario is null ? null : autoria.Quando,
            anterior,
            [.. Ativas().Select(c => new ContaDoDia(
                c.Id, c.Dados.Empresa, c.Dados.Banco, c.Dados.Descricao, c.Dados.Gerente,
                doDia?.GetValueOrDefault(c.Id), doAnterior?.GetValueOrDefault(c.Id)))],
            [.. _ajustes.GetValueOrDefault(dia) ?? []],
            [.. _dias.Keys.OrderDescending().Take(15)],
            Usuario!.Pode(Telas.Saldo, NivelAcesso.Lancar))));
    }

    public Task<Resultado<IReadOnlyList<EventoDeSaldo>>> ObterHistoricoAsync(CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        return Task.FromResult(Recusa(NivelAcesso.Ver) is { } falha
            ? Resultado<IReadOnlyList<EventoDeSaldo>>.Erro(falha)
            : Resultado<IReadOnlyList<EventoDeSaldo>>.Ok([.. _historico.OrderByDescending(e => e.Quando).Take(300)]));
    }

    public Task<Resultado<ResultadoDaGravacao>> SalvarDiaAsync(GravacaoDoDia gravacao, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        return Task.FromResult(Salvar(gravacao));
    }

    public Task<Resultado<IReadOnlyList<ContaCadastrada>>> ListarAsync(CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        return Task.FromResult(Recusa(NivelAcesso.Ver) is { } falha
            ? Resultado<IReadOnlyList<ContaCadastrada>>.Erro(falha)
            : Resultado<IReadOnlyList<ContaCadastrada>>.Ok(
                [.. _contas.OrderByDescending(c => c.Dados.Ativa).ThenBy(OrdemDaEmpresa).ThenBy(c => c.Id)
                    .Select(c => c with { UltimoSaldo = UltimoSaldo(c.Id) })]));
    }

    public Task<Resultado<ContaCadastrada>> CriarAsync(DadosDaConta dados, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        var limpos = Limpar(dados) with { Ativa = true };
        if ((Recusa(NivelAcesso.Lancar) ?? Duplicada(limpos, 0)) is { } falha)
        {
            return Task.FromResult(Resultado<ContaCadastrada>.Erro(falha));
        }

        var conta = new ContaCadastrada(_contas.Max(c => c.Id) + 1, limpos, null);
        _contas.Add(conta);
        return Task.FromResult(Resultado<ContaCadastrada>.Ok(conta));
    }

    public Task<Resultado<ContaCadastrada>> EditarAsync(int id, DadosDaConta dados, CancellationToken cancelamento)
    {
        cancelamento.ThrowIfCancellationRequested();
        return Task.FromResult(Editar(id, Limpar(dados)));
    }

    private Resultado<ContaCadastrada> Editar(int id, DadosDaConta dados)
    {
        if (Recusa(NivelAcesso.Lancar) is { } falha)
        {
            return Resultado<ContaCadastrada>.Erro(falha);
        }

        var indice = _contas.FindIndex(c => c.Id == id);
        if (indice < 0)
        {
            return Resultado<ContaCadastrada>.Erro(TipoDeFalha.Servidor, "Conta não encontrada.");
        }

        if (_contas[indice].Dados.Ativa && !dados.Ativa && !Usuario!.Superadmin)
        {
            return Resultado<ContaCadastrada>.Erro(TipoDeFalha.SemPermissao, "Só o Super Admin pode desativar uma conta bancária.");
        }

        if (Duplicada(dados, id) is { } duplicada)
        {
            return Resultado<ContaCadastrada>.Erro(duplicada);
        }

        _contas[indice] = _contas[indice] with { Dados = dados };
        return Resultado<ContaCadastrada>.Ok(_contas[indice]);
    }

    private Resultado<ResultadoDaGravacao> Salvar(GravacaoDoDia gravacao)
    {
        if (Recusa(NivelAcesso.Lancar) is { } falha)
        {
            return Resultado<ResultadoDaGravacao>.Erro(falha);
        }

        if (gravacao.Data > FusoDaEmpresa.Hoje(_relogio).AddDays(1))
        {
            return Invalido("Não dá para lançar saldo de data futura.");
        }

        var erros = gravacao.Linhas
            .SelectMany(l => ValidacaoDeSaldo.Validar(l.Valores, new HashSet<CampoDeSaldo>()).Mensagens
                .Select(m => $"conta {l.ContaId}: {m}"))
            .ToList();
        if (erros.Count > 0)
        {
            return Invalido(string.Join("; ", erros));
        }

        if (gravacao.Linhas.FirstOrDefault(l => Ativas().All(c => c.Id != l.ContaId)) is { } desconhecida)
        {
            return Invalido($"Conta {desconhecida.ContaId} não existe ou está inativa.");
        }

        var atuais = _ajustes.GetValueOrDefault(gravacao.Data) ?? [];
        if (!Usuario!.Superadmin && atuais.Any(a => gravacao.Ajustes.All(n => n.Id != a.Id)))
        {
            return Resultado<ResultadoDaGravacao>.Erro(TipoDeFalha.SemPermissao, "Só o Super Admin pode remover um ajuste do dia.");
        }

        var (novas, alteradas) = (0, 0);
        if (!_dias.TryGetValue(gravacao.Data, out var dia))
        {
            _dias[gravacao.Data] = dia = [];
        }

        foreach (var linha in gravacao.Linhas)
        {
            var valores = Arredondar(linha.Valores);
            if (!dia.TryGetValue(linha.ContaId, out var antes))
            {
                novas++;
            }
            else if (antes != valores)
            {
                alteradas++;
                foreach (var campo in Enum.GetValues<CampoDeSaldo>().Where(c => antes[c] != valores[c]))
                {
                    Registrar(gravacao.Data, Nome(linha.ContaId), Rotulos[(int)campo], antes[campo], valores[campo]);
                }
            }

            dia[linha.ContaId] = valores;
        }

        if (novas > 0)
        {
            Registrar(gravacao.Data, null, $"lançou o dia ({novas} contas)", null, null);
        }

        var gravados = new List<AjusteDoDia>();
        foreach (var ajuste in gravacao.Ajustes)
        {
            var novo = ajuste with { Descricao = ajuste.Descricao.Trim(), Valor = Arredondar(ajuste.Valor) };
            if (atuais.FirstOrDefault(a => a.Id == ajuste.Id) is { } antes)
            {
                if (antes != novo)
                {
                    alteradas++;
                    Registrar(gravacao.Data, $"Ajuste · {novo.Descricao}", "ajuste alterado", antes.Valor, novo.Valor);
                }
            }
            else
            {
                novo = novo with { Id = _proximoAjuste++ };
                novas++;
                Registrar(gravacao.Data, $"Ajuste · {novo.Descricao}", "ajuste incluído", null, novo.Valor);
            }

            gravados.Add(novo);
        }

        foreach (var removido in atuais.Where(a => gravados.All(g => g.Id != a.Id)))
        {
            alteradas++;
            Registrar(gravacao.Data, $"Ajuste · {removido.Descricao}", "ajuste removido", removido.Valor, null);
        }

        _ajustes[gravacao.Data] = gravados;
        if (novas + alteradas > 0)
        {
            _autoria[gravacao.Data] = (Usuario.Nome, _relogio.GetUtcNow());
        }

        return Resultado<ResultadoDaGravacao>.Ok(new ResultadoDaGravacao(novas, alteradas));
    }

    private static Resultado<ResultadoDaGravacao> Invalido(string mensagem) =>
        Resultado<ResultadoDaGravacao>.Erro(TipoDeFalha.DadosInvalidos, mensagem);

    private static decimal Arredondar(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    private static ValoresDeSaldo Arredondar(ValoresDeSaldo v) => ValoresDeSaldo.De(c => Arredondar(v[c]));

    private static int OrdemDaEmpresa(ContaCadastrada c) => c.Dados.Empresa == DadosDaConta.Empresas[0] ? 0 : 1;

    private static string Juntar(string texto) => string.Join(' ', texto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static DadosDaConta Limpar(DadosDaConta d)
    {
        var gerente = Juntar(d.Gerente ?? string.Empty);
        return d with { Banco = Juntar(d.Banco), Descricao = Juntar(d.Descricao), Gerente = gerente.Length == 0 ? null : gerente };
    }

    private Falha? Duplicada(DadosDaConta d, int menos)
    {
        var igual = _contas.FirstOrDefault(c => c.Id != menos && c.Dados.Empresa == d.Empresa
            && string.Equals(c.Dados.Banco, d.Banco, StringComparison.OrdinalIgnoreCase)
            && string.Equals(c.Dados.Descricao, d.Descricao, StringComparison.OrdinalIgnoreCase));
        if (igual is null)
        {
            return null;
        }

        var fim = igual.Dados.Ativa ? "." : " (desativada: reative em vez de criar outra).";
        return new Falha(TipoDeFalha.Conflito, $"Já existe a conta {d.Banco} · {d.Descricao} na {d.Empresa}{fim}");
    }

    private Falha? Recusa(NivelAcesso nivel) => Usuario switch
    {
        null => new Falha(TipoDeFalha.NaoAutenticado, "Sessão encerrada. Entre novamente."),
        var u when !u.Pode(Telas.Saldo, nivel) => new Falha(TipoDeFalha.SemPermissao, "Você não tem permissão para isto."),
        _ => null,
    };

    private IEnumerable<ContaCadastrada> Ativas() =>
        _contas.Where(c => c.Dados.Ativa).OrderBy(OrdemDaEmpresa).ThenBy(c => c.Id);

    private DateOnly? UltimoSaldo(int id) =>
        _dias.Where(d => d.Value.ContainsKey(id)).Select(d => (DateOnly?)d.Key).Max();

    private string Nome(int id) => _contas.First(c => c.Id == id).Nome;

    private void Registrar(DateOnly data, string? conta, string campo, decimal? antes, decimal? depois) =>
        _historico.Add(new EventoDeSaldo(_relogio.GetUtcNow(), Usuario!.Nome, data, conta, campo, antes, depois));

    private void Semear()
    {
        (string Empresa, string Banco, string Descricao, string? Gerente, ValoresDeSaldo Valores)[] contas =
        [
            ("Alicerce", "Banco Fictício A", "Movimento", "Gerente Exemplo", new(200_000, 300_000, 40_000, 0, 150_000, 80_000, 125_430.55m)),
            ("Alicerce", "Banco Fictício B", "Obra Modelo", null, new(100_000, 0, 0, 0, 0, 25_000, 48_210.10m)),
            ("Alicerce", "Banco Fictício C", "Arrecadação", "Gerente Teste", new(0, 0, 0, 0, 60_000, 0, -3_780.40m)),
            ("V2 Engenharia", "Banco Fictício A", "V2 Movimento", null, new(50_000, 80_000, 12_500, 30_000, 0, 10_000, 17_904.00m)),
        ];

        foreach (var c in contas)
        {
            _contas.Add(new ContaCadastrada(_contas.Count + 1, new(c.Empresa, c.Banco, c.Descricao, c.Gerente), null));
        }

        // Dois dias úteis anteriores lançados; o de hoje fica por lançar.
        var hoje = FusoDaEmpresa.Hoje(_relogio);
        for (var atras = 2; atras >= 1; atras--)
        {
            var dia = hoje.AddDays(-atras);
            _dias[dia] = contas.Select((c, i) => (Id: i + 1, Valores: c.Valores with { SaldoEmConta = c.Valores.SaldoEmConta - (1_250m * atras) }))
                .ToDictionary(x => x.Id, x => x.Valores);
            _autoria[dia] = ("Financeiro Fictício", _relogio.GetUtcNow().AddDays(-atras));
        }

        _ajustes[hoje.AddDays(-1)] = [new AjusteDoDia(_proximoAjuste++, "salários + cartões", -85_000m)];
    }
}
