using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Wissensassistent.Core;

public sealed record Dokument(string Id, string Titel, IReadOnlyList<string> Gruppen, DateOnly GueltigAb, string Inhalt);

public static class Korpus
{
    private sealed class Frontmatter
    {
        public string? Id { get; set; }
        public string? Titel { get; set; }
        public List<string>? Gruppen { get; set; }
        public DateOnly? GueltigAb { get; set; }
    }

    private static readonly IDeserializer Yaml = new DeserializerBuilder()
        .WithNamingConvention(UnderscoredNamingConvention.Instance)
        .Build();

    public static IReadOnlyList<Dokument> Lade(string ordner)
    {
        var dokumente = Directory.EnumerateFiles(ordner, "*.md", SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal)
            .Select(LadeDatei)
            .ToList();
        var doppelt = dokumente.GroupBy(d => d.Id).FirstOrDefault(g => g.Count() > 1);
        if (doppelt != null) throw new InvalidDataException($"Dokument-ID '{doppelt.Key}' kommt mehrfach vor");
        return dokumente;
    }

    private static Dokument LadeDatei(string pfad)
    {
        var text = File.ReadAllText(pfad).ReplaceLineEndings("\n");
        if (!text.StartsWith("---\n")) throw Fehler(pfad, "Frontmatter fehlt");
        var ende = text.IndexOf("\n---\n", 4, StringComparison.Ordinal);
        if (ende < 0) throw Fehler(pfad, "Frontmatter nicht abgeschlossen");

        var fm = Yaml.Deserialize<Frontmatter>(text[4..ende]) ?? new Frontmatter();
        if (string.IsNullOrWhiteSpace(fm.Id)) throw Fehler(pfad, "id fehlt");
        if (string.IsNullOrWhiteSpace(fm.Titel)) throw Fehler(pfad, "titel fehlt");
        if (fm.Gruppen is not { Count: > 0 }) throw Fehler(pfad, "gruppen fehlt");
        // Ein Tippfehler in einer Gruppe würde ein Dokument stillschweigend verstecken oder freigeben.
        var unbekannt = fm.Gruppen.FirstOrDefault(g => !Core.Gruppen.Alle.Contains(g));
        if (unbekannt != null) throw Fehler(pfad, $"unbekannte Gruppe '{unbekannt}'");
        if (fm.GueltigAb is null) throw Fehler(pfad, "gueltig_ab fehlt");

        return new Dokument(fm.Id, fm.Titel, fm.Gruppen, fm.GueltigAb.Value, text[(ende + 5)..]);
    }

    private static InvalidDataException Fehler(string pfad, string grund) => new($"{pfad}: {grund}");
}
