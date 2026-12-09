using FinTrackr.Models;
using FinTrackr.Services.Files;

namespace FinTrackr.Tests;

public class JsonTransactionFormatTests
{
    private readonly JsonTransactionFormat _json = new();

    private IReadOnlyList<Transaction> Read(string text) => _json.Read(new StringReader(text));

    private DataFileException ReadError(string text) => Assert.Throws<DataFileException>(() => Read(text));

    [Fact]
    public void WriteThenRead_GivesSameTransactions()
    {
        var original = new List<Transaction>
        {
            new Expense("Hyra för lägenheten", 8500, new DateTime(2026, 12, 1), Category.Housing),
            new Income("Barnbidrag", 1250, new DateTime(2026, 12, 20), Category.Benefits),
        };

        var writer = new StringWriter();
        _json.Write(original, writer);
        var copy = Read(writer.ToString());

        Assert.Equal(2, copy.Count);
        Assert.IsType<Expense>(copy[0]);
        Assert.IsType<Income>(copy[1]);
        Assert.Equal(original[0].Id, copy[0].Id);
        Assert.Equal("Hyra för lägenheten", copy[0].Description);
        Assert.Equal(8500m, copy[0].Amount);
    }

    [Fact]
    public void Read_EmptyFile_Throws()
    {
        Assert.Equal(DataFileError.EmptyFile, ReadError("   ").Error);
    }

    [Fact]
    public void Read_BrokenJson_ThrowsInvalidJson()
    {
        var ex = ReadError("{ \"App\": \"FinTrackr\", \"Transactions\": [ ");

        Assert.Equal(DataFileError.InvalidJson, ex.Error);
    }

    [Fact]
    public void Read_OtherJsonFile_ThrowsWrongFormat()
    {
        Assert.Equal(DataFileError.WrongFormat, ReadError("""{ "name": "något annat" }""").Error);
        Assert.Equal(DataFileError.WrongFormat, ReadError("""{ "App": "FinTrackr" }""").Error);
    }

    [Fact]
    public void Read_TransactionWithoutType_ThrowsWrongFormat()
    {
        const string json = """
            { "App": "FinTrackr", "Version": 1,
              "Transactions": [ { "Description": "ICA", "Amount": 10, "Date": "2026-12-01" } ] }
            """;

        Assert.Equal(DataFileError.WrongFormat, ReadError(json).Error);
    }

    [Fact]
    public void Read_NegativeAmount_ThrowsWithTransactionNumber()
    {
        const string json = """
            { "App": "FinTrackr", "Version": 1, "Transactions": [
              { "type": "expense", "Description": "OK", "Amount": 10, "Date": "2026-12-01", "Category": "Food" },
              { "type": "expense", "Description": "Fel", "Amount": -10, "Date": "2026-12-01", "Category": "Food" }
            ] }
            """;

        DataFileException ex = ReadError(json);

        Assert.Equal(DataFileError.InvalidAmount, ex.Error);
        Assert.Equal(2, ex.ItemNumber);
    }

    [Fact]
    public void Read_TextInsteadOfNumber_ThrowsInvalidJson()
    {
        const string json = """
            { "App": "FinTrackr", "Version": 1, "Transactions": [
              { "type": "expense", "Description": "ICA", "Amount": "tio", "Date": "2026-12-01" } ] }
            """;

        Assert.Equal(DataFileError.InvalidJson, ReadError(json).Error);
    }

    [Fact]
    public void Read_NewerVersion_ThrowsWrongFormat()
    {
        Assert.Equal(DataFileError.WrongFormat,
            ReadError("""{ "App": "FinTrackr", "Version": 99, "Transactions": [] }""").Error);
    }

    [Fact]
    public void FromFileName_ChoosesFormatByExtension()
    {
        Assert.IsType<JsonTransactionFormat>(TransactionFileFormats.FromFileName("backup.JSON"));
        Assert.IsType<CsvTransactionFormat>(TransactionFileFormats.FromFileName("export.csv"));

        var ex = Assert.Throws<DataFileException>(() => TransactionFileFormats.FromFileName("bild.png"));
        Assert.Equal(DataFileError.UnknownFileType, ex.Error);
    }
}
