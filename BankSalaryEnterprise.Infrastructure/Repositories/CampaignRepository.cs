using System.Data;
using BankSalaryEnterprise.Core.DTOs;
using BankSalaryEnterprise.Core.Entities;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BankSalaryEnterprise.Infrastructure.Repositories;

public class CampaignRepository(string connectionString)
{
    private readonly string _connectionString = connectionString;

    public async Task<IEnumerable<BankContact>> GetContactsSummaryAsync(int top = 50)
    {
        await using var db = new SqlConnection(_connectionString);
        const string sql = """
                           SELECT TOP (@TopRows)
                               f.ContactID AS ContactId,
                               c.ClienteID AS ClienteId,
                               c.Age,
                               c.Job,
                               c.Marital,
                               c.Education,
                               c.Balance,
                               f.ContactType,
                               f.DurationSeconds,
                               f.POutcome,
                               f.DepositResult
                           FROM FactCampaignContact f
                           INNER JOIN DimCliente c ON f.ClienteID = c.ClienteID
                           ORDER BY f.ContactID DESC;
                           """;

        return await db.QueryAsync<BankContact>(sql, new { TopRows = top });
    }
    
    public async Task<(int ClienteId, int ContactId)> InsertBankContactAsync(
        PredictionRequest request,
        string depositResult)
    {
        await using var db = new SqlConnection(_connectionString);
        var parameters = new
        {
            request.Age,
            request.Job,
            request.Marital,
            request.Education,
            DefaultStatus = request.Default,
            request.Balance,
            request.Housing,
            request.Loan,
            ContactType = request.Contact,
            ContactDay = request.Day,
            ContactMonth = request.Month,
            DurationSeconds = request.Duration,
            CampaignCount = request.Campaign,
            PDays = request.Pdays,
            PreviousCount = request.Previous,
            POutcome = request.Poutcome,
            DepositResult = depositResult
        };

        var ids = await db.QueryFirstOrDefaultAsync<(int ClienteId, int ContactId)>(
            "dbo.sp_InsertBankContact",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        return ids;
    }

    public async Task<object> GetCampaignKpisAsync()
    {
        await using var db = new SqlConnection(_connectionString);
        using var multi = await db.QueryMultipleAsync(
            "dbo.sp_CalculateCampaignKPIs",
            commandType: CommandType.StoredProcedure
        );

        var globalKpi = await multi.ReadFirstOrDefaultAsync();
        var byContactType = (await multi.ReadAsync()).ToList();
        var byJob = (await multi.ReadAsync()).ToList();

        return new
        {
            Global = globalKpi,
            ByContactType = byContactType,
            ByJob = byJob
        };
    }
}