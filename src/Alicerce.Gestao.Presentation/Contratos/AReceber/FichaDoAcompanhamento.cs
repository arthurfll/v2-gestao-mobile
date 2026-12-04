using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <summary>A gaveta da web: aberta por cima da tela, com voltar.</summary>
public sealed partial class FichaDoAcompanhamento : ObservableObject
{
    public required string Titulo { get; init; }

    public string Subtitulo { get; init; } = string.Empty;

    public string Aviso { get; init; } = string.Empty;

    public IReadOnlyList<MarcoDaLinha> Marcos { get; init; } = [];

    public string TituloDasDatas { get; init; } = "Datas";

    public IReadOnlyList<DataDaFicha> Datas { get; init; } = [];

    public IReadOnlyList<BlocoDaFicha> Blocos { get; init; } = [];

    public string Observacao { get; init; } = string.Empty;

    public string RotuloDaAcao { get; init; } = string.Empty;

    public ICommand? Acao { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMensagem))]
    public partial string Mensagem { get; set; } = string.Empty;

    public bool TemSubtitulo => Subtitulo.Length > 0;

    public bool TemAviso => Aviso.Length > 0;

    public bool TemMarcos => Marcos.Count > 0;

    public bool TemDatas => Datas.Count > 0;

    public bool TemObservacao => Observacao.Length > 0;

    public bool TemAcao => RotuloDaAcao.Length > 0;

    public bool TemMensagem => Mensagem.Length > 0;
}
