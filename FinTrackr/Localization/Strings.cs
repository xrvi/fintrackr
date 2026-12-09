using System;
using FinTrackr.Models;
using FinTrackr.Services.Files;
using FinTrackr.ViewModels;

namespace FinTrackr.Localization;

/// <summary>
/// Alla texter som visas i appen. Klassen är abstrakt och varje språk är en subklass
/// (SwedishStrings, EnglishStrings). Eftersom medlemmarna är abstrakta tvingar kompilatorn
/// fram en översättning av varje text – glömmer man en blir det kompileringsfel.
/// </summary>
public abstract class Strings
{
    // ---------- Allmänt ----------
    public abstract string WindowTitle { get; }
    public abstract string AppSubtitle { get; }
    public abstract string Settings { get; }
    public abstract string Back { get; }

    // ---------- Startsidan ----------
    public abstract string LoginHeader { get; }
    public abstract string AccountIdPlaceholder { get; }
    public abstract string LoginButton { get; }
    public abstract string CreateAccountHeader { get; }
    public abstract string NamePlaceholder { get; }
    public abstract string CreateAccountButton { get; }
    public abstract string CreateAccountHint { get; }

    public abstract string InvalidAccountId { get; }
    public abstract string AccountNotFound(string id);
    public abstract string CouldNotReadAccount(string reason);
    public abstract string EnterAccountName { get; }
    public abstract string CouldNotCreateAccount(string reason);

    // ---------- Huvudsidan ----------
    public abstract string AccountIdLabel { get; }
    public abstract string Logout { get; }
    public abstract string Balance { get; }
    public abstract string IncomePlural { get; }
    public abstract string ExpensePlural { get; }
    public abstract string NewTransaction { get; }
    public abstract string IncomeSingular { get; }
    public abstract string ExpenseSingular { get; }
    public abstract string Description { get; }
    public abstract string DescriptionPlaceholder { get; }
    /// <summary>Rubriken för beloppsfältet, t.ex. "Belopp (kr)" eller "Amount ($)".</summary>
    public abstract string AmountIn(string currencySymbol);
    public abstract string Date { get; }
    public abstract string Category { get; }
    public abstract string Add { get; }
    public abstract string All { get; }
    public abstract string SearchPlaceholder { get; }
    public abstract string NoTransactions { get; }
    public abstract string Delete { get; }
    public abstract string TransactionsTab { get; }
    public abstract string ChartsTab { get; }
    public abstract string IncomeByCategory { get; }
    public abstract string ExpensesByCategory { get; }
    public abstract string NoIncomeYet { get; }
    public abstract string NoExpensesYet { get; }

    public abstract string EnterDescription { get; }
    public abstract string AmountMustBePositive { get; }
    public abstract string CouldNotSave(string reason);

    // ---------- Budget ----------
    public abstract string BudgetTab { get; }
    public abstract string BudgetHint { get; }
    public abstract string MonthlyLimitHeader { get; }
    public abstract string CategoryLimitsHeader { get; }
    public abstract string AllExpenses { get; }
    /// <summary>Rubriken för gränsfälten, t.ex. "Gräns (kr)".</summary>
    public abstract string LimitIn(string currencySymbol);
    public abstract string SaveBudget { get; }
    public abstract string BudgetSaved { get; }
    public abstract string NoLimit { get; }
    public abstract string SpentOf(string spent, string limit);
    public abstract string SpentNoLimit(string spent);
    public abstract string Remaining(string amount);
    public abstract string ExceededBy(string amount);
    public abstract string TotalBudgetExceeded(string amount);
    public abstract string CategoryBudgetExceeded(string category, string amount);
    public abstract string ThisMonth { get; }

    // ---------- Spara och läsa fil ----------
    public abstract string FilesTab { get; }
    public abstract string ExportHeader { get; }
    public abstract string ExportHint { get; }
    public abstract string ExportJson { get; }
    public abstract string ExportCsv { get; }
    public abstract string ImportHeader { get; }
    public abstract string ImportHint { get; }
    public abstract string ImportButton { get; }
    public abstract string CsvFormatHeader { get; }
    public abstract string CsvFormatHint { get; }
    public abstract string NothingToExport { get; }
    public abstract string Exported(int count, string fileName);
    public abstract string Imported(int added, int skipped);
    public abstract string CouldNotWriteFile(string reason);
    public abstract string CouldNotReadFile(string reason);
    public abstract string FileDialogUnavailable { get; }

