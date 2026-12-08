using BankSalaryEnterprise.Infrastructure.Repositories;
using BankSalaryEnterprise.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Servicios de controladores y OpenAPI nativo de .NET 9
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 2. Repositorio con conexión a Azure SQL
builder.Services.AddScoped<CampaignRepository>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    string connectionString = configuration.GetConnectionString("AzureSQLConnection")
                              ?? throw new InvalidOperationException("La cadena de conexión 'AzureSQLConnection' no está configurada.");
    return new CampaignRepository(connectionString);
    
    builder.Services.AddScoped<SalaryBulkImportService>(_ => new SalaryBulkImportService(connectionString));

// 3. Servicio de predicción / scoring
});

// 3. Servicio de predicción / scoring
builder.Services.AddSingleton<MLPredictionService>();

// 4. Política CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

// 5. Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();