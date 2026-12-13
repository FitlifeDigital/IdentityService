using IdentityAPI.Repositories;
using IdentityAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Binder "Jwt"-sektionen fra appsettings.json / miljøvariabler (Jwt__Key osv.) til JwtSettings via Options-mønstret,
// så signeringsnøglen kan injiceres udefra i Docker og CI uden at ligge hardcoded i kildekoden.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

// Registrerer bruger-repositoriet bag et interface (Dependency Inversion).
// Det giver løs kobling, gør controlleren nem at unit-teste med Moq og gør det muligt
// senere at udskifte in-memory-listen med en rigtig database uden at ændre AuthController.
builder.Services.AddSingleton<IUserRepo, InMemoryUserRepo>();

// TokenService er tilstandsløs (stateless) og kan derfor genbruges som singleton.
builder.Services.AddSingleton<TokenService>();

var app = builder.Build();

app.MapControllers();

app.Run();