using CarSavingsApp.Data;
using CarSavingsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CarSavingsApp.Services;

public class BankConnectionService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _dbContextFactory;

    private readonly TokenEncryptionService
        _tokenEncryptionService;

    public BankConnectionService(
        IDbContextFactory<ApplicationDbContext> dbContextFactory,
        TokenEncryptionService tokenEncryptionService)
    {
        _dbContextFactory = dbContextFactory;
        _tokenEncryptionService = tokenEncryptionService;
    }

    public async Task<int> SaveBankConnectionAsync(
        string userId,
        string itemId,
        string accessToken,
        string? institutionName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(itemId);
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        await using var dbContext =
            await _dbContextFactory.CreateDbContextAsync();

        var existingConnection = await dbContext.BankConnections
            .SingleOrDefaultAsync(b => b.ItemId == itemId);

        if (existingConnection is not null)
        {
            if (existingConnection.UserId != userId)
            {
                throw new InvalidOperationException(
                    "Bank connection belongs to another user.");
            }

            return existingConnection.Id;
        }

        var bankConnection = new BankConnection
        {
            UserId = userId,
            ItemId = itemId,
            EncryptedAccessToken =
                _tokenEncryptionService.Encrypt(accessToken),
            InstitutionName = institutionName,
            CreatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };

        dbContext.BankConnections.Add(bankConnection);

        await dbContext.SaveChangesAsync();

        return bankConnection.Id;
    }

    public async Task<List<BankConnectionSummary>>
    GetBankConnectionsAsync(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        await using var dbContext =
            await _dbContextFactory.CreateDbContextAsync();

        return await dbContext.BankConnections
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BankConnectionSummary
            {
                Id = b.Id,
                InstitutionName = b.InstitutionName,
                CreatedAt = b.CreatedAt,
                IsActive = b.IsActive
            })
            .ToListAsync();
    }
    internal async Task<string> GetAccessTokenAsync(
    string userId,
    int connectionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        await using var dbContext =
            await _dbContextFactory.CreateDbContextAsync();

        var encryptedToken = await dbContext.BankConnections
            .AsNoTracking()
            .Where(b =>
                b.Id == connectionId &&
                b.UserId == userId &&
                b.IsActive)
            .Select(b => b.EncryptedAccessToken)
            .SingleOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(encryptedToken))
        {
            throw new InvalidOperationException(
                "Active bank connection not found.");
        }

        return _tokenEncryptionService.Decrypt(encryptedToken);
    }


    public async Task UpdateInstitutionNameAsync(
    string userId,
    int connectionId,
    string institutionName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(institutionName);

        institutionName = institutionName.Trim();

        if (institutionName.Length > 200)
        {
            throw new ArgumentException(
                "Institution name exceeds the maximum length.");
        }

        await using var dbContext =
            await _dbContextFactory.CreateDbContextAsync();

        var connection = await dbContext.BankConnections
            .SingleOrDefaultAsync(b =>
                b.Id == connectionId &&
                b.UserId == userId &&
                b.IsActive);

        if (connection is null)
        {
            throw new InvalidOperationException(
                "Active bank connection not found.");
        }

        connection.InstitutionName = institutionName;

        await dbContext.SaveChangesAsync();
    }


    // enter new stuff here


}
