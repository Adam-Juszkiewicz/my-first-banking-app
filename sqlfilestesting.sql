USE [aspnet-CarSavingsApp-8db53f58-195c-46eb-bf59-373e41fd2df7];

SELECT
    Id,
    CASE WHEN LEN(UserId) > 0 THEN 'Present' END AS UserIdStatus,
    CASE WHEN LEN(ItemId) > 0 THEN 'Present' END AS ItemIdStatus,
    LEN(EncryptedAccessToken) AS ProtectedTokenLength,
    CASE
        WHEN EncryptedAccessToken LIKE 'CfDJ8%'
            THEN 'Expected protected format'
        ELSE 'Needs inspection'
    END AS TokenFormat,
    InstitutionName,
    CreatedAt,
    IsActive
FROM dbo.BankConnections;

SELECT
    COUNT(*) AS TotalConnections,
    COUNT(DISTINCT UserId) AS UniqueUsers,
    COUNT(DISTINCT ItemId) AS UniqueItems,
    COUNT(DISTINCT EncryptedAccessToken) AS UniqueProtectedTokens
FROM dbo.BankConnections;


USE [aspnet-CarSavingsApp-8db53f58-195c-46eb-bf59-373e41fd2df7];

SELECT
    Id,
    InstitutionName,
    CreatedAt,
    IsActive
FROM dbo.BankConnections
ORDER BY Id DESC;