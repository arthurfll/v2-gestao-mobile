using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Domain.Tests;

public class UsuarioTests
{
    private static Usuario Criar(string perfil = "X", bool superadmin = false, string email = "a@exemplo.com") => new(
        "Nome", email, perfil, superadmin, EtapaLogin.Ok, EscopoObras.Todas,
        new Dictionary<string, NivelAcesso> { [Telas.Saldo] = NivelAcesso.Ver });

    [Theory]
    [InlineData(Telas.Saldo, NivelAcesso.Ver, true)]
    [InlineData(Telas.Saldo, NivelAcesso.Lancar, false)]
    [InlineData(Telas.Folha, NivelAcesso.Ver, false)]
    public void Pode_compara_o_nivel_da_tela(string tela, NivelAcesso nivel, bool esperado) =>
        Assert.Equal(esperado, Criar().Pode(tela, nivel));

    [Fact]
    public void Superadmin_ve_a_pagina_de_usuarios_mesmo_sem_permissao_no_perfil()
    {
        var pagina = new Pagina("admin/usuarios", "Usuários", Telas.Usuarios, NivelAcesso.Lancar);

        Assert.True(pagina.LiberadaPara(Criar(superadmin: true)));
        Assert.False(pagina.LiberadaPara(Criar()));
    }

    [Fact]
    public void Pagina_so_do_administrador_exige_o_perfil_ADMIN()
    {
        var pagina = new Pagina("admin/filtros", "Filtros", Telas.Usuarios, NivelAcesso.Lancar, SomenteAdministrador: true);

        Assert.False(pagina.LiberadaPara(Criar(superadmin: true)));
        Assert.True(pagina.LiberadaPara(Criar(perfil: "ADMIN", superadmin: true)));
    }

    [Fact]
    public void Identidade_ignora_caixa_e_espacos_do_email_e_muda_com_o_perfil()
    {
        Assert.Equal(Criar().Identidade, Criar(email: " A@Exemplo.com ").Identidade);
        Assert.NotEqual(Criar().Identidade, Criar(perfil: "Y").Identidade);
    }
}
