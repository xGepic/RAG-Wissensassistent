using Wissensassistent.Core;
using Wissensassistent.Eval;

namespace Wissensassistent.Tests;

public sealed class JudgevalidierungTests
{
    private static readonly DateTimeOffset Zeit = new(2026, 12, 20, 10, 0, 0, TimeSpan.FromHours(1));

    [Fact]
    public void Cohens_Kappa_am_Lehrbuchbeispiel()
    {
        // 50 Fälle: beide ja 20, nur A ja 5, nur B ja 10, beide nein 15 -> p_o = 0,7, p_e = 0,5, kappa = 0,4.
        var paare = Enumerable.Repeat((true, true), 20)
            .Concat(Enumerable.Repeat((true, false), 5))
            .Concat(Enumerable.Repeat((false, true), 10))
            .Concat(Enumerable.Repeat((false, false), 15)).ToList();

        var u = Judgevalidierung.Vergleiche(paare);

        Assert.Equal(50, u.Anzahl);
        Assert.Equal(0.7, u.Uebereinstimmung!.Value, 6);
        Assert.Equal(0.4, u.Kappa!.Value, 6);
    }

    [Fact]
    public void Kappa_ist_undefiniert_wenn_beide_immer_dasselbe_sagen()
    {
        var u = Judgevalidierung.Vergleiche([(true, true), (true, true)]);

        Assert.Equal(1.0, u.Uebereinstimmung);
        Assert.Null(u.Kappa);
    }

    private static Ergebnis Beantwortet(string id, bool? korrekt, bool? treu, bool judgeUngueltig = false) =>
        new(id, "tom", Fragenart.Beantwortbar, $"Frage {id}: Wie \"teuer\" # darf es sein?", "Bis 160 €.\nZweite Zeile.", [], ["reisekosten"], ["reisekosten"], 1, 1, 1,
            new Antwortergebnis($"Antwort {id}:\n- 160 € [reisekosten#0]", false, false, [new Quellenangabe("reisekosten", "reisekosten#0")],
                [new AbgerufenerChunk("reisekosten#0", "reisekosten", "Übernachtung", 1)], 1, null,
                new Urteil(korrekt, treu, 1, null, judgeUngueltig, "")));

    private static Lauf LaufMit(params Ergebnis[] e) =>
        new(Zeit, new Konfiguration("dev", Suchmodus.Bm25, null, "qwen2.5:14b", "gemma3:27b"), Metriken.Fasse(e), e);

    [Fact]
    public void Vorlage_laesst_sich_wieder_laden_und_enthaelt_kein_Judge_Urteil()
    {
        var lauf = LaufMit(
            Beantwortet("dev-001", true, true),
            Beantwortet("dev-002", false, true),
            Beantwortet("dev-003", null, null, judgeUngueltig: true),
            Fall("dev-004", Fragenart.Verboten));
        var datei = Path.GetTempFileName();
        try
        {
            File.WriteAllText(datei, Judgevalidierung.Vorlage(lauf, new Dictionary<string, string> { ["reisekosten#0"] = "München: 160 €" }, anzahl: 30));
            var vorlage = File.ReadAllText(datei);
            var bewertungen = Judgevalidierung.Lade(datei);

            Assert.Equal(["dev-001", "dev-002"], bewertungen.Select(b => b.Id).Order());
            Assert.All(bewertungen, b => Assert.Null(b.Korrekt));
            Assert.All(bewertungen, b => Assert.Equal(Zeit.ToString("O"), b.Lauf));
            Assert.Contains("München: 160 €", vorlage);
            Assert.Equal("Frage dev-001: Wie \"teuer\" # darf es sein?", bewertungen.Single(b => b.Id == "dev-001").Frage);
            Assert.Equal("Antwort dev-001:\n- 160 € [reisekosten#0]", bewertungen.Single(b => b.Id == "dev-001").Antwort);
        }
        finally { File.Delete(datei); }
    }

    private static Ergebnis Fall(string id, string fragenart) =>
        new(id, "tom", fragenart, "Frage", "Soll", [], [], [], null, null, null,
            new Antwortergebnis(Assistent.Enthaltungstext, true, false, [], [], null, false, new Urteil(null, null, null, false, false, "")));

    [Fact]
    public void Report_zeigt_die_Uebereinstimmung_von_Mensch_und_Judge()
    {
        // Mensch T,T,F,F gegen Judge T,F,F,F -> 75 %, kappa = 0,5.
        var lauf = LaufMit(Beantwortet("a", true, true), Beantwortet("b", false, true), Beantwortet("c", false, true), Beantwortet("d", false, true));
        static Handbewertung H(string id, bool korrekt) => new() { Lauf = Zeit.ToString("O"), Id = id, Korrekt = korrekt, Treu = true };

        var report = Report.Erzeuge([lauf], [H("a", true), H("b", true), H("c", false), H("d", false)]);

        Assert.Contains("## Judge-Übereinstimmung", report);
        Assert.Contains("| Korrektheit | 4 | 75 % | 0,50 |", report);
        Assert.Contains("| Treue | 4 | 100 % | – |", report); // beide immer treu
        Assert.Contains("κ „–“: Mensch und Judge", report);
    }
}
