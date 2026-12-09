using System;
using FinTrackr.Models;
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