    /// <summary>Vad som är fel i en importerad fil, t.ex. "Beloppet \"abc\" är inte ett tal större än 0".</summary>
    public abstract string FileErrorText(DataFileError error, string? value);
    public abstract string OnLine(int line);
    public abstract string InTransaction(int number);
    public abstract string ImportFailed(string details);

    /// <summary>Hela felmeddelandet för en trasig fil, med radnummer om det finns.</summary>
    public string ImportError(DataFileException ex)
    {
        string text = FileErrorText(ex.Error, ex.Value);

        if (ex.LineNumber is { } line)
            text += " " + OnLine(line);
        else if (ex.ItemNumber is { } item)
            text += " " + InTransaction(item);

        return ImportFailed(text);
    }

    // ---------- Inställningar ----------
    public abstract string LanguageHeader { get; }
    public abstract string LanguageHint { get; }
    public abstract string ThemeHeader { get; }
    public abstract string ThemeSystem { get; }
    public abstract string ThemeLight { get; }
    public abstract string ThemeDark { get; }
    public abstract string CurrencyHeader { get; }
    public abstract string CurrencyHint { get; }
    public abstract string RatesUpdated(DateTime updatedAt);
    public abstract string RatesDefault { get; }

    // ---------- Namn på enum-värden ----------
    public abstract string CategoryName(Category category);

    public string FilterName(TransactionFilter filter) => filter switch
    {
        TransactionFilter.Income => IncomePlural,
        TransactionFilter.Expense => ExpensePlural,
        _ => All,
    };
}

public class SwedishStrings : Strings
{
    public override string WindowTitle => "FinTrackr – Ekonomihanterare";
    public override string AppSubtitle => "Håll koll på dina inkomster och utgifter.";
    public override string Settings => "Inställningar";
    public override string Back => "Tillbaka";

    public override string LoginHeader => "Logga in med konto-ID";
    public override string AccountIdPlaceholder => "t.ex. 123456";
    public override string LoginButton => "Logga in";
    public override string CreateAccountHeader => "Nytt här? Skapa ett konto";
    public override string NamePlaceholder => "Ditt namn";
    public override string CreateAccountButton => "Skapa konto";
    public override string CreateAccountHint => "Du får ett konto-ID som du använder för att logga in nästa gång.";

    public override string InvalidAccountId => "Ett konto-ID består av 6 siffror.";
    public override string AccountNotFound(string id) => $"Hittade inget konto med ID {id}.";
    public override string CouldNotReadAccount(string reason) => $"Kunde inte läsa kontot: {reason}";
    public override string EnterAccountName => "Skriv ett namn för det nya kontot.";
    public override string CouldNotCreateAccount(string reason) => $"Kunde inte skapa kontot: {reason}";

    public override string AccountIdLabel => "Konto-ID:";
    public override string Logout => "Logga ut";
    public override string Balance => "Saldo";
    public override string IncomePlural => "Inkomster";
    public override string ExpensePlural => "Utgifter";
    public override string NewTransaction => "Ny transaktion";
    public override string IncomeSingular => "Inkomst";
    public override string ExpenseSingular => "Utgift";
    public override string Description => "Beskrivning";
    public override string DescriptionPlaceholder => "t.ex. Hyra";
    public override string AmountIn(string currencySymbol) => $"Belopp ({currencySymbol})";
    public override string Date => "Datum";
    public override string Category => "Kategori";
    public override string Add => "Lägg till";
    public override string All => "Alla";
    public override string SearchPlaceholder => "Sök på beskrivning eller kategori...";
    public override string NoTransactions => "Inga transaktioner att visa.";
    public override string Delete => "Ta bort";
    public override string TransactionsTab => "Transaktioner";
    public override string ChartsTab => "Diagram";
    public override string IncomeByCategory => "Inkomster per kategori";
    public override string ExpensesByCategory => "Utgifter per kategori";
    public override string NoIncomeYet => "Inga inkomster ännu.";
    public override string NoExpensesYet => "Inga utgifter ännu.";

    public override string EnterDescription => "Skriv en beskrivning.";
    public override string AmountMustBePositive => "Beloppet måste vara större än 0.";
    public override string CouldNotSave(string reason) => $"Kunde inte spara: {reason}";

