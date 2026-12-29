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

    public async Task<PlaidLinkResponse> CreateLinkTokenAsync(
        string userId)
    {
        var request = new
        {
            client_id = _settings.ClientId,
            secret = _settings.Secret,

            client_name = "CarSavingsApp",

            user = new
            {
                client_user_id = userId
            },

            products = new[] { "transactions" },

            country_codes = new[] { "CA" },

            language = "en"
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/link/token/create",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<PlaidLinkResponse>();

        if (result == null ||
            string.IsNullOrWhiteSpace(result.LinkToken))
        {
            throw new InvalidOperationException(
                "Plaid did not return a valid link token.");
        }

        return result;
    }
    public async Task<PlaidTokenResponse> ExchangePublicTokenAsync(
    string publicToken)
    {
        var request = new
        {
            client_id = _settings.ClientId,
            secret = _settings.Secret,
            public_token = publicToken
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/item/public_token/exchange",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<PlaidTokenResponse>();

        if (result == null ||
            string.IsNullOrWhiteSpace(result.AccessToken) ||
            string.IsNullOrWhiteSpace(result.ItemId))
        {
            throw new InvalidOperationException(
                "Plaid did not return a valid access token or item ID.");
        }

        return result;
    }

    public async Task<bool> VerifyItemAsync(string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        var request = new
        {
            client_id = _settings.ClientId,
            secret = _settings.Secret,
            access_token = accessToken
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/item/get",
            request);

        return response.IsSuccessStatusCode;
    }
    public async Task<PlaidAccountsResponse> GetAccountsAsync(
    string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        var request = new
        {
            client_id = _settings.ClientId,
            secret = _settings.Secret,
            access_token = accessToken
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/accounts/get",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<PlaidAccountsResponse>();

        if (result == null)
        {
            throw new InvalidOperationException(
                "Plaid did not return a valid accounts response.");
        }

        return result;
    }


    public async Task<PlaidAccountsResponse> GetBalancesAsync(
    string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        var request = new
        {
            client_id = _settings.ClientId,
            secret = _settings.Secret,
            access_token = accessToken
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/accounts/balance/get",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<PlaidAccountsResponse>();

        if (result == null)
        {
            throw new InvalidOperationException(
                "Plaid did not return a valid balance response.");
        }

        return result;
    }

    public async Task<PlaidItemResponse> GetItemAsync(
    string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        var request = new
        {
            client_id = _settings.ClientId,
            secret = _settings.Secret,
            access_token = accessToken
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/item/get",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<PlaidItemResponse>();

        if (result == null ||
            string.IsNullOrWhiteSpace(result.Item?.ItemId))
        {
            throw new InvalidOperationException(
                "Plaid did not return a valid item.");
        }

        return result;
    }

    public async Task<PlaidInstitutionResponse>
    GetInstitutionAsync(string institutionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(institutionId);

        var request = new
        {
            client_id = _settings.ClientId,
            secret = _settings.Secret,
            institution_id = institutionId,
            country_codes = new[] { "CA" }
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/institutions/get_by_id",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<PlaidInstitutionResponse>();

        if (result == null ||
            string.IsNullOrWhiteSpace(result.Institution?.Name))
        {
            throw new InvalidOperationException(
                "Plaid did not return a valid institution.");
        }

        return result;
    }





}
