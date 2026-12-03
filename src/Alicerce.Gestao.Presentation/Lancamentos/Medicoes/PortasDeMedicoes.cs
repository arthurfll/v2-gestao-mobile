using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Lancamentos.Medicoes;

/// <summary>O que a tela de medições usa.</summary>
/// <param name="Espera">Pausa depois da última digitação antes de pedir a prévia (350 ms na web).</param>
public sealed record PortasDeMedicoes(
    ILeitorDeApoioDeMedicoes Apoio, ILeitorDeMedicoes Leitor, ICalculadoraDeRetencao Calculadora, IGravadorDeMedicao Gravador,
    IIgnoradorDeObraDoRobo Ignorador, IConferenciaDaMigracao Conferencia, IDialogos Dialogos, TimeProvider Relogio, TimeSpan Espera);
