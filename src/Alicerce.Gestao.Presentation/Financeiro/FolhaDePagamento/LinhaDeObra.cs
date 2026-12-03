using System.Windows.Input;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Financeiro.FolhaDePagamento;

/// <param name="Fracao">Largura da barra em relação à maior obra (0 a 1).</param>
public sealed record LinhaDeObra(
    string Nome, string Valor, double Fracao, string Selo, bool Pesada, bool Escritorio, bool Selecionada,
    Detalhe Detalhe, ICommand Abrir)
{
    public string Descricao => $"{Detalhe.Titulo}: {Valor} por mês, {Selo} do medido{(Pesada ? ", acima do normal" : string.Empty)}";
}
