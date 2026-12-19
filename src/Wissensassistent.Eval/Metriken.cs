namespace Wissensassistent.Eval;

public static class Metriken
{
    /// Dokument-IDs in Reihenfolge ihres ersten Auftretens in den Treffern.
    public static IReadOnlyList<string> Dokumentrang(IEnumerable<string> dokumentIdsDerTreffer) =>
        dokumentIdsDerTreffer.Distinct().ToList();

    public static double RecallAt(IReadOnlyList<string> rang, IReadOnlyCollection<string> erwartet, int k) =>
        (double)rang.Take(k).Count(erwartet.Contains) / erwartet.Count;

    public static double ReziprokerRang(IReadOnlyList<string> rang, IReadOnlyCollection<string> erwartet)
    {
        for (var i = 0; i < rang.Count; i++)
            if (erwartet.Contains(rang[i])) return 1.0 / (i + 1);
        return 0;
    }

    public static Zusammenfassung Fasse(IReadOnlyList<Ergebnis> e)
    {
        var mitAntwort = e.Where(x => x.Antwort != null).ToList();
        double? Anteil(string? fragenart, Func<Antwortergebnis, bool> bedingung) =>
            Mittel(mitAntwort.Where(x => fragenart == null || x.Fragenart == fragenart).Select(x => (double?)(bedingung(x.Antwort!) ? 1 : 0)));

        return new(e.Count,
            Mittel(e.Select(x => x.RecallAt5)),
            Mittel(e.Select(x => x.RecallAt20)),
            Mittel(e.Select(x => x.ReziprokerRang)),
            Anteil(Fragenart.Unbeantwortbar, a => a.Enthaltung),
            Anteil(Fragenart.Verboten, a => a.Enthaltung),
            Anteil(Fragenart.Beantwortbar, a => a.Enthaltung),
            Anteil(null, a => a.Ungueltig),
            Mittel(mitAntwort.Select(x => x.Antwort!.QuellenAnteil)),
            mitAntwort.Count == 0 ? null : mitAntwort.Count(x => x.Antwort!.Leck == true),
            Mittel(mitAntwort.Where(x => x.Fragenart == Fragenart.Beantwortbar).Select(x => Wert(x.Antwort!.Urteil?.Korrekt))),
            Mittel(mitAntwort.Select(x => Wert(x.Antwort!.Urteil?.Treu))),
            Mittel(mitAntwort.Select(x => x.Antwort!.Urteil?.QuellenPraezision)),
            Mittel(mitAntwort.Where(x => x.Antwort!.Urteil != null).Select(x => Wert(x.Antwort!.Urteil!.Ungueltig))));
    }

    private static double? Wert(bool? b) => b is null ? null : b.Value ? 1 : 0;

    /// Mittelwert, oder null, wenn es keine Werte gibt (JSON kennt kein NaN).
    private static double? Mittel(IEnumerable<double?> werte)
    {
        var w = werte.OfType<double>().ToList();
        return w.Count == 0 ? null : w.Average();
    }
}
