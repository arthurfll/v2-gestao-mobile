namespace Alicerce.Gestao.Domain.Contratos.Relatorio;

/// <summary>O rodapé: tudo somado pelo servidor.</summary>
public sealed record ResumoDaLista(
    int Quantidade, decimal Saldo, decimal Bruto, decimal RetencaoInformada, int SemRetencaoInformada, decimal Recebido);
