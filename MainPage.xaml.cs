namespace ANALISI2_3196324;

public partial class MainPage : ContentPage
{
    private static readonly Color DarkGreen = Color.FromArgb("#0B2F24");
    private static readonly Color Gold = Color.FromArgb("#D6B45A");

    public MainPage()
    {
        InitializeComponent();
        Title = "Inicio";
        BackgroundColor = DarkGreen;

        Content = new VerticalStackLayout
        {
            Padding = new Thickness(26),
            Spacing = 18,
            Children =
            {
                new Label { Text = "Navegacion de paginas", TextColor = Gold, FontSize = 30, FontAttributes = FontAttributes.Bold },
                new Label { Text = "Usa la barra superior y los botones para moverte entre pantallas.", TextColor = Gold, FontSize = 17 },
                NavButton("Perfil", async () => await Navigation.PushAsync(new DetailPage("Perfil", "Nombre: SAM MENDOZA\nCiudad: Lourdes\nCorreo: samgonzalez1720@gmail.com"))),
                NavButton("Estudios", async () => await Navigation.PushAsync(new DetailPage("Estudios", "Asignatura: Tecnologia III\nTecnologia: .NET MAUI C#\nEntorno: Visual Studio Code"))),
                NavButton("Contacto", async () => await Navigation.PushAsync(new DetailPage("Contacto", "Telefono: +503 6456-1303\nDireccion: Lourdes, El Salvador")))
            }
        };
    }

    private static Button NavButton(string text, Action action)
    {
        var button = new Button
        {
            Text = text,
            TextColor = Gold,
            BackgroundColor = Color.FromArgb("#123D31"),
            BorderColor = Gold,
            BorderWidth = 1,
            CornerRadius = 6,
            HeightRequest = 52
        };
        button.Clicked += (_, _) => action();
        return button;
    }
}

public sealed class DetailPage : ContentPage
{
    public DetailPage(string title, string details)
    {
        Title = title;
        BackgroundColor = Color.FromArgb("#0B2F24");
        Content = new VerticalStackLayout
        {
            Padding = new Thickness(26),
            Spacing = 18,
            Children =
            {
                new Label { Text = title, TextColor = Color.FromArgb("#D6B45A"), FontSize = 30, FontAttributes = FontAttributes.Bold },
                new Label { Text = details, TextColor = Color.FromArgb("#D6B45A"), FontSize = 19, LineHeight = 1.35 },
                BackButton()
            }
        };
    }

    private Button BackButton()
    {
        var button = new Button
        {
            Text = "Volver",
            TextColor = Color.FromArgb("#D6B45A"),
            BackgroundColor = Color.FromArgb("#123D31"),
            BorderColor = Color.FromArgb("#D6B45A"),
            BorderWidth = 1,
            CornerRadius = 6
        };
        button.Clicked += async (_, _) => await Navigation.PopAsync();
        return button;
    }
}
