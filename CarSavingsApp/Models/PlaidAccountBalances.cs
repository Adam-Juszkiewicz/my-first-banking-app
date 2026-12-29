using System.Text.Json.Serialization;

namespace CarSavingsApp.Models;

public class PlaidAccountBalances
{
    [JsonPropertyName("available")]
    public decimal? Available { get; set; }

    [JsonPropertyName("current")]
    public decimal? Current { get; set; }

    [JsonPropertyName("limit")]
    public decimal? Limit { get; set; }

    [JsonPropertyName("iso_currency_code")]
    public string? IsoCurrencyCode { get; set; }

    [JsonPropertyName("unofficial_currency_code")]
    public string? UnofficialCurrencyCode { get; set; }
}
