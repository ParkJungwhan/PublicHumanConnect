using System.Text.Json;
using Neo4j.Driver;
using PHC.Server.Services;

namespace PHC.Server;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // === Neo4j 연결 정보 (환경변수/설정에서 주입) ===
        var neo4jUri = Environment.GetEnvironmentVariable("Neo4j:Uri") ?? "neo4j://127.0.0.1:7687";
        var neo4jUser = Environment.GetEnvironmentVariable("Neo4j:User") ?? "neo4j";
        var neo4jPass = Environment.GetEnvironmentVariable("Neo4j:Pass") ?? "1q2w3e4r";

        await using var driver = GraphDatabase.Driver(neo4jUri, AuthTokens.Basic(neo4jUser, neo4jPass));
        await driver.VerifyConnectivityAsync();

        // Neo4j Driver & Services
        builder.Services.AddSingleton<IDriver>(_ => driver);
        builder.Services.AddSingleton<IGraphService, GraphService>();
        builder.Services.AddScoped<IGraphWriteService, GraphWriteService>();

        // JSON: camelCase 유지, null 무시 안 함(라이브러리 키는 소문자에 맞게 DTO에서 지정)
        builder.Services.ConfigureHttpJsonOptions(o =>
        {
            o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            o.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never;
        });

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // simple api
        //app.MapGet("/", () => Results.Redirect("/health"));
        app.MapGet("/health", () => new { ok = true });

        app.UseDefaultFiles();
        app.UseStaticFiles();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.MapFallbackToFile("/index.html");

        app.Run();
    }
}