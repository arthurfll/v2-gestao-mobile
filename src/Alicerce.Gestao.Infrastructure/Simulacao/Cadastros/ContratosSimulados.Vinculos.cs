using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Application.Lancamentos.Contratos;
using Alicerce.Gestao.Domain.Autenticacao;
using Alicerce.Gestao.Domain.Lancamentos.Contratos;

namespace Alicerce.Gestao.Infrastructure.Simulacao.Cadastros;

/// <summary>Aditivos, centros e cidades. Nada é apagado: remover é inativar, e só o Super Admin pode.</summary>
internal sealed partial class ContratosSimulados : IGravadorDeAditivo, IGravadorDeVinculos
{
    public Task<Resultado<bool>> IncluirAsync(int contrato, DadosDoAditivo aditivo, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Contratos);
                if (aditivo.Numero < 0 || aditivo.Descricao?.Length > 300)
                {
                    throw CadastrosEmMemoria.Invalido("Dados inválidos: aditivo");
                }

                var k = base_.Contrato(contrato);
                var valor = Math.Round(aditivo.Valor, 2, MidpointRounding.AwayFromZero);
                var descricao = CadastrosEmMemoria.Aparado(aditivo.Descricao);
                var id = base_.Proximo(base_.Contratos.SelectMany(c => c.Aditivos).Select(a => a.Id));
                k.Aditivos.Add(new(id, aditivo.Numero, aditivo.Data, valor, descricao));
                k.Historico.Add(base_.Evento("aditivo incluído: " + NomeDoAditivo(valor, descricao)));
                return true;
            },
            cancelamento);

    public Task<Resultado<bool>> RemoverAsync(int contrato, int aditivo, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Contratos);
                base_.ExigirSuperadmin(true, "Só o Super Admin pode remover um aditivo.");
                var k = base_.Contratos.FirstOrDefault(x => x.Id == contrato);
                var item = k?.Aditivos.FirstOrDefault(a => a.Id == aditivo)
                    ?? throw CadastrosEmMemoria.NaoEncontrado("Aditivo não encontrado.");
                k!.Aditivos.Remove(item);
                k.Historico.Add(base_.Evento("aditivo removido: " + NomeDoAditivo(item.Valor, item.Descricao)));
                return true;
            },
            cancelamento);

    public Task<Resultado<bool>> DefinirCentrosAsync(int contrato, IReadOnlyList<int> centros, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Contratos);
                var k = base_.Contratos.FirstOrDefault(x => x.Id == contrato) ?? throw CadastrosEmMemoria.Conflito("Conflito ao gravar.");
                var novos = centros.ToHashSet();
                base_.ExigirSuperadmin(
                    k.CentrosAtivos.Any(sk => !novos.Contains(sk)), "Só o Super Admin pode remover um centro de custo do contrato.");
                var inexistentes = novos.Where(sk => base_.DataMart.All(c => c.Sk != sk)).Order().ToList();
                if (inexistentes.Count > 0)
                {
                    throw CadastrosEmMemoria.Invalido($"Centro(s) inexistente(s): [{string.Join(", ", inexistentes)}]");
                }

                if (novos.Any(sk => base_.DonoDoCentro(sk) is { } dono && dono.Id != contrato))
                {
                    throw CadastrosEmMemoria.Conflito("Um dos centros de custo já está vinculado a outro contrato.");
                }

                Aplicar(k, k.Centros, novos, "centro de custo");
                return true;
            },
            cancelamento);

    public Task<Resultado<bool>> DefinirCidadesAsync(int contrato, IReadOnlyList<string> cidades, CancellationToken cancelamento) =>
        CadastrosEmMemoria.Executar(
            () =>
            {
                base_.Exigir(NivelAcesso.Lancar, Telas.Contratos);
                var novas = cidades.Select(c => c.Trim()).Where(c => c.Length > 0).ToHashSet(StringComparer.Ordinal);
                if (novas.Any(c => c.Length > 80))
                {
                    throw CadastrosEmMemoria.Invalido("Nome de cidade muito longo.");
                }

                var k = base_.Contratos.FirstOrDefault(x => x.Id == contrato) ?? throw CadastrosEmMemoria.Conflito("Conflito ao gravar.");
                base_.ExigirSuperadmin(
                    k.CidadesAtivas.Any(c => !novas.Contains(c)), "Só o Super Admin pode remover uma cidade do contrato.");
                Aplicar(k, k.Cidades, novas, "cidade");
                return true;
            },
            cancelamento);

    private static string NomeDoAditivo(decimal valor, string? descricao) =>
        Reais(valor) + (descricao is null ? string.Empty : $" ({descricao})");

    private void Aplicar<T>(ContratoGravado k, Dictionary<T, bool> vinculos, HashSet<T> novos, string rotulo)
        where T : notnull
    {
        foreach (var chave in vinculos.Where(v => v.Value && !novos.Contains(v.Key)).Select(v => v.Key).ToList())
        {
            vinculos[chave] = false;
            k.Historico.Add(base_.Evento($"{rotulo} removido: {chave}"));
        }

        foreach (var chave in novos.Where(n => !vinculos.GetValueOrDefault(n)).ToList())
        {
            vinculos[chave] = true;
            k.Historico.Add(base_.Evento($"{rotulo} incluído: {chave}"));
        }
    }
}
