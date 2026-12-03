using System.Globalization;
using System.Text;

namespace Alicerce.Gestao.Domain.Contratos.Carteira;

public static class NomeDeMunicipio
{
    /// <summary>Sem acentos e em maiúsculas (<c>norm</c>, frontend/src/paginas/contratos/carteira.ts).</summary>
    public static string Normalizar(string nome)
    {
        var limpo = new StringBuilder(nome.Length);
        foreach (var letra in nome.Normalize(NormalizationForm.FormD))
        {
            if (letra is < '̀' or > 'ͯ')
            {
                limpo.Append(letra);
            }
        }

        return limpo.ToString().ToUpper(CultureInfo.InvariantCulture);
    }
}
