using System.ComponentModel.DataAnnotations;

namespace HelloWorld.Models;

public class Client
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Societe { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Telephone { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Adresse { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Ville { get; set; } = string.Empty;

    public DateTime DateCreation { get; set; } = DateTime.Now;
}
