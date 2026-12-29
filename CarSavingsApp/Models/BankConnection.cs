using System.ComponentModel.DataAnnotations;
using CarSavingsApp.Data;

namespace CarSavingsApp.Models;

public class BankConnection
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Required]
    public string ItemId { get; set; } = string.Empty;

    [Required]
    public string EncryptedAccessToken { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? InstitutionName { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public bool IsActive { get; set; } = true;
}
