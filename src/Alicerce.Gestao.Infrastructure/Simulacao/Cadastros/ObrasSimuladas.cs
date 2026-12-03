using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Obras;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Gravação de obras e centros de custo, com as recusas das rotas.</summary>
internal sealed class ObrasSimuladas(CadastrosEmMemoria base_) : IGravadorDeObra, ILeitorDeCentrosDeCusto
{
    public Task<Resultado<IReadOnlyList<CentroDeCusto>>> ListarCentrosAsync(CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar<IReadOnlyList<CentroDeCusto>>(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Contratos, Telas.Obras);
                return
                [
                    .. base_.DataMart.OrderBy(c => c.Nome, StringComparer.CurrentCulture).Select(c =>
                        base_.DonoDoCentro(c.Sk) is { } k ? c with { ContratoId = k.Id, Contrato = k.Dados.Nome } : c),
                ];
            },
            cancelamento);

    public Task<Resultado<int>> CriarAsync(DadosDaObra dados, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Obras);
                Validar(dados);
                base_.Contrato(dados.ContratoId);
                var limpos = Limpos(dados);
                var centros = Conferidos(limpos);
                SemCodigoRepetido(limpos.Codigo, 0);
                var nova = new ObraGravada(base_.Proximo(base_.Obras.Select(o => o.Id)), limpos);
                Vincular(limpos.ContratoId, centros);
                base_.Obras.Add(nova);
                return nova.Id;
            },
            cancelamento);

    public Task<Resultado<bool>> AlterarAsync(int id, DadosDaObra dados, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Obras);
                Validar(dados);
                var obra = base_.Obra(id);
                base_.Contrato(dados.ContratoId);
                var limpos = Limpos(dados);

                // Desativar a obra e omitir um centro ativo são remoções lógicas: a trava vem antes de qualquer escrita.
                base_.ExigirSuperadmin(
                    (obra.Dados.Ativa && !dados.Ativa) || obra.Dados.Centros.Except(limpos.Centros).Any(),
                    "Só o Super Admin pode desativar a obra ou remover um centro de custo.");
                var centros = Conferidos(limpos);
                SemCodigoRepetido(limpos.Codigo, id);
                Vincular(limpos.ContratoId, centros);

                // Salvar a obra criada pelo robô SOP = conferida.
                (obra.Dados, obra.ConferirRobo) = (limpos, null);
                return true;
            },
            cancelamento);

    private static void Validar(DadosDaObra d)
    {
        var campo = d.Nome.Length is < 2 or > 150 ? "nome"
            : d.Codigo?.Length > 30 ? "codigo"
            : d.Pct is < 0 or > 100 ? "pct"
            : d.AliqIss is < 0 or > 100 ? "aliq_iss"
            : d.AliqInss is < 0 or > 100 ? "aliq_inss"
            : d.AliqIr is < 0 or > 100 ? "aliq_ir"
            : d.Centros.Count > 50 ? "centros"
            : null;
        if (campo is not null)
        {
            throw CadastrosEmMemoria.Invalido($"Dados inválidos: {campo}");
        }

        if (d.Regime == RegimeDeRetencao.PercentualFixo && d.Pct is null)
        {
            throw CadastrosEmMemoria.Invalido("Informe o percentual de retenção da obra.");
        }
    }

    private static DadosDaObra Limpos(DadosDaObra d) => d with
    {
        Nome = d.Nome.Trim(),
        Codigo = CadastrosEmMemoria.Aparado(d.Codigo),
        Centros = [.. d.Centros.Where(sk => sk != 0).Distinct()],
    };

    // Cada centro tem de ser do mesmo contrato ou de nenhum.
    private IReadOnlyList<int> Conferidos(DadosDaObra d)
    {
        foreach (var sk in d.Centros)
        {
            if (base_.DataMart.All(c => c.Sk != sk))
            {
                throw CadastrosEmMemoria.Invalido("Centro de custo não encontrado no ERP.");
            }

            if (base_.DonoDoCentro(sk) is { } dono && dono.Id != d.ContratoId)
            {
                throw CadastrosEmMemoria.Invalido($"O centro {sk} já pertence ao contrato {dono.Dados.Nome}.");
            }
        }

        return d.Centros;
    }

    // Centro livre passa a ser do contrato da obra.
    private void Vincular(int contrato, IReadOnlyList<int> centros)
    {
        var k = base_.Contratos.Single(x => x.Id == contrato);
        foreach (var sk in centros)
        {
            k.Centros[sk] = true;
        }
    }

    private void SemCodigoRepetido(string? codigo, int menos)
    {
        if (codigo is not null && base_.Obras.Any(o => o.Id != menos && string.Equals(o.Dados.Codigo, codigo, StringComparison.OrdinalIgnoreCase)))
        {
            throw CadastrosEmMemoria.Conflito("Já existe obra com esse código.");
        }
    }
}
