namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

public sealed record NotaDeBloco(string Texto, TipoDeNota Tipo) : BlocoDaMemoria;
