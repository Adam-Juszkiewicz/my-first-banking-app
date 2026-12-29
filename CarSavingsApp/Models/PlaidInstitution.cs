using System.Text.Json.Serialization;

namespace CarSavingsApp.Models;

public class PlaidInstitution
{
    [JsonPropertyName("institution_id")]
    public string InstitutionId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
