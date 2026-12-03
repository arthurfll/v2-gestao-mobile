namespace Alicerce.Gestao.App.Navegacao;

/// <summary>Liga o ViewModel de uma tela à página que o desenha.</summary>
public sealed record VisaoDeTela(Type ViewModel, Func<View> Criar);
