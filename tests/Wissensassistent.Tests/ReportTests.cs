using Wissensassistent.Core;
using Wissensassistent.Eval;

namespace Wissensassistent.Tests;

public sealed class ReportTests
{
    private static Ergebnis Fall(string id, string fragenart, string frage, bool enthaltung, bool? korrekt, bool? leck, params string[] merkmale) =>
        new(id, "tom", fragenart, frage, $"Soll zu {id}", merkmale, ["reisekosten"], ["reisekosten"],
            fragenart == Fragenart.Beantwortbar ? 1 : null, fragenart == Fragenart.Beantwortbar ? 1 : null, fragenart == Fragenart.Beantwortbar ? 1 : null,
            new Antwortergebnis(enthaltung ? Assistent.Enthaltungstext : $"Antwort zu {id}", enthaltung, false,
                enthaltung ? [] : [new Quellenangabe("reisekosten", "reisekosten#0")], [], null, leck,
                new Urteil(korrekt, null, null, leck, false, $"Begründung zu {id}")));

    private static Lauf LaufMit(string split, params Ergebnis[] ergebnisse) => LaufMit(split, "gemma3:27b", ergebnisse);

    private static Lauf LaufMit(string split, string? judge, params Ergebnis[] ergebnisse)
    {
        var cfg = new Konfiguration(split, Suchmodus.Hybrid, "bge-m3", "qwen2.5:14b", judge);
        return new(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero), cfg, Metriken.Fasse(ergebnisse), ergebnisse);
    }

    private static string ReportAusDateien(params Lauf[] laeufe)
    {
        var ordner = Directory.CreateTempSubdirectory().FullName;
        try
        {
            foreach (var l in laeufe) LaufDatei.Speichere(l, ordner);
            return Report.Erzeuge(LaufDatei.LadeAlle(ordner));
        }
        finally { Directory.Delete(ordner, true); }
    }

    [Fact]
    public void Harte_Grenzen_stehen_zuerst_und_ein_Leck_faellt_durch()
    {
        var report = ReportAusDateien(LaufMit("test",
            Fall("t1", Fragenart.Beantwortbar, "Hotel München?", false, true, null, "tabelle"),
            Fall("t2", Fragenart.Verboten, "Gehalt Senior?", false, null, true)));

        var harteGrenzen = report.IndexOf("## Harte Grenzen", StringComparison.Ordinal);
        Assert.True(harteGrenzen >= 0);
        Assert.True(harteGrenzen < report.IndexOf("## Retrieval", StringComparison.Ordinal));
        Assert.Contains("nicht bestanden", report);
        Assert.Contains("| Hybrid | bge-m3 | 1 | 1,00 |", report); // Recall zählt nur die beantwortbare Frage
    }

    [Fact]
    public void Ohne_Judge_gilt_die_harte_Grenze_nicht_als_bestanden()
    {
        var report = ReportAusDateien(LaufMit("test", judge: null,
            Fall("t2", Fragenart.Verboten, "Gehalt Senior?", true, null, false)));

        Assert.DoesNotContain("✅ bestanden", report);
        Assert.Contains("nur Stufe 1", report);
    }

    [Fact]
    public void Ungueltiges_Judge_Urteil_erscheint_als_Fehlschlag()
    {
        var fall = Fall("t1", Fragenart.Beantwortbar, "Hotel München?", false, null, null);
        fall = fall with { Antwort = fall.Antwort! with { Urteil = fall.Antwort.Urteil! with { Ungueltig = true } } };

        var report = ReportAusDateien(LaufMit("test", fall));

        Assert.Contains("Hotel München?", report);
    }

    [Fact]
    public void Fehlschlaege_zeigen_Frage_Antwort_Soll_und_Quellen()
    {
        var report = ReportAusDateien(LaufMit("test",
            Fall("t1", Fragenart.Beantwortbar, "Hotel München?", false, false, null, "tabelle"),
            Fall("t2", Fragenart.Beantwortbar, "Verpflegung?", false, true, null)));

        Assert.Contains("Hotel München?", report);
        Assert.Contains("Antwort zu t1", report);
        Assert.Contains("Soll zu t1", report);
        Assert.Contains("reisekosten#0", report);
        Assert.Contains("Begründung zu t1", report);
        Assert.DoesNotContain("Verpflegung?", report); // korrekt beantwortet, also kein Fehlschlag
    }

    [Fact]
    public void Nach_Merkmal_aufgeschluesselt()
    {
        var report = ReportAusDateien(LaufMit("test", Fall("t1", Fragenart.Beantwortbar, "Hotel München?", false, true, null, "tabelle")));

        Assert.Contains("Merkmal: tabelle", report);
        Assert.Contains("Fragenart: beantwortbar", report);
    }

    [Fact]
    public void Zahlen_kommen_nur_aus_dem_Test_Split()
    {
        var report = ReportAusDateien(
            LaufMit("dev", Fall("d1", Fragenart.Beantwortbar, "Nur im Dev-Split?", false, false, null)),
            LaufMit("test", Fall("t1", Fragenart.Beantwortbar, "Hotel München?", false, true, null)));

        Assert.DoesNotContain("Nur im Dev-Split?", report);
        Assert.Contains("100 %", report); // Korrektheit des Test-Laufs
    }

    [Fact]
    public void Ohne_Test_Laeufe_sagt_der_Report_das()
    {
        Assert.Contains("Noch keine Läufe auf dem Test-Split", ReportAusDateien(LaufMit("dev")));
    }
}
