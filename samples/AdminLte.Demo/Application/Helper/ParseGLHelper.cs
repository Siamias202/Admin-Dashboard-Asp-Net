using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Http;
using AdminLte.Demo.Application.Mappings;
using AdminLte.Demo.Domain.Entity;

namespace AdminLte.Demo.Application.Helper;

public class GLFileParser
{
    public async Task<List<GLTransaction>> ParseGLFileAsync(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            IgnoreBlankLines = true,
            MissingFieldFound = null,
            HeaderValidated = null
        };

        using var csv = new CsvReader(reader, config);

        csv.Context.RegisterClassMap<GLTransactionMap>();

        var records = csv.GetRecords<GLTransaction>().ToList();

        foreach (var item in records)
        {
            item.UploadedFile = file.FileName;
            item.AccountNo = item.AccountNo?.Trim() ?? "";
            item.BatchId = item.BatchId?.Trim() ?? "";
            item.PostingBranch = item.PostingBranch?.Trim() ?? "";
            item.UniqueReferenceNo = item.UniqueReferenceNo?.Trim() ?? "";
            item.DebitCredit = item.DebitCredit?.Trim().ToUpperInvariant() ?? "";
            item.TransactionCode = item.TransactionCode?.Trim() ?? "";
            item.TransactionName = item.TransactionName?.Trim() ?? "";
            item.Currency = item.Currency?.Trim() ?? "";
            item.UniqueId = item.UniqueId?.Trim() ?? "";
            item.Narrative1 = item.Narrative1?.Trim() ?? "";
            item.Narrative2 = item.Narrative2?.Trim() ?? "";
            item.Narrative3 = item.Narrative3?.Trim() ?? "";
            item.Narrative4 = item.Narrative4?.Trim() ?? "";
            item.RRN = item.RRN?.Trim() ?? "";
            item.AuthCode = item.AuthCode?.Trim() ?? "";
        }

        return records;
    }
}