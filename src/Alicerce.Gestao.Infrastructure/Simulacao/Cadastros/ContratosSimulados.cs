using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Contratos;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Contratos em memória, com as recusas de backend/app/rotas/contratos.py.</summary>
internal sealed partial class ContratosSimulados(CadastrosEmMemoria base_) : ILeitorDeContratos, IGravadorDeContrato
{
    public Task<Resultado<ListaDeContratos>> ListarAsync(CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(Listar, cancelamento);

    public Task<Resultado<DetalheDoContrato>> ObterAsync(int id, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(() => Detalhar(id), cancelamento);

    public Task<Resultado<int>> CriarAsync(DadosDoContrato dados, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Contratos);
                var limpos = Limpos(dados);
                SemNumeroRepetido(limpos, 0);
                var novo = new ContratoGravado(base_.Proximo(base_.Contratos.Select(k => k.Id)), limpos);
                novo.Historico.Add(base_.Evento("contrato cadastrado"));
                base_.Contratos.Add(novo);
                return novo.Id;
            },
            cancelamento);

    public Task<Resultado<bool>> AlterarAsync(int id, DadosDoContrato dados, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Contratos);
                var limpos = Limpos(dados);

                // A rota de edição não confere o escopo da lista de contratos.
                var k = base_.Contratos.FirstOrDefault(x => x.Id == id) ?? throw CadastrosEmMemoria.NaoEncontrado("Contrato não encontrado.");
                if (k.Dados == limpos)
                {
                    return false;
                }

                SemNumeroRepetido(limpos, id);
                foreach (var (antes, depois) in Campos(k.Dados).Zip(Campos(limpos)))
                {
                    if (antes.Valor != depois.Valor)
                    {
                        k.Historico.Add(base_.Evento($"{antes.Rotulo}: {antes.Valor} → {depois.Valor}"));
                    }
                }

                k.Dados = limpos;
                return true;
            },
            cancelamento);

    private ListaDeContratos Listar()
    {
        base_.Exigir(NivelAcesso.Ver, Telas.Contratos);
        var lista = base_.Contratos.Where(k => base_.NoEscopo(k.Id))
            .OrderBy(k => k.Dados.Situacao).ThenBy(k => k.Dados.Num is null).ThenBy(k => k.Dados.Num)
            .ThenBy(k => k.Dados.Nome, StringComparer.CurrentCulture)
            .Select(k => new ResumoDeContrato(
                k.Id, k.Dados.Num, k.Dados.NumeroOficial, k.Dados.Nome, k.Dados.Contratante, k.Dados.Situacao, k.Dados.ValorOriginal,
                k.Aditivos.Sum(a => a.Valor), k.ValorAtualizado,
                [.. base_.DataMart.Where(c => k.CentrosAtivos.Contains(c.Sk)).Select(c => c.Nome)], k.CidadesAtivas));
        return new([.. lista], base_.Usuario.Pode(Telas.Contratos, NivelAcesso.Lancar));
    }

    private DetalheDoContrato Detalhar(int id)
    {
        base_.Exigir(NivelAcesso.Ver, Telas.Contratos);
        var k = base_.Contrato(id);
        return new(
            k.Id, k.Dados, k.ValorAtualizado,
            [.. k.Aditivos.OrderBy(a => a.Data is not null).ThenBy(a => a.Data).ThenBy(a => a.Numero).ThenBy(a => a.Id)],
            [.. base_.DataMart.Where(c => k.CentrosAtivos.Contains(c.Sk)).OrderBy(c => c.Nome, StringComparer.CurrentCulture)],
            k.CidadesAtivas, [.. Enumerable.Reverse(k.Historico).Take(200)], base_.Usuario.Pode(Telas.Contratos, NivelAcesso.Lancar));
    }

    private static DadosDoContrato Limpos(DadosDoContrato d)
    {
        var campo = d.Num < 1 ? "num"
            : d.NumeroOficial?.Length > 60 ? "numero_oficial"
            : d.Nome.Length is < 2 or > 150 ? "nome"
            : d.Contratante?.Length > 150 ? "contratante"
            : d.CodigoObraSop?.Length > 30 ? "codigo_obra_sop"
            : d.ValorOriginal < 0 ? "valor_original"
            : d.AliquotaImpostos is < 0 or > 100 ? "aliquota_impostos"
            : d.NumRobo < 1 ? "num_robo"
            : d.Observacao?.Length > 400 ? "observacao"
            : null;
        return campo is not null
            ? throw CadastrosEmMemoria.Invalido($"Dados inválidos: {campo}")
            : d with
            {
                NumeroOficial = CadastrosEmMemoria.Aparado(d.NumeroOficial),
                Nome = d.Nome.Trim(),
                Contratante = CadastrosEmMemoria.Aparado(d.Contratante),
                CodigoObraSop = CadastrosEmMemoria.Aparado(d.CodigoObraSop),
                ValorOriginal = Math.Round(d.ValorOriginal, 2, MidpointRounding.AwayFromZero),
                AliquotaImpostos = d.AliquotaImpostos is { } a ? Math.Round(a, 4, MidpointRounding.AwayFromZero) : null,
                Observacao = CadastrosEmMemoria.Aparado(d.Observacao),
            };
    }

    private void SemNumeroRepetido(DadosDoContrato d, int menos)
    {
        var outros = base_.Contratos.Where(k => k.Id != menos).ToList();
        if (d.NumRobo is not null && outros.Any(k => k.Dados.NumRobo == d.NumRobo))
        {
            throw CadastrosEmMemoria.Conflito("Já existe contrato com esse nº no robô SOP.");
        }

        if (d.Num is not null && outros.Any(k => k.Dados.Num == d.Num))
        {
            throw CadastrosEmMemoria.Conflito("Já existe contrato com esse número.");
        }
    }

    private static string Reais(decimal valor) => "R$ " + Formato.Numero(valor);

    private static (string Rotulo, string Valor)[] Campos(DadosDoContrato d) =>
    [
        ("Nº interno", CadastrosEmMemoria.Escrito(d.Num)), ("Nº oficial", CadastrosEmMemoria.Escrito(d.NumeroOficial)),
        ("Nome", d.Nome), ("Contratante", CadastrosEmMemoria.Escrito(d.Contratante)),
        ("Órgão SOP", CadastrosEmMemoria.Escrito(d.Orgao?.ToString().ToUpperInvariant())),
        ("Código da obra na SOP", CadastrosEmMemoria.Escrito(d.CodigoObraSop)), ("Valor original", Reais(d.ValorOriginal)),
        ("Assinatura", CadastrosEmMemoria.Escrito(d.DataAssinatura)),
        ("Alíquota de impostos", CadastrosEmMemoria.Escrito(d.AliquotaImpostos)),
        ("Alicerce emite a nota", CadastrosEmMemoria.Escrito(d.FaturaPropria)),
        ("Nº no robô SOP", CadastrosEmMemoria.Escrito(d.NumRobo)), ("Situação", d.Situacao.ToString().ToUpperInvariant()),
        ("Observação", CadastrosEmMemoria.Escrito(d.Observacao)),
    ];
}
