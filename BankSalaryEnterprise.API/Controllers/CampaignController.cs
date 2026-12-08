using BankSalaryEnterprise.Core.DTOs;
using BankSalaryEnterprise.Infrastructure.Services;
using BankSalaryEnterprise.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BankSalaryEnterprise.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CampaignController (CampaignRepository repository, MLPredictionService predictionService, SalaryBulkImportService salaryBulkImportService) : ControllerBase
{
    [HttpGet("contacs")]
    public async Task<IActionResult> GetContacts([FromQuery] int top = 50)
    {
        try
        {
            var contacts = await repository.GetContactsSummaryAsync(top);
            return Ok(contacts);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("kpis")]
    public async Task<IActionResult> GetKpis()
    {
        try
        {
            var kpis = await repository.GetCampaignKpisAsync();
            return Ok(kpis);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("predict")]
    public async Task<IActionResult> PredictCustomer([FromBody] PredictionRequest request, [FromQuery] bool persistToDb = false)
    {
        try
        {
            var result = await predictionService.PredictDepositAsync(request);
            object? dbIds = null;

            if (persistToDb)
            {
                var created = await repository.InsertBankContactAsync(request, result.Prediction);
                dbIds = new { created.ClienteId, created.ContactId };
            }

            return Ok(new
            {
                result.Success,
                result.Prediction,
                result.Probability,
                result.Engine,
                result.Message,
                Persisted = dbIds
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new { error = e.Message });
        }
    }
    
    [HttpPost("import-salaries")]
    public async Task<IActionResult> ImportSalaries([FromQuery] string? filePath = null, [FromQuery] int? maxRows = null)
    {
        try
        {
            string path = string.IsNullOrWhiteSpace(filePath)
                ? Path.Combine(AppContext.BaseDirectory, "data", "ds_salaries.csv")
                : filePath;

            int inserted = await salaryBulkImportService.ImportFromCsvAsync(path, maxRows);
            return Ok(new { success = true, importedRows = inserted, sourceFile = path });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, error = ex.Message });
        }
    }
}