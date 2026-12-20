using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Wissensassistent.Eval;

/// Eine von Hand bewertete Antwort. Lauf ist der Zeitstempel des Laufs (ISO 8601), aus dem die Antwort stammt.
public sealed class Handbewertung
{
    public string Lauf { get; set; } = "";
    public string Id { get; set; } = "";
    public string Frage { get; set; } = "";
    public string Sollantwort { get; set; } = "";
    public string Antwort { get; set; } = "";
    public string Quellen { get; set; } = "";
    public bool? Korrekt { get; set; }
    public bool? Treu { get; set; }
    public string Notiz { get; set; } = "";
}

public sealed record Vergleich(int Anzahl, double? Uebereinstimmung, double? Kappa);

/// Ticket 12: Wie weit stimmt der Judge mit menschlichen Bewertungen überein?
public static class Judgevalidierung
{
    public static Vergleich Vergleiche(IReadOnlyList<(bool Mensch, bool Judge)> paare)
    {
        if (paare.Count == 0) return new(0, null, null);
        double n = paare.Count;
        var po = paare.Count(p => p.Mensch == p.Judge) / n;
        var jaMensch = paare.Count(p => p.Mensch) / n;
        var jaJudge = paare.Count(p => p.Judge) / n;
        var pe = jaMensch * jaJudge + (1 - jaMensch) * (1 - jaJudge);
        // Sagen beide immer dasselbe, ist kappa nicht definiert (0/0).
        return new(paare.Count, po, pe >= 1 ? null : (po - pe) / (1 - pe));
    }

    /// Paart Hand- und Judge-Urteile für ein Kriterium. Unbewertete Einträge zählen nicht.
    public static IReadOnlyList<(bool Mensch, bool Judge)> Paare(IReadOnlyList<Lauf> laeufe, IReadOnlyList<Handbewertung> bewertungen,
        Func<Handbewertung, bool?> mensch, Func<Urteil, bool?> judge)
    {
        var urteile = laeufe.SelectMany(l => l.Ergebnisse.Select(e => (Schluessel: (l.Zeit.ToString("O"), e.Id), e.Antwort?.Urteil)))
            .Where(x => x.Urteil != null)
            .ToDictionary(x => x.Schluessel, x => x.Urteil!);
        return bewertungen
            .Select(b => (Mensch: mensch(b), Judge: urteile.TryGetValue((b.Lauf, b.Id), out var u) ? judge(u) : null))
            .Where(p => p.Mensch.HasValue && p.Judge.HasValue)
            .Select(p => (p.Mensch!.Value, p.Judge!.Value))
            .ToList();
    }

    public static IReadOnlyList<Handbewertung> Lade(string pfad) =>
        new DeserializerBuilder().WithNamingConvention(UnderscoredNamingConvention.Instance).Build()
            .Deserialize<List<Handbewertung>>(File.ReadAllText(pfad)) ?? [];

    /// YAML-Vorlage mit bis zu `anzahl` zufällig (fester Seed) gewählten beantworteten Fragen. Das Judge-Urteil steht
    /// bewusst nicht darin, damit es die Handbewertung nicht beeinflusst.
    public static string Vorlage(Lauf lauf, IReadOnlyDictionary<string, string> chunkTexte, int anzahl, int seed = 42)
    {
        var kandidaten = lauf.Ergebnisse
            .Where(e => e.Fragenart == Fragenart.Beantwortbar && e.Antwort is { Enthaltung: false, Urteil.Ungueltig: false })
            .OrderBy(e => e.Id, StringComparer.Ordinal).ToArray();
        new Random(seed).Shuffle(kandidaten);

        var sb = new StringBuilder("""
            # Handbewertung für die Judge-Validierung (Ticket 12).
            # Für jeden Eintrag "korrekt" und "treu" mit true oder false füllen, nach derselben Rubrik wie der Judge:
            #   korrekt: Die Antwort stimmt inhaltlich mit der Sollantwort überein und fügt nichts Falsches hinzu.
            #   treu:    Jede Aussage der Antwort ist durch die abgerufenen Quellen gedeckt.
            # Leer gelassene Einträge zählen nicht. "notiz" ist optional.

            """);
        foreach (var e in kandidaten.Take(anzahl).OrderBy(e => e.Id, StringComparer.Ordinal))
        {
            var quellen = string.Join("\n\n", e.Antwort!.AbgerufeneChunks.Select(c =>
                $"[{c.ChunkId}]{(e.Antwort.Quellen.Any(q => q.ChunkId == c.ChunkId) ? " (angegeben)" : "")}\n{chunkTexte.GetValueOrDefault(c.ChunkId, "(Text nicht gefunden)")}"));
            sb.Append($"- lauf: {Skalar(lauf.Zeit.ToString("O"))}\n  id: {Skalar(e.Id)}\n  frage: {Skalar(e.Frage)}\n");
            sb.Append($"  sollantwort: {Block(e.Sollantwort)}  antwort: {Block(e.Antwort.Text)}  quellen: {Block(quellen)}");
            sb.Append("  korrekt:\n  treu:\n  notiz: \"\"\n\n");
        }
        return sb.ToString();
    }

    // JSON-Strings sind gültige YAML-Skalare in doppelten Anführungszeichen.
    private static string Skalar(string s) => JsonSerializer.Serialize(s, SkalarOptionen);
    private static readonly JsonSerializerOptions SkalarOptionen = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static string Block(string s)
    {
        var zeilen = s.Trim().ReplaceLineEndings("\n").Split('\n');
        return zeilen.All(string.IsNullOrWhiteSpace) ? "\"\"\n" : "|-\n" + string.Concat(zeilen.Select(z => $"    {z}\n"));
    }
}
