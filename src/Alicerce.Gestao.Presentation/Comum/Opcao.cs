namespace Alicerce.Gestao.Presentation.Comum;

/// <summary>Um item de lista de escolha. Chave nula é o "todos".</summary>
public sealed record Opcao(string? Chave, string Rotulo);
