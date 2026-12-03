using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;
using Alicerce.Gestao.Domain.Lancamentos.Obras;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Lancamentos.Cadastros;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

/// <summary>Ficha de um contrato, novo ou existente (docs/telas/contratos.md).</summary>
public sealed partial class FichaDoContratoViewModel : TelaViewModel
{
    private readonly PortasDeContratos _portas;
    private readonly Usuario _usuario;
    private readonly Func<Task> _aoGravar;
    private readonly Action _fechar;
    private int? _id;
    private RascunhoDeContrato _rascunho = new();
    private bool _montando;

    public FichaDoContratoViewModel(int? id, PortasDeContratos portas, Usuario usuario, Func<Task> aoGravar, Action fechar)
    {
        (_id, _portas, _usuario, _aoGravar, _fechar) = (id, portas, usuario, aoGravar, fechar);
        Situacoes = [.. new[] { SituacaoDoContrato.Ativa, SituacaoDoContrato.Suspensa, SituacaoDoContrato.Finalizada }
            .Select(s => new Opcao(s.ToString(), TextosDeContrato.Situacao(s)))];
        Notas = [new("1", "Alicerce emite a nota"), new("0", "Faturado por terceiro (recebe o líquido)")];
        Orgaos =
        [
            new(null, "—"), new(nameof(OrgaoDaObra.Edificacoes), "SIGSOP Edificações"),
            new(nameof(OrgaoDaObra.Rodovias), "SIGSOP Rodovias"), new(nameof(OrgaoDaObra.Outro), "Outro"),
        ];
        TemDados = id is null;
    }

    public IReadOnlyList<Opcao> Situacoes { get; }

    public IReadOnlyList<Opcao> Notas { get; }

    public IReadOnlyList<Opcao> Orgaos { get; }