    public override string BudgetTab => "Budget";
    public override string BudgetHint => "Sätt hur mycket du vill spendera per månad. Lämna ett fält tomt eller 0 för att inte ha någon gräns.";
    public override string MonthlyLimitHeader => "Totalt per månad";
    public override string CategoryLimitsHeader => "Gränser per kategori";
    public override string AllExpenses => "Alla utgifter";
    public override string LimitIn(string currencySymbol) => $"Gräns ({currencySymbol})";
    public override string SaveBudget => "Spara budget";
    public override string BudgetSaved => "Budgeten är sparad.";
    public override string NoLimit => "Ingen gräns";
    public override string SpentOf(string spent, string limit) => $"{spent} av {limit}";
    public override string SpentNoLimit(string spent) => $"{spent} spenderat";
    public override string Remaining(string amount) => $"{amount} kvar";
    public override string ExceededBy(string amount) => $"Överskriden med {amount}";
    public override string TotalBudgetExceeded(string amount) => $"Du har spenderat {amount} mer än din totala budget den här månaden.";
    public override string CategoryBudgetExceeded(string category, string amount) => $"Budgeten för {category} är överskriden med {amount}.";
    public override string ThisMonth => "Denna månad";

    public override string FilesTab => "Spara/läs fil";
    public override string ExportHeader => "Exportera till fil";
    public override string ExportHint => "Sparar alla transaktioner i kontot till en fil. Beloppen sparas alltid i kronor. JSON passar som säkerhetskopia, CSV kan öppnas i Excel.";
    public override string ExportJson => "Exportera som JSON";
    public override string ExportCsv => "Exportera som CSV";
    public override string ImportHeader => "Importera från fil";
    public override string ImportHint => "Läser transaktioner från en JSON- eller CSV-fil och lägger till dem i kontot. Transaktioner som redan finns hoppas över. Är något i filen fel importeras ingenting.";
    public override string ImportButton => "Välj fil att importera...";
    public override string CsvFormatHeader => "Format för CSV";
    public override string CsvFormatHint => "Första raden är rubriker: Date, Type, Description, Category, Amount (Id är frivillig). Datum skrivs 2026-12-31, typ är income eller expense och beloppet i kronor, t.ex. 642.50. Svenska rubriker och semikolon fungerar också.";
    public override string NothingToExport => "Det finns inga transaktioner att exportera.";
    public override string Exported(int count, string fileName) => $"{Count(count)} sparades i {fileName}.";
    public override string Imported(int added, int skipped) =>
        skipped == 0 ? $"{Count(added)} importerades." : $"{Count(added)} importerades. {skipped} fanns redan och hoppades över.";
    private static string Count(int n) => n == 1 ? "1 transaktion" : $"{n} transaktioner";
    public override string CouldNotWriteFile(string reason) => $"Kunde inte spara filen: {reason}";
    public override string CouldNotReadFile(string reason) => $"Kunde inte läsa filen: {reason}";
    public override string FileDialogUnavailable => "Det går inte att välja filer just nu.";

    public override string FileErrorText(DataFileError error, string? value) => error switch
    {
        DataFileError.EmptyFile => "Filen är tom.",
        DataFileError.UnknownFileType => $"Filtypen känns inte igen ({value}). Välj en .json- eller .csv-fil.",
        DataFileError.FileTooLarge => "Filen är för stor.",
        DataFileError.InvalidJson => "Filen är inte giltig JSON.",
        DataFileError.WrongFormat => "Filen är inte en transaktionsfil från FinTrackr.",
        DataFileError.WrongColumnCount => "Raden har fel antal kolumner.",
        DataFileError.InvalidAmount => $"Beloppet \"{value}\" är inte ett tal större än 0.",
        DataFileError.InvalidDate => $"Datumet \"{value}\" ska skrivas som ÅÅÅÅ-MM-DD.",
        DataFileError.InvalidType => $"Typen \"{value}\" ska vara income eller expense.",
        DataFileError.UnknownCategory => $"Kategorin \"{value}\" finns inte.",
        DataFileError.InvalidId => $"Id:t \"{value}\" är inte giltigt.",
        _ => "Okänt fel.",
    };
    public override string OnLine(int line) => $"(rad {line})";
    public override string InTransaction(int number) => $"(transaktion nr {number})";
    public override string ImportFailed(string details) => $"Inget importerades. {details}";

