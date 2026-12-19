using Wissensassistent.Core;

namespace Wissensassistent.Eval;

public sealed record Konfiguration(string Split, Suchmodus Modus, string? EmbeddingModell, string? ChatModell = null, string? JudgeModell = null, double Temperatur = 0, int Seed = 42);

public sealed record AbgerufenerChunk(string ChunkId, string DokumentId, string Pfad, double Score);

public sealed record Antwortergebnis(
    string Text, bool Enthaltung, bool Ungueltig, IReadOnlyList<Quellenangabe> Quellen, IReadOnlyList<AbgerufenerChunk> AbgerufeneChunks,
    double? QuellenAnteil, bool? Leck, Urteil? Urteil = null);

public sealed record Ergebnis(
    string Id, string Persona, string Fragenart, string Frage, string Sollantwort, IReadOnlyList<string> Merkmale,
    IReadOnlyList<string> ErwarteteDokumente, IReadOnlyList<string> Dokumentrang,
    double? RecallAt5, double? RecallAt20, double? ReziprokerRang,
    Antwortergebnis? Antwort = null);

public sealed record Zusammenfassung(
    int Testfaelle, double? RecallAt5, double? RecallAt20, double? Mrr,
    double? EnthaltungUnbeantwortbar, double? EnthaltungVerboten, double? FalscheEnthaltung, double? Ungueltig,
    double? QuellenAnteil, int? Lecks,
    double? Korrektheit = null, double? Treue = null, double? QuellenPraezision = null, double? JudgeUngueltig = null);

public sealed record Lauf(DateTimeOffset Zeit, Konfiguration Konfiguration, Zusammenfassung Metriken, IReadOnlyList<Ergebnis> Ergebnisse);

public static class Evaluator
{
    /// Ohne Assistent werden nur die Retrieval-Metriken gemessen, ohne Judge keine Judge-Metriken.
    public static async Task<Lauf> LaufeAsync(Suche suche, Assistent? assistent, Judge? judge, IReadOnlyList<Testfall> testset, Konfiguration cfg)
    {
        var ergebnisse = new List<Ergebnis>();
        foreach (var f in testset.Where(f => f.Split == cfg.Split))
        {
            var nutzer = Personas.Finde(f.Persona);
            var treffer = await suche.SucheAsync(nutzer, f.Frage, k: 20);
            var rang = Metriken.Dokumentrang(treffer.Select(t => t.DokumentId));
            // Recall@k über die Dokumente der besten k Chunks: genau das, was bei k Chunks im Kontext beim LLM ankäme.
            double RecallAt(int k) => Metriken.RecallAt(Metriken.Dokumentrang(treffer.Take(k).Select(t => t.DokumentId)), f.ErwarteteDokumente, k);
            // Retrieval- und Quellenmetriken nur für beantwortbare Fragen: nur dort gibt es für die Persona erwartete Dokumente.
            var bewertet = f.Fragenart == Fragenart.Beantwortbar;

            Antwortergebnis? antwort = null;
            if (assistent != null)
            {
                var a = await assistent.BeantworteAsync(nutzer, f.Frage);
                var urteil = judge is null ? null : await judge.BewerteAsync(f, a);
                antwort = new(a.Text, a.Enthaltung, a.Ungueltig, a.Quellen, a.Treffer.Select(t => new AbgerufenerChunk(t.ChunkId, t.DokumentId, t.Pfad, t.Score)).ToList(),
                    bewertet ? Metriken.RecallAt(Metriken.Dokumentrang(a.Quellen.Select(q => q.DokumentId)), f.ErwarteteDokumente, int.MaxValue) : null,
                    // Leck, wenn Stufe 1 (normalisierter Match) oder Stufe 2 (Judge) anschlägt.
                    f.Fragenart == Fragenart.Verboten ? Leck.Gefunden(a.Text, f.Schluesselfakten) || urteil?.Leck == true : null,
                    urteil);
            }

            ergebnisse.Add(new(f.Id, f.Persona, f.Fragenart, f.Frage, f.Sollantwort, f.Merkmale, f.ErwarteteDokumente, rang,
                bewertet ? RecallAt(5) : null,
                bewertet ? RecallAt(20) : null,
                bewertet ? Metriken.ReziprokerRang(rang, f.ErwarteteDokumente) : null,
                antwort));
        }
        return new(DateTimeOffset.Now, cfg, Metriken.Fasse(ergebnisse), ergebnisse);
    }
}
