using Alicerce.Gestao.Application.Contratos.AReceber;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

public sealed record PortasDoAcompanhamento(
    ILeitorDoAcompanhamento Leitor, ILeitorDeDocumentosDaMedicao Documentos, ILeitorDaAtualizacaoDoErp Atualizacao,
    IPedidoDeAtualizacaoDoErp Pedido, IConsultaNoSuite Suite, TimeProvider Relogio);
