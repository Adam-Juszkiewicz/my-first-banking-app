using System.Text.Json.Serialization;

namespace CarSavingsApp.Models;

public class PlaidAccount
{
    [JsonPropertyName("account_id")]
    public string AccountId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("official_name")]
    public string? OfficialName { get; set; }

    [JsonPropertyName("mask")]
    public string? Mask { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("subtype")]
    public string? Subtype { get; set; }

    [JsonPropertyName("balances")]
    public PlaidAccountBalances Balances { get; set; } = new();
}
