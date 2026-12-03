using Alicerce.Gestao.Application.Navegacao;
using Alicerce.Gestao.Domain.Autenticacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Application.Tests;

public class MenuTests
{
    private static MontadorDeMenu Montador() =>
        new ServiceCollection().AddMenu().BuildServiceProvider().GetRequiredService<MontadorDeMenu>();

    [Fact]
    public void Areas_sem_pagina_liberada_somem_e_a_ordem_e_a_da_web()
    {
        var usuario = Usuarios.Criar(
            permissoes: [(Telas.Saldo, NivelAcesso.Ver), (Telas.Inicio, NivelAcesso.Ver)]);

        var menu = Montador().Montar(usuario);

        Assert.Equal(["Início", "Lançamentos"], menu.Select(a => a.Nome));
        Assert.Equal(["Saldo bancário", "Estoque das obras"], menu[1].Paginas.Select(p => p.Titulo));
    }

    [Fact]
    public void Usuario_sem_permissao_nao_ve_area_alguma() => Assert.Empty(Montador().Montar(Usuarios.Criar()));

    [Fact]
    public void Administracao_exige_nivel_de_lancamento()
    {
        var usuario = Usuarios.Criar(permissoes: (Telas.Usuarios, NivelAcesso.Ver));

        Assert.Empty(Montador().Montar(usuario));
    }
}
