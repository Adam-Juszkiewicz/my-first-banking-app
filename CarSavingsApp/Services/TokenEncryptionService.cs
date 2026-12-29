using Microsoft.AspNetCore.DataProtection;

namespace CarSavingsApp.Services;

public class TokenEncryptionService
{
    private readonly IDataProtector _protector;

    public TokenEncryptionService(
        IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector(
            "CarSavingsApp.PlaidAccessTokens.v1");
    }

    public string Encrypt(string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        return _protector.Protect(accessToken);
    }

    public string Decrypt(string encryptedAccessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            encryptedAccessToken);

        return _protector.Unprotect(encryptedAccessToken);
    }
}
