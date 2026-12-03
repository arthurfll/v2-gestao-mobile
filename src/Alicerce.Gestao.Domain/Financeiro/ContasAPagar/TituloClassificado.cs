namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <param name="Credor">Chave do fornecedor: raiz do CNPJ (junta filiais e nomes diferentes nos dois ERPs), CPF ou,
/// sem documento, o nome.</param>
public sealed record TituloClassificado(Titulo Titulo, bool Divida, string Prioridade, string Credor) : ILinhaDeTitulo;
