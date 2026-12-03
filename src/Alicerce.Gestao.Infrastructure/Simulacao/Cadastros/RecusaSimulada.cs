using Alicerce.Gestao.Application.Comum;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Interrompe uma operação simulada com a resposta que o servidor daria, antes de qualquer escrita.</summary>
internal sealed class RecusaSimulada(Falha falha) : Exception(falha.Mensagem)
{
    public RecusaSimulada(TipoDeFalha tipo, string mensagem)
        : this(new Falha(tipo, mensagem))
    {
    }

    public Falha Falha => falha;
}
