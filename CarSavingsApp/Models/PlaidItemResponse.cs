using System.Text.Json.Serialization;

namespace CarSavingsApp.Models;

public class PlaidItemResponse
{
    [JsonPropertyName("item")]
    public PlaidItem Item { get; set; } = new();

    [JsonPropertyName("request_id")]
    public string RequestId { get; set; } = string.Empty;
}
