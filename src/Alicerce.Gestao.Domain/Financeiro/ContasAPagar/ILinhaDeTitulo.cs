namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>Quem carrega um título: o próprio, ou o título já classificado pela tela.</summary>
public interface ILinhaDeTitulo
{
    Titulo Titulo { get; }
}
