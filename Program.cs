var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content(
    $"""
    <!doctype html><meta charset="utf-8"><title>pier sample · dotnet</title>
    <main style="font-family:system-ui;margin:3rem auto;max-width:34rem;line-height:1.7">
    <h1>pier sample · ASP.NET Core</h1>
    <p>.NET {Environment.Version} · dotnet publish 결과를 aspnet 런타임에서 실행합니다.</p>
    <p><a href="/healthz">/healthz</a></p></main>
    """, "text/html; charset=utf-8"));

app.MapGet("/healthz", () => Results.Json(new { ok = true, dotnet = Environment.Version.ToString() }));

app.Run();
