namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>
/// Simulação "obra terminando" (02/10/2026): o gasto da obra sai da média <c>DiasDePagamento</c> dias depois de
/// <c>Data</c> (fornecedores, folha e rescisões ainda são pagos depois do fim da obra; prazo médio no Sinalize:
/// 25 dias) e, se <c>SemReceita</c> for verdadeiro, a medição sai a partir de <c>Data</c>.
/// </summary>
public sealed record FimDeObra(string Obra, DateOnly Data, bool TiraMedicao, int DiasDePagamento, decimal Desmobilizacao);
