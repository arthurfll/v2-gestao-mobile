using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.Tesouraria;

/// <summary>Uma opção de um controle segmentado.</summary>
public sealed record Ficha(string Rotulo, bool Marcada, IRelayCommand Escolher)
{
    public string Descricao => Marcada ? $"{Rotulo}, escolhido" : Rotulo;
}
