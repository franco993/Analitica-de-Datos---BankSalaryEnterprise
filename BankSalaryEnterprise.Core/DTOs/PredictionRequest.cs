namespace BankSalaryEnterprise.Core.DTOs;

public class PredictionRequest
{
    public int Age { get; set; }
    public string Job { get; set; } = string.Empty;
    public string Marital { get; set; } = string.Empty;
    public string Education { get; set; } = string.Empty;
    public string Default { get; set; } = "no";
    public int Balance { get; set; }
    public string Housing { get; set; } = "no";
    public string Loan { get; set; } = "no";
    public string Contact { get; set; } = "cellular";
    public int Day { get; set; } = 15;
    public string Month { get; set; } = "may";
    public int Duration { get; set; }
    public int Campaign { get; set; } = 1;
    public int Pdays { get; set; } = -1;
    public int Previous { get; set; } = 0;
    public string Poutcome { get; set; } = "unknown";
}