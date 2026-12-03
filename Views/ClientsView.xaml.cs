using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using HelloWorld.Data;
using HelloWorld.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloWorld.Views;

public partial class ClientsView : UserControl
{
    private readonly ObservableCollection<Client> _clients = new();
    private int? _selectedClientId;

    public ClientsView()
    {
        InitializeComponent();
        ClientsGrid.ItemsSource = _clients;
        Loaded += async (_, _) => await LoadClientsAsync();
    }

    private async Task LoadClientsAsync()
    {
        try
        {
            await using var db = new DepotDbContext();
            await db.Database.EnsureCreatedAsync();
            var rows = await db.Clients.AsNoTracking()
                .OrderBy(c => c.Nom).ThenBy(c => c.Prenom).ToListAsync();

            _clients.Clear();
            foreach (var client in rows) _clients.Add(client);
            ClientsGrid.ItemsSource = _clients;
            CountText.Text = $"{_clients.Count} client(s) enregistré(s)";
            StatusText.Text = "Base de données SQLite connectée.";
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                ApplySearch(SearchBox.Text);
        }
        catch (Exception ex)
        {
            StatusText.Text = "Erreur de chargement : " + ex.Message;
            MessageBox.Show(ex.Message, "Erreur SQLite", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void New_Click(object sender, RoutedEventArgs e)
    {
        _selectedClientId = null;
        ClientsGrid.SelectedItem = null;
        CodeBox.Clear(); NomBox.Clear(); PrenomBox.Clear(); SocieteBox.Clear();
        TelephoneBox.Clear(); EmailBox.Clear(); AdresseBox.Clear(); VilleBox.Clear();
        StatusText.Text = "Nouvelle fiche client.";
        CodeBox.Focus();
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        var code = CodeBox.Text.Trim();
        var nom = NomBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nom))
        {
            MessageBox.Show("Le code client et le nom sont obligatoires.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await using var db = new DepotDbContext();
            var duplicate = await db.Clients.AnyAsync(c => c.Code == code && c.Id != (_selectedClientId ?? 0));
            if (duplicate)
            {
                MessageBox.Show("Ce code client existe déjà. Veuillez choisir un autre code.", "Code déjà utilisé", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Client client;
            if (_selectedClientId.HasValue)
                client = await db.Clients.FirstAsync(c => c.Id == _selectedClientId.Value);
            else
            {
                client = new Client { DateCreation = DateTime.Now };
                db.Clients.Add(client);
            }

            client.Code = code;
            client.Nom = nom;
            client.Prenom = PrenomBox.Text.Trim();
            client.Societe = SocieteBox.Text.Trim();
            client.Telephone = TelephoneBox.Text.Trim();
            client.Email = EmailBox.Text.Trim();
            client.Adresse = AdresseBox.Text.Trim();
            client.Ville = VilleBox.Text.Trim();

            await db.SaveChangesAsync();
            await LoadClientsAsync();
            New_Click(sender, e);
            StatusText.Text = "Client enregistré avec succès.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur d'enregistrement", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ClientsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ClientsGrid.SelectedItem is not Client client) return;
        _selectedClientId = client.Id;
        CodeBox.Text = client.Code;
        NomBox.Text = client.Nom;
        PrenomBox.Text = client.Prenom;
        SocieteBox.Text = client.Societe;
        TelephoneBox.Text = client.Telephone;
        EmailBox.Text = client.Email;
        AdresseBox.Text = client.Adresse;
        VilleBox.Text = client.Ville;
        StatusText.Text = $"Modification de la fiche client {client.Code}.";
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (!_selectedClientId.HasValue)
        {
            MessageBox.Show("Veuillez sélectionner un client dans la liste.", "Suppression", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var answer = MessageBox.Show("Confirmez-vous la suppression de ce client ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            await using var db = new DepotDbContext();
            var client = await db.Clients.FirstOrDefaultAsync(c => c.Id == _selectedClientId.Value);
            if (client is not null)
            {
                db.Clients.Remove(client);
                await db.SaveChangesAsync();
            }
            await LoadClientsAsync();
            New_Click(sender, e);
            StatusText.Text = "Client supprimé.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur de suppression", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Search_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (ClientsGrid is null || SearchBox is null) return;
        ApplySearch(SearchBox.Text);
    }

    private void ApplySearch(string value)
    {
        var query = value.Trim();
        if (query.Length == 0)
        {
            ClientsGrid.ItemsSource = _clients;
            return;
        }

        ClientsGrid.ItemsSource = _clients.Where(c =>
            c.Code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            c.Nom.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            c.Prenom.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            c.Societe.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            c.Telephone.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            c.Ville.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
