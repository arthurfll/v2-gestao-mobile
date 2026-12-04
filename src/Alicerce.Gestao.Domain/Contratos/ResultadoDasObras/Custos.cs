namespace Alicerce.Gestao.Domain.Contratos.ResultadoDasObras;

/// <summary>Gasto de um conjunto de centros num período, por categoria (<c>custos</c> e <c>custoObra</c>).</summary>
public sealed class Custos
{
    private readonly Dictionary<string, decimal> _porCategoria = [];
    private readonly Dictionary<string, OrderedDictionary<string, decimal>> _tipos = [];

    public decimal this[string categoria] => _porCategoria.GetValueOrDefault(categoria);

    /// <summary>Soma das categorias de custo da obra.</summary>
    public decimal Total { get; private set; }

    /// <summary>Imposto pós-faturamento lançado nas notas.</summary>
    public decimal ImpostoLancado { get; private set; }

    /// <summary>Pós-faturamento estimado ainda sem nota (só na Econômica).</summary>
    public decimal ImpostoProvisionado { get; private set; }

    public decimal Retido { get; private set; }

    /// <summary>Parte do retido calculada pela regra da obra.</summary>
    public decimal RetidoPelaRegra { get; private set; }

    public decimal Proprio => this[CategoriaDeGasto.Proprio];

    public decimal Impostos => this[CategoriaDeGasto.Impostos];

    public decimal Adiantamento => this[CategoriaDeGasto.Adiantamento];

    /// <summary>Tipos de gasto de uma categoria, na ordem em que apareceram.</summary>
    public IEnumerable<KeyValuePair<string, decimal>> Tipos(string categoria) =>
        _tipos.TryGetValue(categoria, out var tipos) ? tipos : [];

    internal void Somar(string categoria, string tipo, decimal valor)
    {
        _porCategoria[categoria] = this[categoria] + valor;
        var tipos = Detalhar(categoria);
        tipos[tipo] = tipos.GetValueOrDefault(tipo) + valor;
    }

    internal void SomarImpostoLancado(decimal valor) => ImpostoLancado += valor;

    internal void Fechar() => Total = CategoriaDeGasto.Todas.Sum(c => this[c.Chave]);

    /// <summary>Soma ao custo o que foi retido na nota e a provisão do pós-faturamento.</summary>
    internal void AcrescentarImpostos(decimal provisao, decimal retido, decimal retidoPelaRegra, string textoDaProvisao)
    {
        ImpostoProvisionado = provisao;
        Retido = retido;
        RetidoPelaRegra = retidoPelaRegra;
        _porCategoria[CategoriaDeGasto.Impostos] = Impostos + provisao + retido;
        Total += provisao + retido;
        var tipos = Detalhar(CategoriaDeGasto.Impostos);
        if (retido - retidoPelaRegra > 0)
        {
            tipos["Retido na nota (ISS, INSS, IR)"] = retido - retidoPelaRegra;
        }

        if (retidoPelaRegra > 0)
        {
            tipos["Retido pela regra da obra (ainda não informado na medição)"] = retidoPelaRegra;
        }

        if (provisao > 0)
        {
            tipos[textoDaProvisao] = provisao;
        }
    }

    private OrderedDictionary<string, decimal> Detalhar(string categoria)
    {
        if (!_tipos.TryGetValue(categoria, out var tipos))
        {
            _tipos[categoria] = tipos = [];
        }

        return tipos;
    }
}
