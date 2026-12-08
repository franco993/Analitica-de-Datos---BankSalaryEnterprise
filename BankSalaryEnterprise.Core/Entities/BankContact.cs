namespace BankSalaryEnterprise.Core.Entities;

public class BankContact
{
    public int ContactId { get; set; }
    public int ClienteId { get; set; }
    public int Age { get; set; }
    public string Job { get; set; } = string.Empty;
    public string Marital { get; set; } = string.Empty;
    public string Education { get; set; } = string.Empty;
    public int Balance { get; set; }
    public string ContactType { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public string POutcome { get; set; } = string.Empty;
    public string DepositResult { get; set; } = string.Empty;
}