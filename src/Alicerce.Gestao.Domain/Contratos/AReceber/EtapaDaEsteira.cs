namespace Alicerce.Gestao.Domain.Contratos.AReceber;

/// <summary>As colunas da esteira: duas na empresa e três no órgão.</summary>
public enum EtapaDaEsteira
{
    EmPreparacao = 1,
    FaltaProtocolar = 2,
    EmAnalise = 3,
    AguardandoEmpenho = 4,
    AguardandoPagamento = 5,
}
