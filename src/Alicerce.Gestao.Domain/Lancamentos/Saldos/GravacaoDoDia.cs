namespace Alicerce.Gestao.Domain.Lancamentos.Saldos;

public sealed record GravacaoDoDia(DateOnly Data, IReadOnlyList<LinhaDeSaldo> Linhas, IReadOnlyList<AjusteDoDia> Ajustes)
{
    /// <summary>
    /// Omitir um ajuste ativo é remoção lógica, que só o Super Admin pode fazer: para os demais, um ajuste
    /// gravado que não esteja mais na tela é reenviado, e o envio nunca omite um ID existente.
    /// </summary>
    public static GravacaoDoDia Montar(
        DiaDeSaldo dia, IReadOnlyList<LinhaDeSaldo> linhas, IReadOnlyList<AjusteDoDia> digitados, bool superadmin)
    {
        var ajustes = superadmin
            ? digitados
            : [.. digitados, .. dia.Ajustes.Where(a => digitados.All(d => d.Id != a.Id))];
        return new GravacaoDoDia(dia.Data, linhas, ajustes);
    }
}
