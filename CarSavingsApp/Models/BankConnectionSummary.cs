namespace CarSavingsApp.Models;

public class BankConnectionSummary
{
    public int Id { get; set; }

    public string? InstitutionName { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public bool IsActive { get; set; }
}
