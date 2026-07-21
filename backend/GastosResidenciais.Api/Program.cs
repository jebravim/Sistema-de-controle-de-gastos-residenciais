using GastosResidenciais.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- Serviços -------------------------------------------------------------

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Faz o JSON tratar enums (como TipoTransacao) como texto
        // ("Despesa"/"Receita") em vez de número, tanto ao receber
        // quanto ao devolver dados — é assim que o front-end espera.
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Banco SQLite baseado em arquivo: garante que os dados persistam em disco
// e continuem disponíveis mesmo depois de a aplicação ser fechada e reaberta.
// A string de conexão está em appsettings.json (chave "DefaultConnection").
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS liberado para o front-end React (que roda em uma porta diferente,
// tipicamente http://localhost:5173 com Vite) poder chamar a API.
const string CorsPolicy = "FrontendPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ---- Garante que o banco de dados e as tabelas existam ao iniciar --------
// EnsureCreated() cria o arquivo gastos.db e o schema na primeira execução,
// sem exigir a ferramenta `dotnet ef` (migrations) para rodar o projeto.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ---- Pipeline HTTP ----------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsPolicy);
app.UseAuthorization();
app.MapControllers();

app.Run();
