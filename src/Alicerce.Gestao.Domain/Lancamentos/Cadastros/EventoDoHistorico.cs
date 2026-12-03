namespace Alicerce.Gestao.Domain.Lancamentos.Cadastros;

/// <param name="Quando">Instante em UTC; é convertido só na exibição.</param>
public sealed record EventoDoHistorico(DateTimeOffset Quando, string Usuario, string Texto);
