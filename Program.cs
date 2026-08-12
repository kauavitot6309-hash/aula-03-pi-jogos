var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "lisa de jogos gratis");

app.Run();




