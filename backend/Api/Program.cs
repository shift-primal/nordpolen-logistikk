using System.Text.Json.Serialization;
using Api.Features.Children;
using Api.Features.Dashboard;
using Api.Features.Events;
using Api.Features.Health;
using Api.Features.Wishes;
using Dapper;
using Npgsql;
using Scalar.AspNetCore;

DotNetEnv.Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

var dbUrl =
	builder.Configuration["DATABASE_URL"]
	?? throw new InvalidOperationException(
		"Missing DATABASE_URL. Copy and rename .env.example to .env and fill it in."
	);

var connectionString = ToNpgsqlConnectionString(dbUrl);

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
builder.Services.AddNpgsqlDataSource(connectionString);

builder.Services.AddScoped<ChildRepository>();
builder.Services.AddScoped<EventRepository>();
builder.Services.AddScoped<WishRepository>();
builder.Services.AddScoped<DashboardRepository>();

builder.Services.AddValidation();
builder.Services.ConfigureHttpJsonOptions(o =>
	o.SerializerOptions.Converters.Add(new JsonStringEnumConverter())
);

var app = builder.Build();

app.MapHealthEndpoints();
app.MapChildrenEndpoints();
app.MapEventsEndpoints();
app.MapWishesEndpoints();
app.MapDashboardEndpoints();

// In the container the built frontend sits in wwwroot: serve it, and send
// client-side routes to index.html. Unknown /api paths still return 404.
app.UseDefaultFiles();
app.UseStaticFiles();
app.Map("/api/{**rest}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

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

return;

static string ToNpgsqlConnectionString(string url)
{
	if (
		!Uri.TryCreate(url, UriKind.Absolute, out var uri)
		|| (uri.Scheme != "postgresql" && uri.Scheme != "postgres")
	)
	{
		throw new InvalidOperationException(
			"DATABASE_URL must be a postgresql:// URL. Copy the connection URL from the Neon dashboard."
		);
	}

	var user = uri.UserInfo.Split(':', 2);
	return new NpgsqlConnectionStringBuilder
	{
		Host = uri.Host,
		Port = uri.Port > 0 ? uri.Port : 5432,
		Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
		Username = Uri.UnescapeDataString(user[0]),
		Password = user.Length > 1 ? Uri.UnescapeDataString(user[1]) : null,
		SslMode = SslMode.Require,
	}.ConnectionString;
}
