using Portafolio.Application;
using Portafolio.Infrastructure;
using Portafolio.WebApi.Controllers.V1;
using Portafolio.WebApi.Extensions;

const string corsPolicy = "corspolicy";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Activa el explorador de endpoints (imprescindible para Minimal APIs)
builder.Services.AddEndpointsApiExplorer();

// Add extensions
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddDbContextExtensions(builder.Configuration);
builder.Services.AddSwaggerExtensions(builder.Configuration);
builder.Services.AddCorsExtensions(builder.Configuration, corsPolicy);

// Cachea en memoria la respuesta del currículum para no consultar la base en cada visita.
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(CurriculumController.CachePolicy, policy => policy
        .Expire(TimeSpan.FromSeconds(60))
        .SetVaryByHeader("Origin")
        .Tag("curriculum"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(corsPolicy);

app.UseOutputCache();

app.UseAuthorization();

app.MapControllers();

app.Run();
