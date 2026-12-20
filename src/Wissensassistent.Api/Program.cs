using Wissensassistent.Api;
using Wissensassistent.Core;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;

builder.Services.AddSingleton(_ => Datenbank.Erstelle(cfg.GetConnectionString("Wissen") ?? Datenbank.StandardVerbindung));
builder.Services.AddSingleton<ILlm>(_ => new OllamaLlm(
    new HttpClient { BaseAddress = new Uri(cfg["Ollama:Url"] ?? "http://localhost:11434/"), Timeout = TimeSpan.FromMinutes(5) },
    cfg["Ollama:Embedding"], cfg["Ollama:Chat"]));
builder.Services.AddSingleton(sp =>
{
    var modus = Enum.Parse<Suchmodus>(cfg["Suche:Modus"] ?? nameof(Suchmodus.Vektor), ignoreCase: true);
    return new Assistent(new Suche(sp.GetRequiredService<Npgsql.NpgsqlDataSource>(), modus, sp.GetRequiredService<ILlm>()), sp.GetRequiredService<ILlm>());
});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

// Kein echtes Login (Spec): die Persona kommt mit jeder Anfrage.
app.MapGet("/api/personas", () => Personas.Alle);

// Gespeicherte Eval-Läufe für die Diagramme: pro Konfiguration der neueste Lauf auf dem Test-Split.
app.MapGet("/api/laeufe", (IWebHostEnvironment env) =>
{
    var ordner = Path.Combine(env.ContentRootPath, cfg["Laeufe:Ordner"] ?? "laeufe");
    if (!Directory.Exists(ordner)) return Results.Text("[]", "application/json");
    var neueste = Directory.EnumerateFiles(ordner, "*_test_*.json").Order(StringComparer.Ordinal)
        .GroupBy(d => Path.GetFileName(d)[16..]) // Dateiname ohne Zeitstempel "yyyyMMdd-HHmmss_" = Konfiguration
        .Select(g => File.ReadAllText(g.Last()));
    return Results.Text($"[{string.Join(',', neueste)}]", "application/json");
});

app.MapPost("/api/fragen", async (FrageAnfrage anfrage, Assistent assistent) =>
{
    var nutzer = Personas.Alle.FirstOrDefault(p => p.Id == anfrage.PersonaId);
    if (nutzer is null) return Results.BadRequest("Unbekannte Persona");
    if (string.IsNullOrWhiteSpace(anfrage.Frage) || anfrage.Frage.Length > 2000) return Results.BadRequest("Frage fehlt oder ist zu lang");

    var antwort = await assistent.BeantworteAsync(nutzer, anfrage.Frage);
    var treffer = antwort.Treffer.ToDictionary(t => t.ChunkId);
    return Results.Ok(new FrageAntwort(antwort.Text, antwort.Enthaltung,
        [.. antwort.Quellen.Select(q => treffer[q.ChunkId]).Select(t => new Quellenauszug(t.DokumentId, t.ChunkId, t.Titel, t.Pfad, t.Text))]));
});

app.Run();

namespace Wissensassistent.Api
{
    public sealed record FrageAnfrage(string PersonaId, string Frage);
    public sealed record Quellenauszug(string DokumentId, string ChunkId, string Titel, string Pfad, string Text);
    public sealed record FrageAntwort(string Text, bool Enthaltung, IReadOnlyList<Quellenauszug> Quellen);
}
