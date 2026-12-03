namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

/// <summary>Erros que não deixam salvar, os mesmos da web e de backend/app/rotas/saldo.py.</summary>
public static class ValidacaoDeSaldo
{
    private static readonly CampoDeSaldo[] NaoNegativos =
    [
        CampoDeSaldo.LimiteChequeEspecial, CampoDeSaldo.LimiteContaGarantida, CampoDeSaldo.UtilizadoChequeEspecial,
        CampoDeSaldo.UtilizadoContaGarantida, CampoDeSaldo.AplicadoBloqueado, CampoDeSaldo.AplicadoLivre,
    ];

    /// <param name="invalidos">Campos cujo texto não é número; entram nos valores como zero.</param>
    public static ErrosDaConta Validar(ValoresDeSaldo v, IReadOnlySet<CampoDeSaldo> invalidos)
    {
        var campos = new HashSet<CampoDeSaldo>(invalidos);
        var mensagens = new List<string>();
        if (v.UtilizadoChequeEspecial > v.LimiteChequeEspecial)
        {
            campos.Add(CampoDeSaldo.UtilizadoChequeEspecial);
            mensagens.Add("utilizado do cheque especial maior que o limite");
        }

        if (v.UtilizadoContaGarantida > v.LimiteContaGarantida)
        {
            campos.Add(CampoDeSaldo.UtilizadoContaGarantida);
            mensagens.Add("utilizado da conta garantida maior que o limite");
        }

        campos.UnionWith(NaoNegativos.Where(c => v[c] < 0));
        if (invalidos.Count > 0)
        {
            mensagens.Add("valor que não é número");
        }

        return new ErrosDaConta(campos, mensagens);
    }
}
