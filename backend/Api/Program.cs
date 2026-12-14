using Dapper;
using Npgsql;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

var connectionString =
	builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.Local.json");

DefaultTypeMap.MatchNamesWithUnderscores = true;

var connectionString =
	builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.Local.json");

DefaultTypeMap.MatchNamesWithUnderscores = true;

var connectionString =
	builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.Local.json");

DefaultTypeMap.MatchNamesWithUnderscores = true;

var connectionString =
	builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.Local.json");

DefaultTypeMap.MatchNamesWithUnderscores = true;

var connectionString =
	builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.Local.json");

DefaultTypeMap.MatchNamesWithUnderscores = true;

var connectionString =
	builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.Local.json");

DefaultTypeMap.MatchNamesWithUnderscores = true;

var connectionString =
	builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.Local.json");

DefaultTypeMap.MatchNamesWithUnderscores = true;

var connectionString =
	builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.Local.json");

DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
	options.AddPolicy(
		"FrontendDev",
		policy =>
		{
			policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
		}
	);
});

var app = builder.Build();

app.MapGet(
	"/api/health/db",
	async () =>
	{
		await using var conn = new NpgsqlConnection(connectionString);

		var result = await conn.ExecuteScalarAsync<int>("SELECT 1");

		return result == 1 ? Results.Ok() : Results.Problem("Database health check failed");
	}
);

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.MapScalarApiReference();
	app.UseCors("FrontendDev");
}
else
{
	app.UseHttpsRedirection();
}

app.Run();
