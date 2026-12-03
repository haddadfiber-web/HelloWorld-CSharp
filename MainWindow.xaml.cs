using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HelloWorld;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string section) return;

        PageTitle.Text = section;
        PageSubtitle.Text = section == "Clients"
            ? "Gestion de la fiche client et du portefeuille clients"
            : $"Espace de gestion : {section.ToLowerInvariant()}";
        ContentHost.Children.Clear();

        if (section == "Clients")
        {
            ContentHost.Children.Add(new Views.ClientsView());
            return;
        }

        var panel = new StackPanel();
        var card = new Border { Background = Brushes.White, CornerRadius = new CornerRadius(10), Padding = new Thickness(24), Margin = new Thickness(0, 0, 0, 16) };
        var content = new StackPanel();
        content.Children.Add(new TextBlock { Text = section, FontSize = 19, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(Color.FromRgb(32, 52, 79)) });
        content.Children.Add(new TextBlock { Text = $"Bienvenue dans le module « {section} ».", FontSize = 13, Foreground = new SolidColorBrush(Color.FromRgb(105, 121, 140)), Margin = new Thickness(0, 8, 0, 18) });
        content.Children.Add(new TextBlock { Text = "Ce module sera développé dans les prochaines étapes.", FontSize = 13, TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(74, 91, 112)) });
        card.Child = content;
        panel.Children.Add(card);
        ContentHost.Children.Add(panel);
    }
}