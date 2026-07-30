using System.Globalization;

namespace PagnanFitTraining.Maui.Converters;

public class FrequenciaSplitConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var frequencia = value is int i ? i : 0;
        var n = Math.Clamp(frequencia, 1, 6);

        var letras = new char[n];
        for (var k = 0; k < n; k++)
            letras[k] = (char)('A' + k);

        return new string(letras);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