    public override string LanguageHeader => "Språk";
    public override string LanguageHint => "Valet sparas och används nästa gång du startar appen.";
    public override string ThemeHeader => "Tema";
    public override string ThemeSystem => "Systemets tema";
    public override string ThemeLight => "Ljust";
    public override string ThemeDark => "Mörkt";
    public override string CurrencyHeader => "Valuta";
    public override string CurrencyHint => "Beloppen sparas alltid i kronor och räknas om till vald valuta när de visas.";
    public override string RatesUpdated(DateTime updatedAt) => $"Kurserna hämtades {updatedAt:yyyy-MM-dd HH:mm}.";
    public override string RatesDefault => "Aktuella kurser har inte kunnat hämtas, så ungefärliga standardkurser används.";

    public override string CategoryName(Category category) => category switch
    {
        Models.Category.Salary => "Lön",
        Models.Category.Benefits => "Bidrag",
        Models.Category.Food => "Mat",
        Models.Category.Housing => "Boende",
        Models.Category.Transport => "Transport",
        Models.Category.Entertainment => "Nöje",
        Models.Category.Clothing => "Kläder",
        _ => "Övrigt",
    };
}

public class EnglishStrings : Strings
{
    public override string WindowTitle => "FinTrackr – Finance Manager";
    public override string AppSubtitle => "Keep track of your income and expenses.";
    public override string Settings => "Settings";
    public override string Back => "Back";

    public override string LoginHeader => "Log in with account ID";
    public override string AccountIdPlaceholder => "e.g. 123456";
    public override string LoginButton => "Log in";
    public override string CreateAccountHeader => "New here? Create an account";
    public override string NamePlaceholder => "Your name";
    public override string CreateAccountButton => "Create account";
    public override string CreateAccountHint => "You'll get an account ID to log in with next time.";

    public override string InvalidAccountId => "An account ID is 6 digits.";
    public override string AccountNotFound(string id) => $"No account found with ID {id}.";
    public override string CouldNotReadAccount(string reason) => $"Could not read the account: {reason}";
    public override string EnterAccountName => "Enter a name for the new account.";
    public override string CouldNotCreateAccount(string reason) => $"Could not create the account: {reason}";

    public override string AccountIdLabel => "Account ID:";
    public override string Logout => "Log out";
    public override string Balance => "Balance";
    public override string IncomePlural => "Income";
    public override string ExpensePlural => "Expenses";
    public override string NewTransaction => "New transaction";
    public override string IncomeSingular => "Income";
    public override string ExpenseSingular => "Expense";
    public override string Description => "Description";
    public override string DescriptionPlaceholder => "e.g. Rent";
    public override string AmountIn(string currencySymbol) => $"Amount ({currencySymbol})";
    public override string Date => "Date";
    public override string Category => "Category";
    public override string Add => "Add";
    public override string All => "All";
    public override string SearchPlaceholder => "Search description or category...";
    public override string NoTransactions => "No transactions to show.";
    public override string Delete => "Delete";
    public override string TransactionsTab => "Transactions";
    public override string ChartsTab => "Charts";
    public override string IncomeByCategory => "Income by category";
    public override string ExpensesByCategory => "Expenses by category";
    public override string NoIncomeYet => "No income yet.";
    public override string NoExpensesYet => "No expenses yet.";

    public override string EnterDescription => "Enter a description.";
    public override string AmountMustBePositive => "The amount must be greater than 0.";
    public override string CouldNotSave(string reason) => $"Could not save: {reason}";

    public override string BudgetTab => "Budget";
    public override string BudgetHint => "Set how much you want to spend each month. Leave a field empty or 0 for no limit.";
    public override string MonthlyLimitHeader => "Total per month";
    public override string CategoryLimitsHeader => "Limits per category";
    public override string AllExpenses => "All expenses";
    public override string LimitIn(string currencySymbol) => $"Limit ({currencySymbol})";
    public override string SaveBudget => "Save budget";
    public override string BudgetSaved => "The budget has been saved.";
    public override string NoLimit => "No limit";
    public override string SpentOf(string spent, string limit) => $"{spent} of {limit}";
    public override string SpentNoLimit(string spent) => $"{spent} spent";
    public override string Remaining(string amount) => $"{amount} left";
    public override string ExceededBy(string amount) => $"Over by {amount}";
    public override string TotalBudgetExceeded(string amount) => $"You have spent {amount} more than your total budget this month.";
    public override string CategoryBudgetExceeded(string category, string amount) => $"The budget for {category} is exceeded by {amount}.";
    public override string ThisMonth => "This month";

