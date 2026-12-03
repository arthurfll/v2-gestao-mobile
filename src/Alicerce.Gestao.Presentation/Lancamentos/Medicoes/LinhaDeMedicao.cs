using System.Globalization;
using System.Windows.Input;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Medicoes;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

public sealed class LinhaDeMedicao(MedicaoDaLista m, ICommand abrir)
{
    public ICommand Abrir => abrir;

    public int Id => m.Id;

    public string Obra => m.Obra;

    public string Contrato => string.IsNullOrEmpty(m.CodigoObra) ? m.Contrato : $"{m.Contrato} · {m.CodigoObra}";

    public string Identificacao => $"{TextosDeMedicao.Competencia(m.Competencia)} · BM {m.Bm?.ToString(CultureInfo.InvariantCulture) ?? "—"}";

    public bool Reajuste => m.Tipo == TipoDeMedicao.Reajuste;

    public string Valor => Formato.Reais(m.Valor);

    public string Retencao => m.Retencao is { } r ? Formato.Reais(r) : "falta";

    public bool SemRetencao => m.Retencao is null;

    public string Liquido => Formato.Reais(m.Liquido);

    public string Status => m.Status;

    public bool Protocolada => m.Protocolada;

    public string? StatusDoProcesso => m.StatusProcesso;

    public bool TemStatusDoProcesso => !string.IsNullOrEmpty(m.StatusProcesso);

    public bool FaltaLancarNoErp => m.FaltaLancarNoErp;

    public string Protocolo => string.IsNullOrEmpty(m.Protocolo) ? string.Empty
        : m.Protocolo + (m.Tramitacao is { } t ? $" · movimentou {Formato.Data(t)}" : string.Empty);

    public bool TemProtocolo => !string.IsNullOrEmpty(m.Protocolo);

    public bool Pendente => m.Pendente > 0;

    public string AReceber => m.Pendente > 0 ? Formato.Reais(m.Pendente) : "recebida";

    public string Prazo => m.Pendente <= 0 ? string.Empty : m.Faixa switch
    {
        FaixaAReceber.Reajuste => "reajuste (incerto)",
        FaixaAReceber.Ate30 => "até 30 dias",
        _ => "até 60 dias",
    };

    public string Descricao => $"{Obra}, {Identificacao}{(Reajuste ? ", reajuste" : string.Empty)}, a receber {AReceber}";
}
