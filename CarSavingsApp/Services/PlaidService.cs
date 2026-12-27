using System.Net.Http.Json;
using CarSavingsApp.Models;
using Microsoft.Extensions.Options;

namespace CarSavingsApp.Services;

public class PlaidService
{
    private readonly HttpClient _httpClient;
    private readonly PlaidSettings _settings;

    public PlaidService(
        HttpClient httpClient,
        IOptions<PlaidSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
    }

    public async Task<bool> TestConnectionAsync()
    {
        var request = new
        {
            client_id = _settings.ClientId,
            secret = _settings.Secret,
            country_codes = new[] { "CA" },
            count = 1,
            offset = 0
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/institutions/get",
            request);

        return response.IsSuccessStatusCode;
    }
}
