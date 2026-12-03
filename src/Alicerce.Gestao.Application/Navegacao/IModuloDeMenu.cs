using Alicerce.Gestao.Domain.Navegacao;

namespace Alicerce.Gestao.Application.Navegacao;

/// <summary>Uma área do app. Área nova é um módulo novo registrado, sem editar os demais.</summary>
public interface IModuloDeMenu
{
    int Ordem { get; }

    Area Area { get; }
}
