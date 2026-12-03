namespace Alicerce.Gestao.Application.Cache;

/// <summary>O que cada escrita pode deixar desatualizado (DEPENDENCIAS, frontend/src/api.ts).</summary>
public static class DependenciasDeEscrita
{
    private static readonly (string Prefixo, string[] Consultas)[] Regras =
    [
        ("/api/estoque", ["/api/estoque", "/api/tesouraria", "/api/resultado"]),
        // Contas a Pagar usa saldos/limites e pendências de medição: depende de saldo e de medições.
        ("/api/saldo", ["/api/saldo", "/api/tesouraria", "/api/painel/inicio", "/api/contaspagar"]),
        ("/api/medicoes", ["/api/medicoes", "/api/resultado", "/api/acompanhamento", "/api/painel/inicio",
            "/api/painel/contratos", "/api/tesouraria", "/api/folha", "/api/contaspagar"]),
        ("/api/contratos", ["/api/contratos", "/api/painel/contratos", "/api/resultado", "/api/painel/inicio"]),
        ("/api/admin/filtros", ["/api/admin/filtros", "/api/tesouraria", "/api/contaspagar", "/api/fluxo",
            "/api/folha", "/api/resultado", "/api/painel/inicio"]),
    ];

    // POSTs que são leitura (consulta/cálculo) ou só enfileiram a leitura do ERP.
    private static readonly string[] PostsDeLeitura =
        ["/api/medicoes/calcular", "/api/base/consulta", "/api/atualizacao"];

    public static IReadOnlyList<string> De(string caminhoEscrito)
    {
        var caminho = SemQuery(caminhoEscrito);
        if (caminho.StartsWith("/api/auth/", StringComparison.Ordinal)
            || caminho.EndsWith("/exportar", StringComparison.Ordinal)
            || PostsDeLeitura.Contains(caminho))
        {
            return [];
        }

        return Regras.FirstOrDefault(r => Corresponde(caminho, r.Prefixo)).Consultas ?? [];
    }

    /// <summary>/api/x casa com /api/x e /api/x/..., ignorando a query.</summary>
    public static bool Corresponde(string caminho, string prefixo)
    {
        var baseDoCaminho = SemQuery(caminho);
        return baseDoCaminho == prefixo || baseDoCaminho.StartsWith(prefixo + "/", StringComparison.Ordinal);
    }

    private static string SemQuery(string caminho) => caminho.Split('?')[0];
}
