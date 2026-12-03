# DepotPro — Gestion de dépôt

Application de bureau Windows en C# / WPF (.NET 8), avec interface inspirée de Microsoft Dynamics NAV / Navision.

## Module Clients — CRUD disponible
Le module Clients utilise **Entity Framework Core 8** avec **SQLite** et permet :
- Créer une fiche client.
- Modifier une fiche existante en sélectionnant sa ligne.
- Supprimer un client après confirmation.
- Rechercher par code, nom, prénom, société, téléphone ou ville.
- Contrôler l'unicité du code client.

Champs : code, nom, prénom, société, téléphone, e-mail, adresse et ville.

## Base de données
La base SQLite est créée automatiquement au premier lancement dans :

`%LOCALAPPDATA%\DepotPro\depotpro.db`

Le contexte EF Core est dans `Data/DepotDbContext.cs`, et l'entité dans `Models/Client.cs`.

## Prérequis
- Windows 10 ou Windows 11
- .NET 8 SDK

## Lancer
```powershell
dotnet restore
dotnet run
```
Ou ouvrez `HelloWorld.csproj` dans Visual Studio 2022.

## Structure
- `App.xaml` : démarrage WPF.
- `MainWindow.xaml` : fenêtre principale et navigation latérale.
- `Views/ClientsView.xaml` : écran de gestion des clients.
- `Views/ClientsView.xaml.cs` : opérations CRUD.
- `Models/Client.cs` : entité Client.
- `Data/DepotDbContext.cs` : contexte EF Core SQLite.
