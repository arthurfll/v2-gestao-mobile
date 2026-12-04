using Alicerce.Gestao.Domain.Autenticacao;

namespace Alicerce.Gestao.Application.Cache;

/// <summary>
/// Memória de leitura por sessão, apenas em RAM (porte de frontend/src/api.ts). Troca de identidade limpa
/// tudo; uma escrita apaga só as consultas dependentes; respostas antigas em voo são descartadas.
/// </summary>
public sealed class CacheDeConsultas
{
    private readonly Lock _trava = new();
    private readonly Dictionary<string, object> _memoria = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Task> _emVoo = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _epocas = new(StringComparer.Ordinal);
    private string _impressao = string.Empty;
    private int _geracao;

    /// <summary>Informa os prefixos invalidados por uma escrita, para as telas abertas se atualizarem.</summary>
    public event EventHandler<IReadOnlyList<string>>? Invalidado;

    public void SincronizarSessao(Usuario? usuario)
    {
        lock (_trava)
        {
            var impressao = usuario?.Impressao ?? string.Empty;
            if (impressao == _impressao)
            {
                return;
            }

            _impressao = impressao;
            _geracao++;
            _memoria.Clear();
            _emVoo.Clear();
        }
    }

    public bool TentarLer<T>(string caminho, out T? dado)
        where T : class
    {
        lock (_trava)
        {
            dado = _memoria.GetValueOrDefault(caminho) as T;
            return dado is not null;
        }
    }

    /// <summary>
    /// Busca na origem e guarda. Chamadas iguais simultâneas compartilham a mesma ida; cancelar desiste só
    /// da espera de quem cancelou.
    /// </summary>
    public Task<T> BuscarAsync<T>(string caminho, Func<Task<T>> origem, CancellationToken cancelamento)
        where T : class
    {
        TaskCompletionSource<T> voo;
        int geracao;
        string epoca;
        lock (_trava)
        {
            if (_emVoo.TryGetValue(caminho, out var existente))
            {
                return ((Task<T>)existente).WaitAsync(cancelamento);
            }

            voo = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
            _emVoo[caminho] = voo.Task;
            geracao = _geracao;
            epoca = Epoca(caminho);
        }

        _ = CompletarAsync(caminho, origem, voo, geracao, epoca);
        return voo.Task.WaitAsync(cancelamento);
    }

    public void AposEscrita(string caminho)
    {
        var dependencias = DependenciasDeEscrita.De(caminho);
        if (dependencias.Count == 0)
        {
            return;
        }

        lock (_trava)
        {
            foreach (var consulta in dependencias)
            {
                _epocas[consulta] = _epocas.GetValueOrDefault(consulta) + 1;
            }

            bool Afetada(string c) => dependencias.Any(d => DependenciasDeEscrita.Corresponde(c, d));
            foreach (var chave in _memoria.Keys.Where(Afetada).ToList())
            {
                _memoria.Remove(chave);
            }

            foreach (var chave in _emVoo.Keys.Where(Afetada).ToList())
            {
                _emVoo.Remove(chave);
            }
        }

        Invalidado?.Invoke(this, dependencias);
    }

    private async Task CompletarAsync<T>(
        string caminho, Func<Task<T>> origem, TaskCompletionSource<T> voo, int geracao, string epoca)
        where T : class
    {
        try
        {
            var dado = await origem();
            lock (_trava)
            {
                if (geracao != _geracao || epoca != Epoca(caminho))
                {
                    throw new RespostaAntigaException(geracao != _geracao);
                }

                _memoria[caminho] = dado;
                Encerrar(caminho, voo.Task);
            }

            voo.SetResult(dado);
        }
        catch (Exception erro)
        {
            // A exceção é entregue a quem está esperando a tarefa.
            lock (_trava)
            {
                Encerrar(caminho, voo.Task);
            }

            voo.SetException(erro);
        }
    }

    private void Encerrar(string caminho, Task voo)
    {
        if (_emVoo.GetValueOrDefault(caminho) == voo)
        {
            _emVoo.Remove(caminho);
        }
    }

    private string Epoca(string caminho) => string.Join(
        '|',
        _epocas.Where(e => DependenciasDeEscrita.Corresponde(caminho, e.Key))
            .OrderBy(e => e.Key, StringComparer.Ordinal)
            .Select(e => $"{e.Key}:{e.Value}"));
}
