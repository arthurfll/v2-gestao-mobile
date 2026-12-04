namespace Alicerce.Gestao.Presentation.Comum;

/// <summary>Aviso exibido na entrada sobre o ambiente; nulo quando não há o que avisar.</summary>
/// <param name="DadosFicticios">Só o modo demonstração: um aviso por si não diz que os números são inventados.</param>
public sealed record AvisoDeAmbiente(string? Texto, bool DadosFicticios = false);