    public bool Novo => _id is null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(PodeEditar), nameof(SomenteLeitura), nameof(Titulo), nameof(Novo), nameof(TemDetalhe), nameof(RotuloDeSalvar),
        nameof(TotalDosAditivos), nameof(ValorAtualizado), nameof(SemAditivos), nameof(QuantidadeDeCentros), nameof(SemCentros),
        nameof(QuantidadeDeCidades), nameof(SemCidades))]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial DetalheDoContrato? Detalhe { get; set; }

    public bool TemDetalhe => Detalhe is not null;

    public bool PodeEditar => Novo || (Detalhe?.PodeEditar ?? false);

    public bool SomenteLeitura => !PodeEditar;

    public bool PodeVincular => Detalhe?.PodeEditar ?? false;

    public string Titulo => Novo ? "Novo contrato" : Detalhe?.Titulo ?? "Contrato";

    public string RotuloDeSalvar => Novo ? "Criar contrato" : "Salvar dados";

    [ObservableProperty]
    public partial bool Sujo { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial bool Salvando { get; set; }

    public bool TemAlteracao => Sujo || !Aditivo.Vazio || NovaCidade.Trim().Length > 0;

    public Opcao? Situacao
    {
        get => Situacoes.First(s => s.Chave == _rascunho.Situacao.ToString());
        set
        {
            if (Escolheu(value, Situacao))
            {
                Alterar(_rascunho with { Situacao = Enum.Parse<SituacaoDoContrato>(value!.Chave!) });
            }
        }
    }

    public Opcao? NotaFiscal
    {
        get => Notas[_rascunho.FaturaPropria ? 0 : 1];
        set
        {
            if (Escolheu(value, NotaFiscal))
            {
                Alterar(_rascunho with { FaturaPropria = value!.Chave != "0" });
            }
        }
    }

    public Opcao? Orgao
    {
        get => Orgaos.First(o => o.Chave == _rascunho.Orgao?.ToString());
        set
        {
            if (Escolheu(value, Orgao))
            {
                Alterar(_rascunho with { Orgao = value!.Chave is null ? null : Enum.Parse<OrgaoDaObra>(value.Chave) });
            }
        }
    }

    public string NumeroOficial
    {
        get => _rascunho.NumeroOficial;
        set => Digitar(_rascunho.NumeroOficial, value, v => _rascunho with { NumeroOficial = v });
    }

    public string Nome
    {
        get => _rascunho.Nome;
        set => Digitar(_rascunho.Nome, value, v => _rascunho with { Nome = v });
    }

    public string Num
    {
        get => _rascunho.Num;
        set => Digitar(_rascunho.Num, value, v => _rascunho with { Num = v });
    }

    public string Contratante
    {
        get => _rascunho.Contratante;
        set => Digitar(_rascunho.Contratante, value, v => _rascunho with { Contratante = v });
    }

    public string DataAssinatura
    {
        get => _rascunho.DataAssinatura;
        set => Digitar(_rascunho.DataAssinatura, value, v => _rascunho with { DataAssinatura = v });
    }

    public string ValorOriginal
    {
        get => _rascunho.ValorOriginal;
        set => Digitar(_rascunho.ValorOriginal, value, v => _rascunho with { ValorOriginal = v });
    }

    public string CodigoObraSop
    {
        get => _rascunho.CodigoObraSop;
        set => Digitar(_rascunho.CodigoObraSop, value, v => _rascunho with { CodigoObraSop = v });
    }

    public string NumRobo
    {
        get => _rascunho.NumRobo;
        set => Digitar(_rascunho.NumRobo, value, v => _rascunho with { NumRobo = v });
    }

    public string Observacao
    {
        get => _rascunho.Observacao;
        set => Digitar(_rascunho.Observacao, value, v => _rascunho with { Observacao = v });
    }

    private bool PodeSalvar => PodeEditar && !Salvando && _rascunho.PodeSalvar;

    public override Task AtivarAsync() => CarregarCommand.ExecuteAsync(null);

    protected override async Task BuscarAsync(CancellationToken cancelamento)
    {
        if (_id is not { } id)
        {
            return;
        }

        var resposta = await _portas.Leitor.ObterAsync(id, cancelamento);
        if (!Aceitar(resposta))
        {
            return;
        }

        // O que está digitado nos dados sobrevive à atualização.
        if (!Sujo)
        {
            _rascunho = RascunhoDeContrato.De(resposta.Valor.Dados);
        }

        Detalhe = resposta.Valor;
        TemDados = true;
        _montando = true;
        OnPropertyChanged(string.Empty);
        _montando = false;
        MontarVinculos();
        SalvarCommand.NotifyCanExecuteChanged();
    }

    private bool Escolheu(Opcao? nova, Opcao? atual) => !_montando && nova is not null && nova.Chave != atual?.Chave;

    private void Digitar(string atual, string? novo, Func<string, RascunhoDeContrato> aplicar)
    {
        if (!_montando && (novo ?? string.Empty) != atual)
        {
            Alterar(aplicar(novo ?? string.Empty));
        }
    }

    private void Alterar(RascunhoDeContrato novo)
    {
        _rascunho = novo;
        Sujo = true;
        Mensagem = null;
        OnPropertyChanged(string.Empty);
        SalvarCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(PodeSalvar))]
    private async Task SalvarAsync(CancellationToken cancelamento)
    {
        var (dados, erro) = _rascunho.ParaDados();
        if (dados is null)
        {
            Mensagem = erro;
            return;
        }

        Salvando = true;
        Mensagem = null;
        try
        {
            string? retorno = null;
            if (_id is { } id)
            {
                var alteracao = await _portas.Gravador.AlterarAsync(id, dados, cancelamento);
                if (!alteracao.Sucesso)
                {
                    Mensagem = alteracao.Falha!.Mensagem;
                    return;
                }

                retorno = alteracao.Valor ? "Salvo." : "Nada mudou.";
            }
            else
            {
                var criacao = await _portas.Gravador.CriarAsync(dados, cancelamento);
                if (!criacao.Sucesso)
                {
                    Mensagem = criacao.Falha!.Mensagem;
                    return;
                }

                _id = criacao.Valor;
            }

            Sujo = false;
            await AtualizarAsync();
            Mensagem = retorno;
        }
        finally
        {
            Salvando = false;
        }
    }

    [RelayCommand]
    private async Task FecharAsync()
    {
        if (!TemAlteracao || await _portas.Dialogos.FecharSemSalvarAsync())
        {
            _fechar();
        }
    }

    private async Task AtualizarAsync()
    {
        await CarregarCommand.ExecuteAsync(null);
        await _aoGravar();
    }
}
