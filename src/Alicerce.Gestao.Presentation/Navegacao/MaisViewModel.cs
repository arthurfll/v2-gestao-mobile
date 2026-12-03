using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Navegacao;

/// <summary>Áreas que não têm lugar próprio na barra, identificação do usuário e saída.</summary>
public sealed partial class MaisViewModel(IReadOnlyList<Area> areas, Usuario usuario, Sair sair, Action<Area> abrir)
{
    public string Nome => usuario.Nome;

    public string Detalhe => $"{usuario.Email} · {usuario.Perfil.ToLowerInvariant()}"
        + (usuario.Escopo == EscopoObras.Lista ? " · só as suas obras" : string.Empty);

    public IReadOnlyList<ItemDeMenu> Areas { get; } =
        [.. areas.Select(a => new ItemDeMenu(a.Nome, new RelayCommand(() => abrir(a))))];

    public bool TemAreas => Areas.Count > 0;

    [RelayCommand]
    private Task SairAsync(CancellationToken cancelamento) => sair.ExecutarAsync(cancelamento);
}
