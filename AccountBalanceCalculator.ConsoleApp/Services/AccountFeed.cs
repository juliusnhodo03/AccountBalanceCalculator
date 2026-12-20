using AccountBalanceCalculator.ConsoleApp.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AccountBalanceCalculator.ConsoleApp.Services;

public sealed class AccountFeed
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        }
    };

    public AccountFeed(string filePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath, nameof(filePath));

        if(!File.Exists(filePath))        
            throw new FileNotFoundException($"The file '{filePath}' does not exist.", filePath);
        
        string extension = Path.GetExtension(filePath);

        if(!string.Equals(
            extension, 
            ".json", 
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"The file '{filePath}' is not a JSON file.", nameof(filePath));
        }

        _filePath = filePath;
    }

    /// <summary>
    /// Get Account Transactions
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<IReadOnlyList<AccountTransaction>> GetAccountTransactionsAsync(CancellationToken cancellationToken = default)
    {
        await using FileStream stream = File.OpenRead(_filePath);

        var transactions = await JsonSerializer.DeserializeAsync<IReadOnlyList<AccountTransaction>>(
            stream, 
            JsonOptions, 
            cancellationToken);

        return transactions
            ?? throw new InvalidOperationException(
                $"The file '{_filePath}' does not contain valid account transactions.");
    }

    /// <summary>
    /// Calculate Account Balances
    /// </summary>
    /// <param name="transactions"></param>
    /// <returns></returns>
    public IEnumerable<(string AccountNumber, decimal Balance)> CalculateAccountBalances(IReadOnlyList<AccountTransaction> transactions)
    {
        ArgumentNullException.ThrowIfNull(transactions, nameof(transactions));

        return transactions
            .GroupBy(t => t.AccountNumber)
            .Select(grp => (
                AccountNumber: grp.Key,
                Balance: grp.Sum(s => s.Type == TransactionType.Credit ? s.Amount : -s.Amount)))
            .OrderByDescending(t => t.Balance);
    }
}
