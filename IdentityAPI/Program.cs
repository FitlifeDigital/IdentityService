using IdentityAPI.Repositories;
using IdentityAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddSingleton<IUserRepo, InMemoryUserRepo>();
builder.Services.AddSingleton<TokenService>();

var app = builder.Build();

app.MapControllers();

app.Run();