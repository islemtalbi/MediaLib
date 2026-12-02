var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// CORS : seule l'application Blazor (port 7100) peut appeler la Gateway
builder.Services.AddCors(o => o.AddPolicy("blazor", p => p
    .WithOrigins("https://localhost:7100")
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

app.UseCors();
app.MapReverseProxy();

app.Run();