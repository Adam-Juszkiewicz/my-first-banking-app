using System.Text.Json.Serialization;

namespace CarSavingsApp.Models;

public class PlaidItem
{
    [JsonPropertyName("item_id")]
    public string ItemId { get; set; } = string.Empty;

    [JsonPropertyName("institution_id")]
    public string? InstitutionId { get; set; }
}
