using System.Text.Json;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Contratos.AReceber;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using Alicerce.Gestao.Infrastructure.Contratos.AReceber;
using Alicerce.Gestao.Presentation.Contratos.AReceber;
using Alicerce.Gestao.Presentation.Contratos.Painel;

namespace Alicerce.Gestao.Presentation.Tests;

/// <summary>
/// Medições a receber, comparadas com o que o <c>montar</c> original da web escreve sobre dados sintéticos
/// (tests/Paridade/gerar-acompanhamento.mjs), passando pelo mapeamento de produção.
/// </summary>
public class ParidadeDoAcompanhamentoTests
{
    private static readonly JsonElement Arquivo =
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dados", "acompanhamento.json"))).RootElement;

    private static JsonElement Web => Arquivo.GetProperty("web");

    private static string T(JsonElement e, string nome) => e.GetProperty(nome).GetString()!;

    private static List<JsonElement> Itens(JsonElement e, string nome) => [.. e.GetProperty(nome).EnumerateArray()];

    private static List<string> Textos(JsonElement e, string nome) => [.. Itens(e, nome).Select(v => v.GetString()!)];

    private static async Task<AcompanhamentoViewModel> Abrir(SuiteFalso? suite = null)
    {
        var fontes = new Fontes();
        var tela = new AcompanhamentoViewModel(new(fontes, fontes, fontes, fontes, suite ?? new SuiteFalso(), TimeProvider.System));
        await tela.AtivarAsync();
        Assert.Null(tela.Erro);
        foreach (var secao in tela.Quadros.SelectMany(q => q.Secoes))
        {
            secao.Aberta = true;
        }

        return tela;
    }

    private static List<ItemDeContratos> Cartoes(QuadroDaEsteira quadro) => [.. quadro.Secoes.SelectMany(s => s.Cartoes)];

    private static string LinhaDois(ItemDeContratos c) =>
        c.Etiquetas.Count > 0 ? $"{c.Etiquetas[0].Texto} {c.Subtitulo}" : c.Subtitulo;

    [Fact]
    public async Task Cabecalho_e_indicadores()
    {
        var tela = await Abrir();

        Assert.Equal(T(Web, "manchete"), tela.Manchete);
        Assert.Equal(T(Web, "carimbo"), tela.Carimbo);
        foreach (var (web, indicador) in Itens(Web, "cartoes").Zip(tela.Indicadores))
        {
            Assert.Equal(T(web, "rot"), indicador.Rotulo);
            Assert.Equal(T(web, "val"), indicador.Valor);
            if (indicador.TemLegendas)
            {
                Assert.Equal<string>(Textos(web, "legendas"), indicador.Legendas.Select(l => l.Rotulo).ToList());
            }
            else
            {
                Assert.Equal(T(web, "ctx"), indicador.Cartao.Contexto);
            }
        }
    }

    [Fact]
    public async Task Esteira()
    {
        var tela = await Abrir();

        Assert.Equal(T(Web, "esteira"), tela.TituloDaEsteira);
        var quadros = Itens(Web, "quadros");
        Assert.Equal(quadros.Count, tela.Quadros.Count);
        foreach (var (web, quadro) in quadros.Zip(tela.Quadros))
        {
            Assert.Equal((T(web, "nome"), T(web, "valor"), T(web, "quantidade")), (quadro.Nome, quadro.Valor, quadro.Quantidade));
            Assert.Equal(
                Itens(web, "secoes").Select(s => (T(s, "nome"), T(s, "resumo"))),
                quadro.Secoes.Where(s => s.TemNome).Select(s => (s.Nome, s.Resumo)));
            Assert.Equal(
                Itens(web, "cartoes").Select(c => (T(c, "titulo"), T(c, "valor"), T(c, "sub"))),
                Cartoes(quadro).Select(c => (c.Titulo, c.Valor, LinhaDois(c))));
            Assert.Equal(T(web, "pagos"), quadro.Pagos);
        }
    }

