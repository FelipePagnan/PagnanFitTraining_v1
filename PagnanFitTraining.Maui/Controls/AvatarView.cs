using Microsoft.Maui.Controls.Shapes;

namespace PagnanFitTraining.Maui.Controls;

public class AvatarView : ContentView
{
    public static readonly BindableProperty TextoProperty =
        BindableProperty.Create(nameof(Texto), typeof(string), typeof(AvatarView), string.Empty,
            propertyChanged: (bindable, _, _) => ((AvatarView)bindable).Atualizar());

    public static readonly BindableProperty DestaqueProperty =
        BindableProperty.Create(nameof(Destaque), typeof(bool), typeof(AvatarView), false,
            propertyChanged: (bindable, _, _) => ((AvatarView)bindable).Atualizar());

    public string Texto
    {
        get => (string)GetValue(TextoProperty);
        set => SetValue(TextoProperty, value);
    }

    public bool Destaque
    {
        get => (bool)GetValue(DestaqueProperty);
        set => SetValue(DestaqueProperty, value);
    }

    private readonly Border _circulo;
    private readonly Label _label;

    public AvatarView()
    {
        _label = new Label
        {
            FontSize = 16,
            FontAttributes = FontAttributes.Bold,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center
        };

        _circulo = new Border
        {
            WidthRequest = 40,
            HeightRequest = 40,
            Stroke = Colors.Transparent,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 20 },
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Content = _label
        };

        Content = _circulo;
        Atualizar();
    }

    private void Atualizar()
    {
        var texto = Texto?.Trim() ?? string.Empty;
        _label.Text = texto.Length > 0 ? texto.Substring(0, 1).ToUpperInvariant() : "?";

        _circulo.BackgroundColor = ObterCor(
            Destaque ? "AvatarTintForte" : "AvatarTint",
            fallback: Color.FromArgb(Destaque ? "#4D7C6FEB" : "#2E7C6FEB"));

        _label.TextColor = ObterCor(
            Destaque ? "AvatarTextForte" : "AccentText",
            fallback: Color.FromArgb(Destaque ? "#C3B8FF" : "#A69AF0"));
    }

    private static Color ObterCor(string chave, Color fallback)
    {
        if (Application.Current?.Resources.TryGetValue(chave, out var valor) == true && valor is Color cor)
            return cor;

        return fallback;
    }
}
