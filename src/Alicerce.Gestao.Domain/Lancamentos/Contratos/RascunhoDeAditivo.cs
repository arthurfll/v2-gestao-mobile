using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Lancamentos.Cadastros;

namespace Alicerce.Gestao.Domain.Lancamentos.Contratos;

public sealed record RascunhoDeAditivo(string Numero = "", string Data = "", string Valor = "", string Descricao = "")
{
    public bool Vazio => this == new RascunhoDeAditivo();

    public (DadosDoAditivo? Dados, string? Erro) ParaDados()
    {
        if (string.IsNullOrWhiteSpace(Valor) || LeitorDeNumero.Ler(Valor) is not { } valor)
        {
            return (null, "Informe o valor do aditivo.");
        }

        if (!CamposDigitados.Inteiro(Numero, out var numero))
        {
            return (null, "O nº do aditivo só aceita algarismos.");
        }

        if (!CamposDigitados.Data(Data, out var data))
        {
            return (null, "Data do aditivo inválida: use dd/mm/aaaa.");
        }

        return (new(numero, data, valor, Descricao.Length == 0 ? null : Descricao), null);
    }
}
