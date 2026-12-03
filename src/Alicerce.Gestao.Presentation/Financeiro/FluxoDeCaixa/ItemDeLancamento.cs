using System.Windows.Input;

namespace Alicerce.Gestao.Presentation.Financeiro.FluxoDeCaixa;

public sealed record ItemDeLancamento(
    string Data, string Nome, string Valor, string Origem, string Historico, bool Entrada, ICommand? Abrir)
{
    public bool TemFicha => Abrir is not null;

    public string Descricao => $"{(Entrada ? "Entrada" : "Saída")} de {Valor} em {Data}, {Nome}. {Origem}. {Historico}";
}
