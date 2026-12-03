# DepotPro — Gestion de dépôt

Application de bureau Windows en C# / WPF (.NET 8), avec une interface inspirée de Microsoft Dynamics NAV / Navision.

## Interface incluse
- Fenêtre principale avec barre latérale de navigation.
- Tableau de bord avec indicateurs, activités récentes et accès rapides.
- Rubriques : Articles, Réceptions, Expéditions, Mouvements de stock, Inventaires, Fournisseurs, Clients, Rapports et Paramètres.
- Navigation dynamique entre les modules.

> Cette première version est un socle d'interface. Les fonctions métier, la base de données, l'authentification et les opérations réelles de stock restent à développer.

## Prérequis
- Windows 10 ou Windows 11
- .NET 8 SDK

## Lancer
```powershell
dotnet run
```
Ou ouvrez `HelloWorld.csproj` dans Visual Studio 2022.

## Fichiers
- `App.xaml` : ressources et démarrage WPF.
- `MainWindow.xaml` : fenêtre principale et interface.
- `MainWindow.xaml.cs` : navigation des modules.
- `HelloWorld.csproj` : configuration WPF .NET 8.
