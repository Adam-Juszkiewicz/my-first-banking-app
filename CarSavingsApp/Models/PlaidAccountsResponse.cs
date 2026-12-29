using System.Text.Json.Serialization;

namespace CarSavingsApp.Models;

public class PlaidAccountsResponse
{
    [JsonPropertyName("accounts")]
    public List<PlaidAccount> Accounts { get; set; } = new();

    [JsonPropertyName("request_id")]
    public string RequestId { get; set; } = string.Empty;
}
