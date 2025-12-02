using Microsoft.EntityFrameworkCore;
using Shared;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração do Banco de Dados (Em Memória - conforme sua escolha final)
// Usamos "InMemory" para garantir que rode sem erros de conexão/senha
builder.Services.AddDbContext<VotacaoContext>(options =>
    options.UseInMemoryDatabase("VotacaoDb"));

// 2. Configurar Cache em Memória
builder.Services.AddMemoryCache();

// 3. Configurar CORS (Para o Blazor poder acessar a API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirBlazor",
        policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();

var app = builder.Build();

// Criar o banco e dados iniciais automaticamente
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VotacaoContext>();
    db.Database.EnsureCreated();
}

// Configuração do Pipeline HTTP
app.UseCors("PermitirBlazor");
app.UseAuthorization();
app.MapControllers();

// Roda a API na porta 5000
app.Run("http://localhost:5000");
