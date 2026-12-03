using Alicerce.Gestao.Application.Lancamentos.Medicoes;
using Alicerce.Gestao.Application.Lancamentos.Obras;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Lancamentos.Obras;

public sealed record PortasDeObras(
    ILeitorDeApoioDeMedicoes Apoio, ILeitorDeCentrosDeCusto Centros, IGravadorDeObra Gravador, IDialogos Dialogos);
