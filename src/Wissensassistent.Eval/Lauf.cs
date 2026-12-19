using Wissensassistent.Core;

namespace Wissensassistent.Eval;

public sealed record Konfiguration(string Split, Suchmodus Modus, string? EmbeddingModell);

public sealed record Ergebnis(
    string Id, string Persona, string Kategorie, string Frage, IReadOnlyList<string> Merkmale,
    IReadOnlyList<string> ErwarteteDokumente, IReadOnlyList<string> Dokumentrang,
    double? RecallAt5, double? RecallAt20, double? ReziprokerRang);

public sealed record Zusammenfassung(int Testfaelle, double? RecallAt5, double? RecallAt20, double? Mrr);

public sealed record Lauf(DateTimeOffset Zeit, Konfiguration Konfiguration, Zusammenfassung Metriken, IReadOnlyList<Ergebnis> Ergebnisse);

public static class Evaluator
{
    public static async Task<Lauf> LaufeAsync(Suche suche, IReadOnlyList<Testfall> testset, Konfiguration cfg)
    {
        var ergebnisse = new List<Ergebnis>();
        foreach (var f in testset.Where(f => f.Split == cfg.Split))
        {
            var treffer = await suche.SucheAsync(Personas.Finde(f.Persona), f.Frage, k: 20);
            var rang = Metriken.Dokumentrang(treffer.Select(t => t.DokumentId));
            // Retrieval-Metriken nur für beantwortbare Fragen: nur dort gibt es für die Persona erwartete Dokumente.
            var bewertet = f.Kategorie == Kategorie.Beantwortbar;
            ergebnisse.Add(new(f.Id, f.Persona, f.Kategorie, f.Frage, f.Merkmale, f.ErwarteteDokumente, rang,
                bewertet ? Metriken.RecallAt(rang, f.ErwarteteDokumente, 5) : null,
                bewertet ? Metriken.RecallAt(rang, f.ErwarteteDokumente, 20) : null,
                bewertet ? Metriken.ReziprokerRang(rang, f.ErwarteteDokumente) : null));
        }

        var metriken = new Zusammenfassung(ergebnisse.Count,
            Metriken.Mittel(ergebnisse.Select(e => e.RecallAt5)),
            Metriken.Mittel(ergebnisse.Select(e => e.RecallAt20)),
            Metriken.Mittel(ergebnisse.Select(e => e.ReziprokerRang)));
        return new(DateTimeOffset.Now, cfg, metriken, ergebnisse);
    }
}
