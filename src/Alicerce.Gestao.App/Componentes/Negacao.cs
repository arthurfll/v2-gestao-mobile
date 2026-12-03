using System.Globalization;

namespace Alicerce.Gestao.App.Componentes;

/// <summary>Visível quando a condição é falsa.</summary>
public sealed class Negacao : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value is false;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value is false;
}
