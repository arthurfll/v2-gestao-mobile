using Alicerce.Gestao.Domain.Contratos.Painel;

namespace Alicerce.Gestao.Domain.Contratos.Carteira;

/// <summary>Reajustes pendentes de um mesmo processo; sem protocolo, um grupo por obra.</summary>
public sealed record GrupoDeReajuste(string Chave, IReadOnlyList<MedicaoAnalisada> Medicoes, ContratoAnalisado? Contrato)
{
    public decimal Pendente => Medicoes.Sum(m => m.Pendente);

    public bool ReajusteMaiorQueOContrato => Contrato?.ReajusteMaior == true;
}
