using System.Data;
using System.Globalization;
using BankSalaryEnterprise.Core.DTOs;
using Microsoft.Data.SqlClient;

namespace BankSalaryEnterprise.Infrastructure.Services;

public class SalaryBulkImportService
{
    private readonly string _connectionString;

    public SalaryBulkImportService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<int> ImportFromCsvAsync(string csvFilePath, int? maxRows = null)
    {
        if (!File.Exists(csvFilePath))
            throw new FileNotFoundException($"No se encontró el archivo CSV en: {csvFilePath}");

        var dataTable = new DataTable();
        dataTable.Columns.Add("WorkYear", typeof(int));
        dataTable.Columns.Add("ExperienceLevel", typeof(string));
        dataTable.Columns.Add("EmploymentType", typeof(string));
        dataTable.Columns.Add("JobTitle", typeof(string));
        dataTable.Columns.Add("Salary", typeof(decimal));
        dataTable.Columns.Add("SalaryCurrency", typeof(string));
        dataTable.Columns.Add("SalaryInUsd", typeof(decimal));
        dataTable.Columns.Add("EmployeeResidence", typeof(string));
        dataTable.Columns.Add("RemoteRatio", typeof(int));
        dataTable.Columns.Add("CompanyLocation", typeof(string));
        dataTable.Columns.Add("CompanySize", typeof(string));

        using var reader = new StreamReader(csvFilePath);
        string? headerLine = await reader.ReadLineAsync();
        if (headerLine is null) return 0;

        int importedCount = 0;
        string? line;

        while ((line = await reader.ReadLineAsync()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (maxRows.HasValue && importedCount >= maxRows.Value) break;

            // Soporta CSV separado por coma (ignora comas dentro de comillas simples/dobles si las hubiera)
            var cols = SplitCsvLine(line);
            if (cols.Count < 11) continue;

            // Ajuste típico si ds_salaries.csv trae columna índice al inicio (ej. "0,2023,MI,...")
            int offset = cols.Count > 11 && int.TryParse(cols[0], out _) ? 1 : 0;

            if (!int.TryParse(cols[offset + 0], out int workYear)) continue;
            string experienceLevel = Clean(cols[offset + 1]);
            string employmentType = Clean(cols[offset + 2]);
            string jobTitle = Clean(cols[offset + 3]);
            if (!decimal.TryParse(cols[offset + 4], NumberStyles.Any, CultureInfo.InvariantCulture,
                    out decimal salary)) continue;
            string salaryCurrency = Clean(cols[offset + 5]);
            if (!decimal.TryParse(cols[offset + 6], NumberStyles.Any, CultureInfo.InvariantCulture,
                    out decimal salaryInUsd)) continue;
            string employeeResidence = Clean(cols[offset + 7]);
            if (!int.TryParse(cols[offset + 8], out int remoteRatio)) continue;
            string companyLocation = Clean(cols[offset + 9]);
            string companySize = Clean(cols[offset + 10]);

            dataTable.Rows.Add(
                workYear,
                experienceLevel,
                employmentType,
                jobTitle,
                salary,
                salaryCurrency,
                salaryInUsd,
                employeeResidence,
                remoteRatio,
                companyLocation,
                companySize
            );

            importedCount++;
        }

        if (dataTable.Rows.Count == 0) return 0;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.TableLock, null)
        {
            // Ajusta el nombre de tabla destino según tu esquema SQL (ej. dbo.FactSalaryRecord o una tabla staging)
            DestinationTableName = "dbo.FactSalaryRecord",
            BatchSize = 2000,
            BulkCopyTimeout = 120
        };

        // Mapea explícitamente las columnas del DataTable a las de tu tabla SQL
        bulkCopy.ColumnMappings.Add("WorkYear", "WorkYear");
        bulkCopy.ColumnMappings.Add("ExperienceLevel", "ExperienceLevel");
        bulkCopy.ColumnMappings.Add("EmploymentType", "EmploymentType");
        bulkCopy.ColumnMappings.Add("JobTitle", "JobTitle");
        bulkCopy.ColumnMappings.Add("Salary", "Salary");
        bulkCopy.ColumnMappings.Add("SalaryCurrency", "SalaryCurrency");
        bulkCopy.ColumnMappings.Add("SalaryInUsd", "SalaryInUsd");
        bulkCopy.ColumnMappings.Add("EmployeeResidence", "EmployeeResidence");
        bulkCopy.ColumnMappings.Add("RemoteRatio", "RemoteRatio");
        bulkCopy.ColumnMappings.Add("CompanyLocation", "CompanyLocation");
        bulkCopy.ColumnMappings.Add("CompanySize", "CompanySize");

        await bulkCopy.WriteToServerAsync(dataTable);
        return dataTable.Rows.Count;
    }

    private static string Clean(string value) =>
        value.Trim().Trim('"');

    private static List<string> SplitCsvLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        var current = new System.Text.StringBuilder();

        foreach (char c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        result.Add(current.ToString());
        return result;
    }
}
