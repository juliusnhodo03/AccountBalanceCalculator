
namespace AccountBalanceCalculator.ConsoleApp.Models;

public record AccountTransaction(
    string AccountNumber,
    decimal Amount,
    TransactionType Type);

public enum TransactionType
{
    Credit,
    Debit
}
