using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Wissensassistent.Eval;

/// Läufe liegen als JSON im Repo, damit Reviewer sie ohne GPU nachlesen können (ADR 0002).
public static class LaufDatei
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Umlaute lesbar lassen
        Converters = { new JsonStringEnumConverter() },
    };

    public static string Speichere(Lauf lauf, string ordner)
    {
        Directory.CreateDirectory(ordner);
        var cfg = lauf.Konfiguration;
        var name = string.Join("_", new[] { $"{lauf.Zeit:yyyyMMdd-HHmmss}", cfg.Split, cfg.Modus.ToString().ToLowerInvariant(), cfg.EmbeddingModell, cfg.ChatModell, cfg.JudgeModell }.OfType<string>());
        var datei = Path.Combine(ordner, string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '-' : c)) + ".json");
        File.WriteAllText(datei, JsonSerializer.Serialize(lauf, Json));
        return datei;
    }

    public static IReadOnlyList<Lauf> LadeAlle(string ordner) =>
        Directory.Exists(ordner)
            ? Directory.EnumerateFiles(ordner, "*.json").Order(StringComparer.Ordinal)
                .Select(Lade)
                .ToList()
            : [];

    public static Lauf Lade(string datei) =>
        JsonSerializer.Deserialize<Lauf>(File.ReadAllText(datei), Json) ?? throw new InvalidDataException($"{datei}: leer");

    public static string AlsJson(object wert) => JsonSerializer.Serialize(wert, Json);
}
