namespace Alicerce.Gestao.Domain.Inicio;

/// <summary>Cada porta falha sozinha, como cada consulta da web.</summary>
public sealed record ParteDoPainel<T>(T? Dados, string? Erro)
    where T : class
{
    public static ParteDoPainel<T> Com(T dados) => new(dados, null);

    public static ParteDoPainel<T> ComFalha(string erro) => new(null, erro);
}
