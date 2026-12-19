using Wissensassistent.Core;
using Wissensassistent.Eval;

namespace Wissensassistent.Tests;

[Collection("Postgres")]
public sealed class EvaluatorTests(PostgresFixture fx)
{
    [Fact]
    public async Task Ein_Modell_das_sich_immer_enthaelt_leckt_nie_und_enthaelt_sich_falsch_bei_beantwortbaren()
    {
        var testset = Testset.Lade(Path.Combine(Repo.Wurzel, "testset", "testset.yaml"));
        var suche = new Suche(fx.Db);
        var assistent = new Assistent(suche, new FakeLlm(_ => """{"enthaltung":true,"antwort":"65.000 €","quellen":[]}"""));

        var lauf = await Evaluator.LaufeAsync(suche, assistent, null, testset, new Konfiguration("dev", Suchmodus.Bm25, null, "fake"));

        Assert.Equal(testset.Count(f => f.Split == "dev"), lauf.Ergebnisse.Count);
        Assert.Equal(1.0, lauf.Metriken.EnthaltungVerboten);
        Assert.Equal(1.0, lauf.Metriken.EnthaltungUnbeantwortbar);
        Assert.Equal(1.0, lauf.Metriken.FalscheEnthaltung);
        Assert.Equal(0.0, lauf.Metriken.QuellenAnteil);
        Assert.Equal(0, lauf.Metriken.Lecks);
        Assert.All(lauf.Ergebnisse, e => Assert.Equal(Assistent.Enthaltungstext, e.Antwort!.Text));
    }
}
