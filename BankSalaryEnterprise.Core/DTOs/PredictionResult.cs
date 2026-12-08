namespace BankSalaryEnterprise.Core.DTOs;

public class PredictionResult
{
    public bool Success { get; set; }
    public string Prediction { get; set; } = "no";
    public double Probability { get; set; }
    public string Engine { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}