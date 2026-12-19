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

    /// Mittelwert, oder null, wenn es keine Werte gibt (JSON kennt kein NaN).
    public static double? Mittel(IEnumerable<double?> werte)
    {
        var w = werte.OfType<double>().ToList();
        return w.Count == 0 ? null : w.Average();
    }
}
