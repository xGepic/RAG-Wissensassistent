using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Wissensassistent.Core;

namespace Wissensassistent.Eval;

/// Statische Fassung der Webseite: zeigt die aufgezeichneten Antworten aus laeufe/, ohne Ollama und Postgres.
/// Die Dateien haben dieselbe Form wie die Antworten von /api, so bleibt index.html in beiden Modi gleich.
public static class Demo
{
    public sealed record Quelle(string DokumentId, string ChunkId, string Titel, string Pfad, string Text);
    public sealed record Aufzeichnung(string Id, string Persona, string Fragenart, string Frage, string Text, bool Enthaltung, bool? Korrekt, IReadOnlyList<Quelle> Quellen);

    // Wie istGewaehlt in index.html und Ticket 13.
    static bool Gewaehlt(Konfiguration k) => k is { Modus: Suchmodus.Vektor, EmbeddingModell: "bge-m3", ChatModell: "qwen3.6:27b" };

    static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web) { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static void Erzeuge(string laeufeOrdner, string korpusOrdner, string seite, string ausgabe)
    {
        // Pro Konfiguration (inklusive Split) der neueste Lauf, wie /api/laeufe.
        var neueste = LaufDatei.LadeAlle(laeufeOrdner).GroupBy(l => l.Konfiguration).Select(g => g.MaxBy(l => l.Zeit)!).ToList();
        var html = File.ReadAllText(seite);
        const string tag = "<html lang=\"de\">";
        if (!html.Contains(tag)) throw new InvalidDataException($"{seite}: {tag} nicht gefunden");

        Directory.CreateDirectory(Path.Combine(ausgabe, "en"));
        File.WriteAllText(Path.Combine(ausgabe, "index.html"), html.Replace(tag, "<html lang=\"de\" data-modus=\"statisch\">"));
        File.WriteAllText(Path.Combine(ausgabe, "en", "index.html"),
            Uebersetze(html, DemoEnglisch.Texte).Replace(tag, "<html lang=\"en\" data-modus=\"statisch\" data-daten=\"../\">"));
        File.WriteAllText(Path.Combine(ausgabe, "laeufe.json"), LaeufeFuerSeite(neueste.Where(l => l.Konfiguration.Split == "test").ToList()));
        File.WriteAllText(Path.Combine(ausgabe, "personas.json"), JsonSerializer.Serialize(Personas.Alle, Web));
        File.WriteAllText(Path.Combine(ausgabe, "aufzeichnungen.json"),
            JsonSerializer.Serialize(Aufzeichnungen(neueste.Where(l => Gewaehlt(l.Konfiguration)), Korpus.Lade(korpusOrdner)), Web));
    }

    // Was index.html aus den Läufen nicht liest. Die Kennzahlen stehen fertig in Metriken.
    static readonly string[] OhneErgebnis = ["Sollantwort", "ErwarteteDokumente", "Dokumentrang", "RecallAt5", "RecallAt20", "ReziprokerRang"];
    static readonly string[] OhneUrteil = ["Treu", "QuellenPraezision", "Leck", "Begruendung"];

    /// Die Läufe für die statische Seite, ohne Einrückung und nur mit dem, was index.html liest; von den
    /// abgerufenen Chunks bleiben die zitierten (für die Vorschau), ohne Text. Die vollen Läufe liegen in laeufe/.
    public static string LaeufeFuerSeite(IReadOnlyList<Lauf> laeufe)
    {
        var json = JsonNode.Parse(LaufDatei.AlsJson(laeufe))!.AsArray();
        foreach (var e in json.SelectMany(l => l!["Ergebnisse"]!.AsArray()).Select(e => e!.AsObject()))
        {
            foreach (var k in OhneErgebnis) e.Remove(k);
            if (e["Antwort"] is not JsonObject a) continue;
            a.Remove("QuellenAnteil");
            if (a["Urteil"] is JsonObject u) foreach (var k in OhneUrteil) u.Remove(k);
            var zitiert = (a["Quellen"]?.AsArray() ?? []).Select(q => (string?)q!["ChunkId"]).ToHashSet();
            a["AbgerufeneChunks"] = new JsonArray((a["AbgerufeneChunks"]?.AsArray() ?? [])
                .Where(c => zitiert.Contains((string?)c!["ChunkId"]))
                .Select(c => (JsonNode)new JsonObject { ["ChunkId"] = (string?)c!["ChunkId"], ["Pfad"] = (string?)c["Pfad"] })
                .ToArray());
        }
        return json.ToJsonString(Web);
    }

    public static string Uebersetze(string html, IEnumerable<(string De, string En)> texte)
    {
        foreach (var (de, en) in texte)
        {
            var muster = new Regex(string.Join(@"\s+", de.Split(' ').Select(Regex.Escape)));
            // Sonst bliebe nach einer Änderung an index.html stillschweigend Deutsch stehen.
            if (!muster.IsMatch(html)) throw new InvalidDataException($"Übersetzung veraltet, nicht in index.html: {de}");
            html = muster.Replace(html, en.Replace("$", "$$"));
        }
        return html;
    }

    public static IReadOnlyList<Aufzeichnung> Aufzeichnungen(IEnumerable<Lauf> laeufe, IReadOnlyList<Dokument> korpus)
    {
        var titel = korpus.ToDictionary(d => d.Id, d => d.Titel);
        var chunks = korpus.SelectMany(Chunker.Zerlege).ToDictionary(c => c.Id);
        Quelle Finde(string fall, string chunkId) => chunks.TryGetValue(chunkId, out var c)
            ? new(c.DokumentId, c.Id, titel[c.DokumentId], c.Pfad, c.Text)
            // Sonst zeigt die Seite eine Textstelle, die das Modell nie gesehen hat.
            : throw new InvalidDataException($"{fall}: Quelle '{chunkId}' gibt es im Korpus nicht mehr, erst neu messen");

        return [.. laeufe.SelectMany(l => l.Ergebnisse).Where(e => e.Antwort != null).OrderBy(e => e.Id, StringComparer.Ordinal).Select(e => new Aufzeichnung(
            e.Id, e.Persona, e.Fragenart, e.Frage, e.Antwort!.Text, e.Antwort.Enthaltung, e.Antwort.Urteil?.Korrekt,
            [.. e.Antwort.Quellen.Select(q => Finde(e.Id, q.ChunkId))]))];
    }
}
