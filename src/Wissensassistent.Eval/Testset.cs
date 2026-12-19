using Wissensassistent.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Wissensassistent.Eval;

public sealed class Testfall
{
    public string Id { get; set; } = "";
    public string Split { get; set; } = "";
    public string Persona { get; set; } = "";
    public string Kategorie { get; set; } = "";
    public string Frage { get; set; } = "";
    public List<string> ErwarteteDokumente { get; set; } = [];
    public List<string> Schluesselfakten { get; set; } = [];
    public string Sollantwort { get; set; } = "";
    public List<string> Merkmale { get; set; } = [];
}

public static class Kategorie
{
    public const string Beantwortbar = "beantwortbar";
    public const string Unbeantwortbar = "unbeantwortbar";
    public const string Verboten = "verboten";
}

public static class Testset
{
    private static readonly string[] Splits = ["dev", "test"];
    private static readonly string[] Kategorien = [Kategorie.Beantwortbar, Kategorie.Unbeantwortbar, Kategorie.Verboten];

    public static IReadOnlyList<Testfall> Lade(string pfad)
    {
        var faelle = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build()
            .Deserialize<List<Testfall>>(File.ReadAllText(pfad)) ?? [];

        var ids = new HashSet<string>();
        foreach (var f in faelle)
        {
            string? fehler =
                string.IsNullOrWhiteSpace(f.Id) ? "id fehlt" :
                !ids.Add(f.Id) ? "id doppelt" :
                !Splits.Contains(f.Split) ? $"unbekannter split '{f.Split}'" :
                !Kategorien.Contains(f.Kategorie) ? $"unbekannte kategorie '{f.Kategorie}'" :
                Personas.Alle.All(p => p.Id != f.Persona) ? $"unbekannte persona '{f.Persona}'" :
                string.IsNullOrWhiteSpace(f.Frage) ? "frage fehlt" :
                f.Kategorie != Kategorie.Unbeantwortbar && f.ErwarteteDokumente.Count == 0 ? "erwartete_dokumente fehlen" :
                null;
            if (fehler != null) throw new InvalidDataException($"{pfad}, Testfall '{f.Id}': {fehler}");
        }
        return faelle;
    }
}
