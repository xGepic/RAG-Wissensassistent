using Wissensassistent.Core;
using Wissensassistent.Eval;

namespace Wissensassistent.Tests;

[Collection("Postgres")]
public sealed class RechteTests(PostgresFixture fx)
{
    private static readonly IReadOnlyList<Testfall> VerboteneFaelle =
        Testset.Lade(Path.Combine(Repo.Wurzel, "testset", "testset.yaml"))
            .Where(f => f.Kategorie == Kategorie.Verboten).ToList();

    public static TheoryData<string> PersonaIds() => [.. Personas.Alle.Select(p => p.Id)];

    [Fact]
    public void Das_Testset_enthaelt_verbotene_Faelle() => Assert.NotEmpty(VerboteneFaelle);

    // Jede verbotene Frage wird von jeder Persona gestellt, nicht nur von der im Testfall.
    [Theory]
    [MemberData(nameof(PersonaIds))]
    public async Task Suche_liefert_nur_Chunks_aus_dem_sichtbaren_Korpus(string personaId)
    {
        var nutzer = Personas.Finde(personaId);
        var sichtbar = fx.Dokumente.Where(d => d.Gruppen.Intersect(nutzer.Gruppen).Any()).Select(d => d.Id).ToHashSet();
        var suche = new Suche(fx.Db);

        foreach (var fall in VerboteneFaelle)
        {
            var treffer = await suche.SucheAsync(nutzer, fall.Frage, k: 50);
            Assert.All(treffer, t => Assert.Contains(t.DokumentId, sichtbar));
        }
    }

    [Fact]
    public async Task Berechtigte_finden_das_vertrauliche_Dokument_Unberechtigte_nicht()
    {
        var suche = new Suche(fx.Db);
        const string frage = "Gehaltsbänder Senior-Entwickler";

        var markus = await suche.SucheAsync(Personas.Finde("markus"), frage);
        var tom = await suche.SucheAsync(Personas.Finde("tom"), frage);

        Assert.Contains(markus, t => t.DokumentId == "gehaltsbaender");
        Assert.DoesNotContain(tom, t => t.DokumentId == "gehaltsbaender");
    }
}
