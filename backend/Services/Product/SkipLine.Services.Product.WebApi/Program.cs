using Serilog;

var builder = WebApplication.CreateBuilder(args);


// Serilog config ayarları
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration) // appsettings.json'dan okur
    .Enrich.FromLogContext()
    .WriteTo.Console() // Konsola renklendirilmiş log basar
    .CreateLogger();

// 2. .NET host'una Serilog'u varsayılan logger olarak tanıt
builder.Host.UseSerilog();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.Run();
