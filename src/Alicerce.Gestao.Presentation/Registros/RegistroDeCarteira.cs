using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Application.Contratos.Carteira;
using Alicerce.Gestao.Application.Contratos.Painel;
using Alicerce.Gestao.Application.Contratos.Relatorio;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Presentation.Contratos.AReceber;
using Alicerce.Gestao.Presentation.Contratos.Carteira;
using Alicerce.Gestao.Presentation.Contratos.PorObra;
using Alicerce.Gestao.Presentation.Contratos.Relatorio;
using Alicerce.Gestao.Presentation.Navegacao;
using Microsoft.Extensions.DependencyInjection;

namespace Alicerce.Gestao.Presentation.Registros;

public static class RegistroDeCarteira
{
    public static IServiceCollection AddTelasCarteira(this IServiceCollection servicos) => servicos
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela(
            "carteira", usuario => new CarteiraViewModel(
                p.GetRequiredService<ILeitorDoPainelDeContratos>(),
                p.GetRequiredService<ILeitorDoMapaDoCeara>(),
                usuario.Pode(Telas.PorObra, NivelAcesso.Ver))))
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela(
            "acompanhamento", _ => new AcompanhamentoViewModel(new(
                p.GetRequiredService<ILeitorDoAcompanhamento>(),
                p.GetRequiredService<ILeitorDeDocumentosDaMedicao>(),
                p.GetRequiredService<ILeitorDaAtualizacaoDoErp>(),
                p.GetRequiredService<IPedidoDeAtualizacaoDoErp>(),
                p.GetRequiredService<IConsultaNoSuite>(),
                p.GetRequiredService<TimeProvider>()))))
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela(
            "acompanhamento/relatorio", _ => new RelatorioViewModel(
                p.GetRequiredService<ILeitorDoRelatorioDeMedicoes>(),
                p.GetRequiredService<ILeitorDeDocumentosDaMedicao>())))
        .AddTransient<IModuloDeTela>(p => new ModuloDeTela(
            "porobra", _ => new PorObraViewModel(p.GetRequiredService<ILeitorDoPainelDeContratos>())));
}
