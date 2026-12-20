
using AccountBalanceCalculator.ConsoleApp.Models;

namespace AccountBalanceCalculator.ConsoleApp.Services;

public sealed class AccountBalanceManager
{
    public IEnumerable<(string AccountNumber, decimal Balance)> CalculateAccountBalances(
        IReadOnlyList<AccountTransaction> transactions)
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
