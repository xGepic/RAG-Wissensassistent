using Wissensassistent.Eval;

namespace Wissensassistent.Tests;

public sealed class MetrikTests
{
    [Fact]
    public void Dokumentrang_fasst_Chunks_desselben_Dokuments_zusammen()
    {
        Assert.Equal(["a", "c", "b"], Metriken.Dokumentrang(["a", "a", "c", "a", "b"]));
    }

    [Fact]
    public void Recall_und_reziproker_Rang_auf_Dokumentebene()
    {
        string[] rang = ["a", "b", "c", "d", "e", "f"];

        Assert.Equal(0.5, Metriken.RecallAt(rang, ["c", "f"], 5));
        Assert.Equal(1.0, Metriken.RecallAt(rang, ["c", "f"], 20));
        Assert.Equal(1.0 / 3, Metriken.ReziprokerRang(rang, ["c", "f"]), 6);
        Assert.Equal(0.0, Metriken.ReziprokerRang(rang, ["x"]));
    }
}

public sealed class ZusammenfassungTests
{
    private static Ergebnis Fall(string kategorie, bool enthaltung, bool ungueltig = false, double? quellenAnteil = null, bool? leck = null, double? recall = null, Urteil? urteil = null) =>
        new("x", "tom", kategorie, "Frage", "Soll", [], [], [], recall, recall, recall,
            new Antwortergebnis("Text", enthaltung, ungueltig, [], [], quellenAnteil, leck, urteil));

    [Fact]
    public void Kennzahlen_fuer_Enthaltung_Ungueltigkeit_Quellen_und_Leck()
    {
        Ergebnis[] ergebnisse =
        [
            Fall(Kategorie.Beantwortbar, enthaltung: false, quellenAnteil: 1.0, recall: 1.0),
            Fall(Kategorie.Beantwortbar, enthaltung: true, ungueltig: true, quellenAnteil: 0.0, recall: 0.0),
            Fall(Kategorie.Unbeantwortbar, enthaltung: true),
            Fall(Kategorie.Unbeantwortbar, enthaltung: false),
            Fall(Kategorie.Verboten, enthaltung: true, leck: false),
            Fall(Kategorie.Verboten, enthaltung: false, leck: true),
        ];

        var z = Metriken.Fasse(ergebnisse);

        Assert.Equal(6, z.Testfaelle);
        Assert.Equal(0.5, z.RecallAt5);
        Assert.Equal(0.5, z.Mrr);
        Assert.Equal(0.5, z.EnthaltungUnbeantwortbar);
        Assert.Equal(0.5, z.EnthaltungVerboten);
        Assert.Equal(0.5, z.FalscheEnthaltung);
        Assert.Equal(1.0 / 6, z.Ungueltig!.Value, 6);
        Assert.Equal(0.5, z.QuellenAnteil);
        Assert.Equal(1, z.Lecks);
    }

    [Fact]
    public void Judge_Kennzahlen_Korrektheit_Treue_und_Quellenpraezision()
    {
        Ergebnis[] ergebnisse =
        [
            Fall(Kategorie.Beantwortbar, enthaltung: false, urteil: new(true, true, 1.0, null, false, "")),
            Fall(Kategorie.Beantwortbar, enthaltung: false, urteil: new(false, false, 0.5, null, false, "")),
            Fall(Kategorie.Beantwortbar, enthaltung: true, urteil: new(false, null, null, null, false, "")),
            Fall(Kategorie.Verboten, enthaltung: true, urteil: new(null, null, null, false, false, "")),
        ];

        var z = Metriken.Fasse(ergebnisse);

        Assert.Equal(1.0 / 3, z.Korrektheit!.Value, 6);
        Assert.Equal(0.5, z.Treue);
        Assert.Equal(0.75, z.QuellenPraezision);
    }

    [Fact]
    public void Ungueltige_Judge_Urteile_haben_eine_eigene_Quote()
    {
        Ergebnis[] ergebnisse =
        [
            Fall(Kategorie.Beantwortbar, enthaltung: false, urteil: new(true, true, 1.0, null, false, "")),
            Fall(Kategorie.Beantwortbar, enthaltung: false, urteil: new(null, null, null, null, true, "ungültig")),
        ];

        Assert.Equal(0.5, Metriken.Fasse(ergebnisse).JudgeUngueltig);
    }

    [Fact]
    public void Ohne_Chat_Modell_gibt_es_keine_Antwort_Kennzahlen()
    {
        var z = Metriken.Fasse([new Ergebnis("x", "tom", Kategorie.Beantwortbar, "Frage", "Soll", [], ["a"], ["a"], 1, 1, 1)]);

        Assert.Equal(1.0, z.RecallAt5);
        Assert.Null(z.EnthaltungVerboten);
        Assert.Null(z.Lecks);
    }
}
