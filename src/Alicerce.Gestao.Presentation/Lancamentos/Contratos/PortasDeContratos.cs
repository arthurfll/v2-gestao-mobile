using Alicerce.Gestao.Application.Lancamentos.Contratos;
using Alicerce.Gestao.Application.Lancamentos.Obras;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Lancamentos.Contratos;

public sealed record PortasDeContratos(
    ILeitorDeContratos Leitor, IGravadorDeContrato Gravador, IGravadorDeAditivo Aditivos, IGravadorDeVinculos Vinculos,
    ILeitorDeCentrosDeCusto Centros, IDialogos Dialogos);
