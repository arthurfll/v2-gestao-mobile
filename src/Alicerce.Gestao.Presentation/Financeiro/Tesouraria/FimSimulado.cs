using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Uma obra com término simulado.</summary>
public sealed record FimSimulado(string Texto, IRelayCommand Remover);
