using FinTrackr.Models;
using FinTrackr.Services.Files;

namespace FinTrackr.Tests;

public class CsvTransactionFormatTests
{
    private readonly CsvTransactionFormat _csv = new();

    private IReadOnlyList<Transaction> Read(string text) => _csv.Read(new StringReader(text));

    private DataFileException ReadError(string text) => Assert.Throws<DataFileException>(() => Read(text));

    [Fact]
    public void WriteThenRead_GivesSameTransactions()
    {
        var original = new List<Transaction>
        {
            new Expense("Kaffe, \"to go\"", 39.50m, new DateTime(2026, 12, 1), Category.Food),
            new Income("Lön", 25000, new DateTime(2026, 12, 25), Category.Salary),
        };

        var writer = new StringWriter();
        _csv.Write(original, writer);
        var copy = Read(writer.ToString());

        Assert.Equal(2, copy.Count);
        Assert.IsType<Expense>(copy[0]);
        Assert.Equal("Kaffe, \"to go\"", copy[0].Description); // komma och citattecken klarar sig
        Assert.Equal(39.50m, copy[0].Amount);
        Assert.Equal(original[0].Id, copy[0].Id);
        Assert.IsType<Income>(copy[1]);
        Assert.Equal(Category.Salary, copy[1].Category);
    }

    [Fact]
    public void Read_AcceptsSwedishExcelFormat()
    {
        // Semikolon, svenska rubriker, svenska namn och decimalkomma. Ingen Id-kolumn.
        var result = Read("Datum;Typ;Beskrivning;Kategori;Belopp\n2026-12-01;Utgift;ICA;Mat;1 234,50\n");

        Transaction t = Assert.Single(result);
        Assert.IsType<Expense>(t);
        Assert.Equal(Category.Food, t.Category);
        Assert.Equal(1234.50m, t.Amount);
        Assert.NotEqual(Guid.Empty, t.Id);
    }

    [Fact]
    public void Read_SkipsEmptyLines()
    {
        var result = Read("Date,Type,Description,Category,Amount\n\n2026-12-01,expense,ICA,Food,10\n\n");

        Assert.Single(result);
    }

    [Fact]
    public void Read_EmptyFile_Throws()
    {
        Assert.Equal(DataFileError.EmptyFile, ReadError("").Error);
        Assert.Equal(DataFileError.EmptyFile, ReadError("\n  \n").Error);
    }

    [Fact]
    public void Read_WrongHeader_Throws()
    {
        Assert.Equal(DataFileError.WrongFormat, ReadError("Namn,Telefon\nAnna,0701234567").Error);
    }

    [Theory]
    [InlineData("2026-12-01,expense,ICA,Food,tolv", DataFileError.InvalidAmount)]
    [InlineData("2026-12-01,expense,ICA,Food,-50", DataFileError.InvalidAmount)]
    [InlineData("2026-12-01,expense,ICA,Food,0", DataFileError.InvalidAmount)]
    [InlineData("01/12/2026,expense,ICA,Food,50", DataFileError.InvalidDate)]
    [InlineData("2026-13-01,expense,ICA,Food,50", DataFileError.InvalidDate)]
    [InlineData("2026-12-01,gåva,ICA,Food,50", DataFileError.InvalidType)]
    [InlineData("2026-12-01,expense,ICA,Godis,50", DataFileError.UnknownCategory)]
    [InlineData("2026-12-01,expense,ICA,50", DataFileError.WrongColumnCount)]
    [InlineData("2026-12-01,expense,\"ICA,Food,50", DataFileError.WrongColumnCount)]
    public void Read_BadRow_ThrowsWithLineNumber(string badRow, DataFileError expected)
    {
        string text = "Date,Type,Description,Category,Amount\n2026-12-01,expense,OK-rad,Food,10\n" + badRow;

        DataFileException ex = ReadError(text);

        Assert.Equal(expected, ex.Error);
        Assert.Equal(3, ex.LineNumber); // rubrik = rad 1, OK-rad = rad 2
    }

    [Fact]
    public void Read_InvalidId_Throws()
    {
        var ex = ReadError("Id,Date,Type,Description,Category,Amount\ninte-ett-id,2026-12-01,expense,ICA,Food,10");

        Assert.Equal(DataFileError.InvalidId, ex.Error);
    }

    [Theory]
    [InlineData("642.50", "642.50")]
    [InlineData("642,50", "642.50")]
    [InlineData("1 000", "1000")]
    [InlineData("0.005", "0.01")] // avrundas till hela ören
    public void TryParseAmount_ParsesValidAmounts(string text, string expected)
    {
        Assert.True(CsvTransactionFormat.TryParseAmount(text, out decimal amount));
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), amount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("-5")]
    [InlineData("0,001")] // blir 0 efter avrundning
    public void TryParseAmount_RejectsInvalidAmounts(string text)
    {
        Assert.False(CsvTransactionFormat.TryParseAmount(text, out _));
    }

    [Fact]
    public void SplitLine_HandlesQuotes()
    {
        var fields = CsvTransactionFormat.SplitLine("a,\"b,c\",\"d \"\"e\"\"\"", ',');

        Assert.Equal(["a", "b,c", "d \"e\""], fields);
    }
}
