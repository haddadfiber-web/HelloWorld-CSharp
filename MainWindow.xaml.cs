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
        PageSubtitle.Text = $"Espace de gestion : {section.ToLowerInvariant()}";
        ContentHost.Children.Clear();

        var panel = new StackPanel();
        var card = new Border { Background = Brushes.White, CornerRadius = new CornerRadius(10), Padding = new Thickness(24), Margin = new Thickness(0, 0, 0, 16) };
        var content = new StackPanel();
        content.Children.Add(new TextBlock { Text = section, FontSize = 19, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(Color.FromRgb(32, 52, 79)) });
        content.Children.Add(new TextBlock { Text = $"Bienvenue dans le module « {section} ».", FontSize = 13, Foreground = new SolidColorBrush(Color.FromRgb(105, 121, 140)), Margin = new Thickness(0, 8, 0, 18) });
        content.Children.Add(new TextBlock { Text = "Cette rubrique est prête pour intégrer les écrans, formulaires, listes et traitements métier.", FontSize = 13, TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(74, 91, 112)) });
        card.Child = content;
        panel.Children.Add(card);

        var info = new Border { Background = new SolidColorBrush(Color.FromRgb(234, 243, 252)), CornerRadius = new CornerRadius(8), Padding = new Thickness(18) };
        info.Child = new TextBlock { Text = "Prochaine étape : connecter ce module à une base de données et développer ses fonctions (ajout, modification, recherche, validation et impression).", TextWrapping = TextWrapping.Wrap, FontSize = 12, Foreground = new SolidColorBrush(Color.FromRgb(39, 91, 139)) };
        panel.Children.Add(info);
        ContentHost.Children.Add(panel);
    }
}