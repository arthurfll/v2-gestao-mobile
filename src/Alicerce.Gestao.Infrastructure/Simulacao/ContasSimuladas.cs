using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Infrastructure.Simulacao;

public static class ContasSimuladas
{
    public const string Senha = "Demonstracao123";

    private static readonly string[] TodasAsTelas =
    [
        Telas.Inicio, Telas.Tesouraria, Telas.FluxoCaixa, Telas.ContasPagar, Telas.Folha, Telas.Carteira,
        Telas.AReceber, Telas.PorObra, Telas.Resultado, Telas.Compras, Telas.Saldo, Telas.Medicoes, Telas.Obras,
        Telas.Contratos, Telas.Conferencia, Telas.Usuarios, Telas.DadosPessoais,
    ];

    public static IReadOnlyList<ContaSimulada> Todas { get; } =
    [
        Conta("admin@exemplo.com", "Administração Fictícia", "ADMIN", "vê tudo",
            TodasAsTelas.ToDictionary(t => t, _ => NivelAcesso.Lancar), superadmin: true),
        Conta("financeiro@exemplo.com", "Financeiro Fictício", "FINANCEIRO", "financeiro e saldo bancário",
            new()
            {
                [Telas.Inicio] = NivelAcesso.Ver,
                [Telas.Tesouraria] = NivelAcesso.Ver,
                [Telas.FluxoCaixa] = NivelAcesso.Ver,
                [Telas.ContasPagar] = NivelAcesso.Ver,
                [Telas.Folha] = NivelAcesso.Ver,
                [Telas.Saldo] = NivelAcesso.Lancar,
            }),
        Conta("obras@exemplo.com", "Engenharia Fictícia", "ENGENHARIA", "contratos e medições, só suas obras",
            new()
            {
                [Telas.Carteira] = NivelAcesso.Ver,
                [Telas.PorObra] = NivelAcesso.Ver,
                [Telas.Medicoes] = NivelAcesso.Lancar,
            },
            escopo: EscopoObras.Lista),
        Conta("novo@exemplo.com", "Primeiro Acesso Fictício", "DIRETORIA", "primeiro acesso, troca de senha",
            new() { [Telas.Inicio] = NivelAcesso.Ver, [Telas.Compras] = NivelAcesso.Ver },
            etapa: EtapaLogin.TrocarSenha),
    ];

    private static ContaSimulada Conta(
        string email, string nome, string perfil, string descricao, Dictionary<string, NivelAcesso> permissoes,
        bool superadmin = false, EtapaLogin etapa = EtapaLogin.Ok, EscopoObras escopo = EscopoObras.Todas) =>
        new(new Usuario(nome, email, perfil, superadmin, etapa, escopo, permissoes), descricao);
}
