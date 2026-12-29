using System.Text.Json.Serialization;

namespace CarSavingsApp.Models;

public class PlaidInstitutionResponse
{
    [JsonPropertyName("institution")]
    public PlaidInstitution Institution { get; set; } = new();

    [JsonPropertyName("request_id")]
    public string RequestId { get; set; } = string.Empty;
}
