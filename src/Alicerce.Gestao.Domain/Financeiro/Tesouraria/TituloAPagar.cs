namespace Alicerce.Gestao.Domain.Financeiro.Tesouraria;

/// <summary>Título em aberto no ERP, vencido ou a vencer até o fim da semana 13.</summary>
/// <param name="Divida">Parcela de empréstimo ou financiamento.</param>
public sealed record TituloAPagar(
    DateOnly Data, string Credor, decimal Valor, string Grupo, string Obra, string Erp, string Historico, bool Divida);
