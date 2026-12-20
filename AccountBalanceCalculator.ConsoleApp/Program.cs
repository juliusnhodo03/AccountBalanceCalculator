
using AccountBalanceCalculator.ConsoleApp.Services;
using System.Globalization;

int TableWidth = 33;

string filePath = Path.Combine(
    AppContext.BaseDirectory,
    "Files",
    "account-transactions.json");

try
{
    var reader = new TransactionReader(filePath);
    var calculator = new AccountBalanceManager();

    var transactions = await reader.GetAccountTransactionsAsync();
    var accountBalances = calculator.CalculateAccountBalances(transactions);

    Console.WriteLine(
        $"{"Account Number", -14}" +
        $"{"Balances", 14}");

    Console.WriteLine(new string('-', TableWidth));

    foreach (var result in accountBalances)
    {
        Console.WriteLine(
            $"{result.AccountNumber,-14}" +
            $"{result.Balance.ToString("N2", CultureInfo.CurrentCulture),14}");
    }

    Console.WriteLine(new string('-', TableWidth));
    Console.WriteLine(
        $"Total accounts: {accountBalances.Count()}");
}
catch (FileNotFoundException ex)
{
    WriteError($"Error: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    WriteError($"Error: {ex.Message}");
}
catch(UnauthorizedAccessException ex)
{
    WriteError($"Error: {ex.Message}");
}
catch (ArgumentException ex)
{
    WriteError($"Error: {ex.Message}");
}

static void WriteError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(message);
    Console.ResetColor();
}