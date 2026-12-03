namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

public sealed record LinhaDaTabelaDeSemanas(
    string Semana, string Entradas, string Saidas, string SaldoNoErp, string Cenario);
