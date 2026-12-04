namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

public sealed record LancamentoPago(int Sk, DateOnly Mes, string Grupo, string Categoria, bool Retirada, decimal Valor, string Subtipo);
