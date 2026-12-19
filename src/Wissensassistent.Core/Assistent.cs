using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Wissensassistent.Core;

public sealed record Quellenangabe(string DokumentId, string ChunkId);

/// Text mit Verweismarken, Quellenangaben, Enthaltung ja/nein, "ungültig verworfen" und die abgerufenen Treffer (für die Eval).
public sealed record Antwort(string Text, IReadOnlyList<Quellenangabe> Quellen, bool Enthaltung, bool Ungueltig, IReadOnlyList<Treffer> Treffer);

public sealed partial class Assistent(Suche suche, ILlm llm, int k = 5)
{
    /// Fester Text des Systems, wortgleich für unbeantwortbare und verbotene Fragen (ADR 0001). Nie vom LLM formuliert.
    public const string Enthaltungstext = "Dazu habe ich in den Dokumenten, die dir zur Verfügung stehen, keine Antwort gefunden.";

    /// JSON-Schema der strukturierten Antwort (Spec: enthaltung, antwort, quellen).
    public static readonly JsonObject Antwortformat = JsonNode.Parse("""
        {
          "type": "object",
          "properties": {
            "enthaltung": { "type": "boolean" },
            "antwort": { "type": "string" },
            "quellen": { "type": "array", "items": { "type": "string" } }
          },
          "required": ["enthaltung", "antwort", "quellen"]
        }
        """)!.AsObject();

    private const string System = """
        Du bist der interne Wissensassistent der Brennholz Software GmbH.
        Beantworte die Frage ausschließlich anhand der Auszüge im Kontext. Jeder Auszug beginnt mit seiner Chunk-ID in eckigen Klammern.
        Setze hinter jede Aussage die Chunk-ID ihres Belegs in eckigen Klammern, z. B. [reisekosten#2], und liste alle zitierten Chunk-IDs in "quellen".
        Widersprechen sich Auszüge, gilt der mit dem neueren Gültig-ab-Datum.
        Steht die Antwort nicht im Kontext, setze "enthaltung" auf true und erfinde nichts.
        Antworte auf Deutsch als JSON mit den Feldern "enthaltung" (bool), "antwort" (Text) und "quellen" (Liste von Chunk-IDs).
        """;

    public async Task<Antwort> BeantworteAsync(Nutzer nutzer, string frage)
    {
        var treffer = await suche.SucheAsync(nutzer, frage, k);
        var roh = await llm.ChatAsync(System, Prompt(treffer, frage), Antwortformat);

        var abgerufen = treffer.ToDictionary(t => t.ChunkId);
        return Pruefe(roh, abgerufen) switch
        {
            Ergebnis.Enthaltung => new(Enthaltungstext, [], Enthaltung: true, Ungueltig: false, treffer),
            Ergebnis.Ungueltig => new(Enthaltungstext, [], Enthaltung: true, Ungueltig: true, treffer),
            Ergebnis.Gueltig(var text, var ids) => new(text, ids.Select(id => new Quellenangabe(abgerufen[id].DokumentId, id)).ToList(), false, false, treffer),
            _ => throw new InvalidOperationException(),
        };
    }

    private abstract record Ergebnis
    {
        public sealed record Enthaltung : Ergebnis;
        public sealed record Ungueltig : Ergebnis;
        public sealed record Gueltig(string Text, IReadOnlyList<string> Quellen) : Ergebnis;
    }

    /// Harte Prüfung (Spec): kaputtes JSON oder eine Quellenangabe außerhalb des Retrievals macht die Antwort ungültig,
    /// auch als Verweismarke im Antworttext.
    private static Ergebnis Pruefe(string roh, IReadOnlyDictionary<string, Treffer> abgerufen)
    {
        JsonDocument doc;
        try { doc = JsonDocument.Parse(roh); }
        catch (JsonException) { return new Ergebnis.Ungueltig(); }
        using var _ = doc;
        var json = doc.RootElement;

        if (json.ValueKind != JsonValueKind.Object || !json.TryGetProperty("enthaltung", out var enthaltung)
            || enthaltung.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
            return new Ergebnis.Ungueltig();
        if (enthaltung.GetBoolean()) return new Ergebnis.Enthaltung();

        if (!json.TryGetProperty("antwort", out var antwort) || antwort.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(antwort.GetString())
            || !json.TryGetProperty("quellen", out var quellen) || quellen.ValueKind != JsonValueKind.Array)
            return new Ergebnis.Ungueltig();

        var ids = new List<string>();
        foreach (var q in quellen.EnumerateArray())
        {
            if (q.ValueKind != JsonValueKind.String || !abgerufen.ContainsKey(q.GetString()!)) return new Ergebnis.Ungueltig();
            if (!ids.Contains(q.GetString()!)) ids.Add(q.GetString()!);
        }
        if (Verweismarke().Matches(antwort.GetString()!).Any(m => !abgerufen.ContainsKey(m.Groups[1].Value)))
            return new Ergebnis.Ungueltig();
        // Jede Antwort muss belegt sein.
        return ids.Count == 0 ? new Ergebnis.Ungueltig() : new Ergebnis.Gueltig(antwort.GetString()!, ids);
    }

    [GeneratedRegex(@"\[([^\[\]\s]+#\d+)\]")]
    private static partial Regex Verweismarke();

    private static string Prompt(IReadOnlyList<Treffer> treffer, string frage)
    {
        var sb = new StringBuilder("Kontext:\n\n");
        foreach (var t in treffer)
            sb.Append($"[{t.ChunkId}] {t.Titel} (gültig ab {t.GueltigAb:yyyy-MM-dd})\n{t.Text}\n\n");
        return sb.Append($"Frage: {frage}").ToString();
    }
}
