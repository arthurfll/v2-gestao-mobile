namespace Alicerce.Gestao.Application.Comum;

/// <summary>Valor obtido ou falha esperada. Cancelamento continua sendo exceção.</summary>
public sealed class Resultado<T>
{
    private readonly T? _valor;

    private Resultado(T? valor, Falha? falha)
    {
        _valor = valor;
        Falha = falha;
    }

    public Falha? Falha { get; }

    public bool Sucesso => Falha is null;

    public T Valor => Sucesso ? _valor! : throw new InvalidOperationException(Falha!.Mensagem);

    public static Resultado<T> Ok(T valor) => new(valor, null);

    public static Resultado<T> Erro(Falha falha) => new(default, falha);

    public static Resultado<T> Erro(TipoDeFalha tipo, string mensagem) => Erro(new Falha(tipo, mensagem));
}
