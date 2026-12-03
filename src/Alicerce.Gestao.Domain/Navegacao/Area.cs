namespace Alicerce.Gestao.Domain.Navegacao;

public sealed record Area(string Nome, string Icone, TipoDeArea Tipo, IReadOnlyList<Pagina> Paginas);
