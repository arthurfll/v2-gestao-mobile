namespace Alicerce.Gestao.Domain.Lancamentos.Cadastros;

/// <summary>
/// Remover um vínculo (centro de custo, cidade) é remoção lógica: só o Super Admin pode. Para os demais o envio
/// nunca omite um vínculo existente, só acrescenta (frontend/src/paginas/Contratos.tsx e Medicoes.tsx;
/// backend/app/politica_superadmin.py).
/// </summary>
public static class Vinculos
{
    public static IReadOnlyList<T> ParaEnviar<T>(IEnumerable<T> atuais, IEnumerable<T> pedidos, bool superadmin) =>
        superadmin ? [.. pedidos] : [.. atuais.Concat(pedidos).Distinct()];
}
