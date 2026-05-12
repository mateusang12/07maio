using Academicos.Data;
using Academicos.Repositories;
using Academicos.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar o Contexto para usar o MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Adicionar Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Adicionei o Swagger para facilitar seus testes

// 3. Injeção de Dependência (Registro dos seus Repositories e Services)
// Isso é o que faz as Interfaces funcionarem nas Classes
builder.Services.AddScoped<IAcademicoRepository, AcademicoRepository>();
builder.Services.AddScoped<IAcademicoService, AcademicoService>();
builder.Services.AddScoped<IProfessorRepository, ProfessorRepository>();

// 4. Configuração de CORS (Opcional, mas importante para o seu Front-end)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// 1. No topo, nas configurações de serviços:
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();
app.UseDefaultFiles(); // Faz o app procurar pelo index.html automaticamente
app.UseStaticFiles();  // Permite servir arquivos da pasta wwwroot
app.Run();