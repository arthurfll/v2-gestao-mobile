using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Conferência da migração, com as decisões e recusas de backend/app/rotas/medicoes.py.</summary>
internal sealed class ConferenciaSimulada(CadastrosEmMemoria base_, TimeProvider relogio) : IConferenciaDaMigracao
{
    public Task<Resultado<IReadOnlyList<ItemDaConferencia>>> ListarAsync(CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar<IReadOnlyList<ItemDaConferencia>>(
            () =>
            {
                base_.Exigir(NivelAcesso.Ver, Telas.Conferencia);
                return
                [
                    .. base_.Conferencia.OrderBy(c => c.Decisao == DecisaoDaConferencia.Pendente ? 0 : 1)
                        .ThenBy(c => c.Contrato, StringComparer.CurrentCulture).ThenBy(c => c.Obra, StringComparer.CurrentCulture)
                        .ThenBy(c => c.Competencia),
                ];
            },
            cancelamento);

    public Task<Resultado<bool>> DecidirAsync(int id, DecisaoDaConferencia decisao, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(() => Decidir(id, decisao), cancelamento);

    private bool Decidir(int id, DecisaoDaConferencia decisao)
    {
        base_.Exigir(NivelAcesso.Lancar, Telas.Conferencia);
        var i = base_.Conferencia.FindIndex(c => c.Id == id);
        if (i < 0)
        {
            throw CadastrosEmMemoria.NaoEncontrado("Item não encontrado.");
        }

        var item = base_.Conferencia[i];
        if (!RegrasDaConferencia.Opcoes(item.Situacao).Contains(decisao))
        {
            throw CadastrosEmMemoria.Invalido("Decisão inválida para esta situação.");
        }

        base_.ExigirSuperadmin(
            RegrasDaConferencia.ExigeSuperadmin(decisao), "Só o Super Admin pode desconsiderar/zerar uma medição na conferência.");
        if (base_.Medicoes.FirstOrDefault(m => m.Id == base_.MedicaoDaConferencia.GetValueOrDefault(id)) is { } m)
        {
            if (decisao is DecisaoDaConferencia.AReceber or DecisaoDaConferencia.JaRecebida)
            {
                m.Dados = m.Dados with { NotaPaga = decisao == DecisaoDaConferencia.JaRecebida };
            }
            else if (RegrasDaConferencia.ExigeSuperadmin(decisao))
            {
                const string Marca = "desconsiderada na conferência da migração";
                m.Dados = m.Dados with { Valor = 0, Observacao = m.Dados.Observacao is { } o ? $"{o} | {Marca}" : Marca };
                m.Retencao = 0;
            }
            else if (decisao == DecisaoDaConferencia.Ambas && item.Decisao == DecisaoDaConferencia.SoLista)
            {
                throw CadastrosEmMemoria.Invalido("O complemento já foi zerado; reabra pela medição se precisar.");
            }
        }

        base_.Conferencia[i] = item with { Decisao = decisao, DecididoPor = base_.Usuario.Nome, DecididoEm = relogio.GetUtcNow() };
        return true;
    }
}