    public override string FilesTab => "Save/load file";
    public override string ExportHeader => "Export to file";
    public override string ExportHint => "Saves all transactions in the account to a file. Amounts are always saved in SEK. JSON works as a backup, CSV can be opened in Excel.";
    public override string ExportJson => "Export as JSON";
    public override string ExportCsv => "Export as CSV";
    public override string ImportHeader => "Import from file";
    public override string ImportHint => "Reads transactions from a JSON or CSV file and adds them to the account. Transactions that already exist are skipped. If anything in the file is wrong, nothing is imported.";
    public override string ImportButton => "Choose file to import...";
    public override string CsvFormatHeader => "CSV format";
    public override string CsvFormatHint => "The first row is headers: Date, Type, Description, Category, Amount (Id is optional). Dates are written 2026-12-31, type is income or expense and the amount is in SEK, e.g. 642.50. Swedish headers and semicolons also work.";
    public override string NothingToExport => "There are no transactions to export.";
    public override string Exported(int count, string fileName) => $"{Count(count)} saved to {fileName}.";
    public override string Imported(int added, int skipped) =>
        skipped == 0 ? $"{Count(added)} imported." : $"{Count(added)} imported. {skipped} already existed and were skipped.";
    private static string Count(int n) => n == 1 ? "1 transaction was" : $"{n} transactions were";
    public override string CouldNotWriteFile(string reason) => $"Could not save the file: {reason}";
    public override string CouldNotReadFile(string reason) => $"Could not read the file: {reason}";
    public override string FileDialogUnavailable => "Files cannot be chosen right now.";

    public override string FileErrorText(DataFileError error, string? value) => error switch
    {
        DataFileError.EmptyFile => "The file is empty.",
        DataFileError.UnknownFileType => $"Unknown file type ({value}). Choose a .json or .csv file.",
        DataFileError.FileTooLarge => "The file is too large.",
        DataFileError.InvalidJson => "The file is not valid JSON.",
        DataFileError.WrongFormat => "The file is not a FinTrackr transaction file.",
        DataFileError.WrongColumnCount => "The row has the wrong number of columns.",
        DataFileError.InvalidAmount => $"The amount \"{value}\" is not a number greater than 0.",
        DataFileError.InvalidDate => $"The date \"{value}\" must be written as YYYY-MM-DD.",
        DataFileError.InvalidType => $"The type \"{value}\" must be income or expense.",
        DataFileError.UnknownCategory => $"The category \"{value}\" does not exist.",
        DataFileError.InvalidId => $"The id \"{value}\" is not valid.",
        _ => "Unknown error.",
    };
    public override string OnLine(int line) => $"(line {line})";
    public override string InTransaction(int number) => $"(transaction no. {number})";
    public override string ImportFailed(string details) => $"Nothing was imported. {details}";

    public override string LanguageHeader => "Language";
    public override string LanguageHint => "Your choice is saved and used the next time you start the app.";
    public override string ThemeHeader => "Theme";
    public override string ThemeSystem => "System theme";
    public override string ThemeLight => "Light";
    public override string ThemeDark => "Dark";
    public override string CurrencyHeader => "Currency";
    public override string CurrencyHint => "Amounts are always saved in SEK and converted to the chosen currency when shown.";
    public override string RatesUpdated(DateTime updatedAt) => $"Rates were fetched {updatedAt:yyyy-MM-dd HH:mm}.";
    public override string RatesDefault => "Current rates could not be fetched, so approximate default rates are used.";

    public override string CategoryName(Category category) => category switch
    {
        Models.Category.Salary => "Salary",
        Models.Category.Benefits => "Benefits",
        Models.Category.Food => "Food",
        Models.Category.Housing => "Housing",
        Models.Category.Transport => "Transport",
        Models.Category.Entertainment => "Entertainment",
        Models.Category.Clothing => "Clothing",
        _ => "Other",
    };
}