    [Fact]
    public async Task Listas()
    {
        var tela = await Abrir();
        var atualizacoes = Web.GetProperty("atualizacoes");

        Assert.Equal(T(atualizacoes, "sub"), tela.SubtituloDasAtualizacoes);
        Assert.Equal<string>(Textos(atualizacoes, "dias"), tela.Atualizacoes.Select(d => d.Titulo).ToList());
        var eventos = tela.Atualizacoes.SelectMany(d => d.Itens).ToList();
        foreach (var (web, item) in Itens(atualizacoes, "eventos").Zip(eventos))
        {
            Assert.Equal((T(web, "titulo"), T(web, "quando")), (item.Titulo, item.Complemento));
            Assert.Equal<string>(Textos(web, "linhas"), item.Subtitulo.Split('\n').ToList());
            Assert.Equal(web.GetProperty("andamento").GetBoolean(), item.Cor == CoresDeContratos.Recebido);
        }

        var recebimentos = Web.GetProperty("recebimentos");
        Assert.Equal(T(recebimentos, "sub"), tela.SubtituloDosRecebimentos);
        Assert.Equal(
            Itens(recebimentos, "linhas").Select(l => ($"{T(l, "data")} · {T(l, "obra")}", T(l, "fonte"), T(l, "valor"))),
            tela.Recebimentos.Select(r => (r.Titulo, r.Subtitulo, r.Valor)));

        var contratos = Web.GetProperty("contratos");
        Assert.Equal(T(contratos, "titulo"), tela.TituloDosContratos);
        Assert.Equal(
            Itens(contratos, "linhas").Select(l => (T(l, "nome"), T(l, "valor"))),
            tela.Contratos.Select(c => (c.Titulo, c.Valor)));
        Assert.Equal(T(Web, "mensal"), tela.TituloDoMensal);
    }

    [Fact]
    public async Task Fichas_das_medicoes_e_dos_processos()
    {
        var tela = await Abrir();

        foreach (var web in Itens(Web, "fichas"))
        {
            var quadro = tela.Quadros[web.GetProperty("quadro").GetInt32()];
            Cartoes(quadro)[web.GetProperty("cartao").GetInt32()].TocarCommand.Execute(null);
            await tela.Documentos;
            var ficha = tela.Ficha!;

            Assert.Equal((T(web, "titulo"), T(web, "sub")), (ficha.Titulo, ficha.Subtitulo));
            Assert.StartsWith(T(web, "aviso"), ficha.Aviso);
            Assert.Equal(
                Itens(web, "marcos").Select(m => (T(m, "nome"), T(m, "nota"), m.GetProperty("feito").GetBoolean(), m.GetProperty("atual").GetBoolean())),
                ficha.Marcos.Select(m => (m.Nome, m.Nota, m.Feito, m.Atual)));
            Assert.Equal(
                Itens(web, "datas").Select(d => (T(d, "rotulo"), T(d, "valor"))),
                ficha.Datas.Select(d => (d.Rotulo, d.Valor.Replace("sem data · ", "sem data ") + d.Nota)));

            if (ficha.Blocos.Count == 2)
            {
                foreach (var nota in ficha.Blocos[0].Linhas)
                {
                    Assert.Contains(nota.Valor, T(web, "nf"));
                    Assert.Contains(nota.Subtitulo, T(web, "nf"));
                }

                foreach (var recebimento in ficha.Blocos[1].Linhas)
                {
                    Assert.Contains(recebimento.Valor, T(web, "rec"));
                    Assert.Contains(recebimento.Subtitulo, T(web, "rec"));
                }
            }
            else
            {
                Assert.Equal(
                    web.GetProperty("linhas").EnumerateArray().Select(l => (l[0].GetString(), l[1].GetString(), l[2].GetString())),
                    ficha.Blocos[0].Linhas.Select(l => ((string?)l.Titulo, (string?)l.Subtitulo, (string?)l.Valor)));
            }

            tela.Voltar();
        }
    }

