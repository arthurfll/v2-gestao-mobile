using System.Windows.Input;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;
using Alicerce.Gestao.Domain.Lancamentos.Obras;

namespace Alicerce.Gestao.Presentation.Lancamentos.Obras;

public sealed class LinhaDeObraCadastrada(ObraCadastrada obra, bool podeEditar, ICommand abrir)
{
    public ICommand Abrir => abrir;

    public bool PodeEditar => podeEditar;

    public string Contrato => obra.Contrato;

    public string Nome => obra.Nome;

    public bool Inativa => !obra.Ativa;

    public bool CriadaPeloRobo => !string.IsNullOrEmpty(obra.ConferirRobo);

    public string? Conferir => obra.ConferirRobo;

    public string Codigo => $"Código: {obra.Codigo ?? "—"}";

    public IReadOnlyList<CentroDeCusto> Centros => obra.Centros;

    public bool SemCentro => obra.Centros.Count == 0 && obra.Ativa;

    public bool SemCentroNeutro => obra.Centros.Count == 0 && !obra.Ativa;

    public bool VariosCentros => obra.Centros.Count > 1;

    public string Principal => VariosCentros ? $"Principal: {obra.Centros[0].Nome}" : string.Empty;

    public string Orgao => RotulosDeObra.Orgao(obra.Orgao);

    public string Regra => RotulosDeObra.Regra(obra);

    public string Robo => obra.Automacao ? "Robô SOP: sim" : "Robô SOP: manual";

    public string Descricao => $"{Nome}, {Contrato}{(Inativa ? ", inativa" : string.Empty)}{(SemCentro ? ", sem centro de custo" : string.Empty)}";
}
