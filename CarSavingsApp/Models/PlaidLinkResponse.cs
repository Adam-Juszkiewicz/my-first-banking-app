using System.Text.Json.Serialization;

namespace CarSavingsApp.Models;

public class PlaidLinkResponse
{
    [JsonPropertyName("link_token")]
    public string LinkToken { get; set; } = string.Empty;

    [JsonPropertyName("expiration")]
    public DateTimeOffset Expiration { get; set; }

    [JsonPropertyName("request_id")]
    public string RequestId { get; set; } = string.Empty;
}
