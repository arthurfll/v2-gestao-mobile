using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

public static class TextosDeContrato
{
    public static string Situacao(SituacaoDoContrato situacao) => situacao switch
    {
        SituacaoDoContrato.Ativa => "Ativa",
        SituacaoDoContrato.Suspensa => "Suspensa",
        _ => "Finalizada",
    };
}
