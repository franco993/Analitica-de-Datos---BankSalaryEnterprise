namespace BankSalaryEnterprise.Core.DTOs;

public class SalaryRecordCsvDto
{
    public int WorkYear { get; set; }
    public string ExperienceLevel { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string SalaryCurrency { get; set; } = string.Empty;
    public decimal SalaryInUsd { get; set; }
    public string EmployeeResidence { get; set; } = string.Empty;
    public int RemoteRatio { get; set; }
    public string CompanyLocation { get; set; } = string.Empty;
    public string CompanySize { get; set; } = string.Empty;
    
}