using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

/// <summary>Nota do ERP sem medição no site.</summary>
public sealed class NotaPendente(NotaSemMedicao n, bool podeEditar, ICommand cadastrar)
{
    public ICommand Cadastrar => cadastrar;

    public bool PodeEditar => podeEditar;

    public bool TemContrato => n.ContratoId is > 0;

    public bool SemContrato => podeEditar && !TemContrato;

    public string Nota => $"NF {n.Numero}";

    public string Data => Formato.Data(n.Data) + (string.IsNullOrEmpty(n.Empenho) ? string.Empty : $" · empenho {n.Empenho}");

    public string Obra => n.Obra ?? "obra não identificada";

    public string Contrato => n.Contrato ?? "centro sem contrato no site";

    public string Medicao => TextosDeMedicao.DetalheDaNota(n);

    public string? Texto => n.Texto;

    public bool TemTexto => !string.IsNullOrEmpty(n.Texto);

    public string Valores => $"Bruto {Formato.Reais(n.Valor)} · "
        + (n.Aberto > 0.005m ? $"a receber {Formato.Reais(n.Aberto)}" : "recebida");
}
