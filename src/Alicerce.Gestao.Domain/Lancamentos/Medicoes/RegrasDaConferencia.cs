namespace Alicerce.Gestao.Domain.Lancamentos.Medicoes;

public static class RegrasDaConferencia
{
    public static IReadOnlyList<DecisaoDaConferencia> Opcoes(SituacaoDaConferencia situacao) => situacao switch
    {
        SituacaoDaConferencia.SoRelatorio =>
            [DecisaoDaConferencia.JaRecebida, DecisaoDaConferencia.AReceber, DecisaoDaConferencia.Desconsiderar],
        SituacaoDaConferencia.SoLista => [DecisaoDaConferencia.Confirmada],
        _ => [DecisaoDaConferencia.Ambas, DecisaoDaConferencia.SoLista],
    };

    public static string Rotulo(DecisaoDaConferencia decisao) => decisao switch
    {
        DecisaoDaConferencia.JaRecebida => "Já foi recebida",
        DecisaoDaConferencia.AReceber => "Ainda falta receber",
        DecisaoDaConferencia.Desconsiderar => "Desconsiderar",
        DecisaoDaConferencia.Confirmada => "Confirmar",
        DecisaoDaConferencia.Ambas => "As duas estão certas",
        DecisaoDaConferencia.SoLista => "Vale só a lista",
        _ => "Pendente",
    };

    public static string Explicacao(SituacaoDaConferencia situacao) => situacao switch
    {
        SituacaoDaConferencia.SoRelatorio => "Só existia na relatorioobras. Entrou como já recebida (como o Power BI trata hoje).",
        SituacaoDaConferencia.SoLista => "Só existia na lista do Power Apps; a retenção não foi informada no relatório.",
        _ => "Lista e relatório com valores diferentes no mesmo mês. Entrou o BM da lista + um complemento com a diferença.",
    };

    /// <summary>Desconsiderar e "só a lista" removem ou zeram dados da medição: só o Super Admin decide.</summary>
    public static bool ExigeSuperadmin(DecisaoDaConferencia decisao) =>
        decisao is DecisaoDaConferencia.Desconsiderar or DecisaoDaConferencia.SoLista;
}
