using System.Diagnostics;
using System.Text.Json;
using BankSalaryEnterprise.Core.DTOs;
using Microsoft.Extensions.Configuration;

namespace BankSalaryEnterprise.Infrastructure.Services;

public class MLPredictionService(IConfiguration configuration)
{
    private readonly string _modelPath = configuration["MLModelSettings:ModelPath"] ?? "models/best_bank_model.pkl";
    private readonly string _pythonExecutable = configuration["MLModelSettings:PythonExecutable"] ?? "python";

    public async Task<PredictionResult> PredictDepositAsync(PredictionRequest request)
    {
        var resolvedModelPath = ResolveModelPath(_modelPath);
        if (resolvedModelPath is not null)
        {
            try
            {
                return await ScoreWithPythonModelAsync(resolvedModelPath, request);
            }
            catch
            {
                
            }
        }
        
        double fallbackScore = Math.Clamp(
            (request.Duration / 600.0) * 0.65 + (request.Balance > 1000 ? 0.2 : 0.05) +
            (string.Equals(request.Poutcome, "success", StringComparison.OrdinalIgnoreCase) ? 0.25 : 0.0),
            0.0,
            0.99
        );

        bool accepted = fallbackScore >= 0.5;
        return new PredictionResult
        {
            Success = true,
            Prediction = accepted ? "yes" : "no",
            Probability = Math.Round(fallbackScore, 4),
            Engine = "FallbackHeuristic",
            Message = accepted
                ? "El cliente tiene alta probabilidad de aceptar el depósito."
                : "Baja probabilidad de conversión."
        };
    }
    
    private static string? ResolveModelPath(string configuredPath)
    {
        string[] candidates =
        [
            configuredPath,
            Path.Combine(AppContext.BaseDirectory, configuredPath),
            Path.Combine("..", "..", "..", "..", "4. ML_DeepLearning", "models", "best_bank_model.pkl")
        ];

        return candidates.FirstOrDefault(File.Exists);
    }
    
    private async Task<PredictionResult> ScoreWithPythonModelAsync(string modelPath, PredictionRequest request)
    {
        string payloadJson = JsonSerializer.Serialize(new
        {
            model_path = Path.GetFullPath(modelPath),
            features = new
            {
                age = request.Age,
                job = request.Job,
                marital = request.Marital,
                education = request.Education,
                @default = request.Default,
                balance = request.Balance,
                housing = request.Housing,
                loan = request.Loan,
                contact = request.Contact,
                day = request.Day,
                month = request.Month,
                duration = request.Duration,
                campaign = request.Campaign,
                pdays = request.Pdays,
                previous = request.Previous,
                poutcome = request.Poutcome
            }
        });

        string inlineScript = """
            import sys, json, joblib, pandas as pd
            payload = json.loads(sys.stdin.read())
            model, encoders = joblib.load(payload["model_path"])
            row = payload["features"]
            df = pd.DataFrame([row])
            for col, le in encoders.items():
                if col in df.columns:
                    val = str(df[col].iloc[0])
                    df[col] = le.transform([val if val in le.classes_ else le.classes_[0]])
            proba = float(model.predict_proba(df)[0][1])
            print(json.dumps({"probability": proba}))
            """;

        var psi = new ProcessStartInfo
        {
            FileName = _pythonExecutable,
            Arguments = "-c \"" + inlineScript.Replace("\"", "\\\"") + "\"",
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi) ?? throw new InvalidOperationException("No se pudo iniciar Python.");
        await process.StandardInput.WriteAsync(payloadJson);
        process.StandardInput.Close();

        string stdout = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0 || string.IsNullOrWhiteSpace(stdout))
            throw new InvalidOperationException("Error al ejecutar inferencia en Python.");

        using var doc = JsonDocument.Parse(stdout);
        double prob = doc.RootElement.GetProperty("probability").GetDouble();
        bool accepted = prob >= 0.5;

        return new PredictionResult
        {
            Success = true,
            Prediction = accepted ? "yes" : "no",
            Probability = Math.Round(prob, 4),
            Engine = "PythonJoblibModel",
            Message = accepted
                ? "El cliente tiene alta probabilidad de aceptar el depósito."
                : "Baja probabilidad de conversión."
        };
    }
}