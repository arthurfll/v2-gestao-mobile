using System.Globalization;

namespace Alicerce.Gestao.App.Componentes;

/// <summary>Os ViewModels nomeiam a cor pelo token; a cor em si vive em Resources/Styles.</summary>
public sealed class Tokens : IValueConverter
{
    public static Color Cor(string? token) =>
        token is not null && Microsoft.Maui.Controls.Application.Current!.Resources.TryGetValue(token, out var valor) && valor is Color cor
            ? cor
            : Colors.Transparent;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => Cor(value as string);

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException("Conversão só de token para cor.");
}
