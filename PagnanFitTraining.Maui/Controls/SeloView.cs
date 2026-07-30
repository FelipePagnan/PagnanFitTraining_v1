using Microsoft.Maui.Controls.Shapes;

namespace PagnanFitTraining.Maui.Controls;

public class SeloView : ContentView
{
    public static readonly BindableProperty TextoProperty =
        BindableProperty.Create(nameof(Texto), typeof(string), typeof(SeloView), string.Empty,
            propertyChanged: (bindable, _, novo) => ((SeloView)bindable)._label.Text = (string)novo ?? string.Empty);

    public string Texto
    {
        get => (string)GetValue(TextoProperty);
        set => SetValue(TextoProperty, value);
    }

    private readonly Label _label;

    public SeloView()
    {
        _label = new Label
        {
            FontSize = 11,
            TextColor = ObterCor("SeloText", Color.FromArgb("#C3B8FF")),
            VerticalOptions = LayoutOptions.Center
        };

        var pilula = new Border
        {
            BackgroundColor = ObterCor("SeloBackground", Color.FromArgb("#3A3550")),
            Stroke = Colors.Transparent,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 9 },
            Padding = new Thickness(9, 3),
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center,
            Content = _label
        };

        Content = pilula;
    }

    private static Color ObterCor(string chave, Color fallback)
    {
        if (Application.Current?.Resources.TryGetValue(chave, out var valor) == true && valor is Color cor)
            return cor;

        return fallback;
    }
}