    [Fact]
    public async Task Reajustes_pagos_abrem_a_lista_e_o_processo_com_volta()
    {
        var tela = await Abrir();
        var web = Web.GetProperty("pagos");

        tela.Quadros[^1].AbrirPagos!.Execute(null);

        Assert.Equal((T(web, "titulo"), T(web, "sub")), (tela.Ficha!.Titulo, tela.Ficha.Subtitulo));
        var linhas = tela.Ficha.Blocos[0].Linhas;
        Assert.Equal(
            web.GetProperty("linhas").EnumerateArray().Select(l => (l[0].GetString(), l[1].GetString())),
            linhas.Select(l => ((string?)(l.Titulo + l.Subtitulo), (string?)l.Valor)));

        linhas[0].TocarCommand.Execute(null);
        Assert.Equal("← Voltar à lista", tela.RotuloDeVoltar);
        Assert.True(tela.Voltar());
        Assert.Equal("Reajustes pagos", tela.Ficha!.Titulo);
        Assert.True(tela.Voltar());
        Assert.False(tela.FichaAberta);
    }

    [Fact]
    public async Task Processo_com_protocolo_leva_o_numero_para_o_Suite()
    {
        var suite = new SuiteFalso();
        var tela = await Abrir(suite);
        var processo = Cartoes(tela.Quadros[^1]).First(c => c.Etiquetas.Count == 0);

        processo.TocarCommand.Execute(null);
        tela.Ficha!.Acao!.Execute(null);

        Assert.StartsWith("R-", suite.Aberto!.Value.Protocolo);
        Assert.StartsWith("https://suite.ce.gov.br/consultar-processo/", suite.Aberto.Value.Endereco.ToString());
        Assert.NotEmpty(tela.Ficha.Mensagem);
    }

    private sealed class Fontes
        : ILeitorDoAcompanhamento, ILeitorDeDocumentosDaMedicao, ILeitorDaAtualizacaoDoErp, IPedidoDeAtualizacaoDoErp
    {
        public Task<Resultado<DadosDoAcompanhamento>> ObterAsync(CancellationToken cancelamento) =>
            Task.FromResult(Resultado<DadosDoAcompanhamento>.Ok(AcompanhamentoApi.Mapear(
                Arquivo.GetProperty("dados").Deserialize(JsonDoAcompanhamento.Default.AcompanhamentoDto)!)));

        public Task<Resultado<IReadOnlyList<NotaFiscalDaMedicao>>> NotasAsync(int medicao, CancellationToken cancelamento) =>
            Task.FromResult(Resultado<IReadOnlyList<NotaFiscalDaMedicao>>.Ok(
                [.. Itens(Arquivo, "notas").Select(n => new NotaFiscalDaMedicao(
                    T(n, "numero"), T(n, "regra"), DateOnly.Parse(T(n, "data")), n.GetProperty("valor").GetDecimal(),
                    n.GetProperty("liquido").GetDecimal(), n.GetProperty("aberto").GetDecimal(),
                    n.GetProperty("texto").GetString(), n.GetProperty("empenho").GetString()))]));

        public Task<Resultado<IReadOnlyList<RecebimentoNoErp>>> RecebimentosAsync(int medicao, CancellationToken cancelamento) =>
            Task.FromResult(Resultado<IReadOnlyList<RecebimentoNoErp>>.Ok(
                [.. Itens(Arquivo, "recebimentos").Select(r => new RecebimentoNoErp(
                    DateOnly.Parse(T(r, "data")), r.GetProperty("valor").GetDecimal(), T(r, "fonte"), T(r, "base"),
                    T(r, "titulo"), T(r, "historico")))]));

        public Task<Resultado<EstadoDaAtualizacao>> ObterEstadoAsync(CancellationToken cancelamento) =>
            Task.FromResult(Resultado<EstadoDaAtualizacao>.Ok(new(null, false, null)));

        public Task<Resultado<EstadoDaAtualizacao>> PedirAsync(CancellationToken cancelamento) =>
            ObterEstadoAsync(cancelamento);
    }
}
