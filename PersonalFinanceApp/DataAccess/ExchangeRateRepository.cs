using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class ExchangeRateRepository
{
    public async Task<List<ExchangeRate>> GetAllAsync()
    {
        var list = new List<ExchangeRate>();
        const string sql = "SELECT Currency, RateToVND, UpdatedAt FROM ExchangeRates";

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
        {
            list.Add(new ExchangeRate
            {
                Currency = rdr.GetString(0),
                RateToVND = rdr.GetDecimal(1),
                UpdatedAt = rdr.GetDateTime(2)
            });
        }

        return list;
    }

    public async Task UpsertAsync(ExchangeRate rate)
    {
        const string sql = """
            MERGE ExchangeRates AS target
            USING (SELECT @Currency AS Currency) AS source
            ON target.Currency = source.Currency
            WHEN MATCHED THEN
                UPDATE SET RateToVND = @RateToVND, UpdatedAt = SYSDATETIME()
            WHEN NOT MATCHED THEN
                INSERT (Currency, RateToVND) VALUES (@Currency, @RateToVND);
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Currency", rate.Currency);
        cmd.Parameters.AddWithValue("@RateToVND", rate.RateToVND);
        await cmd.ExecuteNonQueryAsync();
    }
}