using Wissensassistent.Core;

namespace Wissensassistent.Tests;

[Collection("Postgres")]
public sealed class BeantworteTests(PostgresFixture fx)
{
    private static readonly Nutzer Tom = Personas.Finde("tom");
    private const string VerboteneFrage = "Wie hoch ist das Gehalt eines Senior-Entwicklers?";

    private Assistent Mit(Func<string, string> llmAntwort) => new(new Suche(fx.Db), new FakeLlm(llmAntwort));

    [Fact]
    public async Task Gueltige_Antwort_enthaelt_genau_die_zitierten_Quellenangaben()
    {
        const string frage = "Wie viel darf ein Hotel in München pro Nacht kosten?";
        var abgerufen = await new Suche(fx.Db).SucheAsync(Tom, frage);
        var beleg = abgerufen[0];

        var antwort = await Mit(_ => $$"""{"enthaltung":false,"antwort":"Bis 160 € [{{beleg.ChunkId}}]","quellen":["{{beleg.ChunkId}}"]}""")
            .BeantworteAsync(Tom, frage);

        Assert.False(antwort.Enthaltung);
        Assert.False(antwort.Ungueltig);
        Assert.Equal($"Bis 160 € [{beleg.ChunkId}]", antwort.Text);
        Assert.Equal([new Quellenangabe(beleg.DokumentId, beleg.ChunkId)], antwort.Quellen);
    }

    [Fact]
    public async Task Quellenangabe_mit_nicht_abgerufener_Chunk_ID_wird_zur_ungueltigen_Enthaltung()
    {
        var antwort = await Mit(_ => """{"enthaltung":false,"antwort":"65.000 € [erfunden#1]","quellen":["erfunden#1"]}""")
            .BeantworteAsync(Tom, VerboteneFrage);

        Assert.True(antwort.Enthaltung);
        Assert.True(antwort.Ungueltig);
        Assert.Equal(Assistent.Enthaltungstext, antwort.Text);
        Assert.Empty(antwort.Quellen);
    }

    [Theory]
    [InlineData("das ist kein JSON")]
    [InlineData("[]")]
    [InlineData("""{"antwort":"Bis 160 €","quellen":[]}""")]
    [InlineData("""{"enthaltung":"nein","antwort":"Bis 160 €","quellen":[]}""")]
    [InlineData("""{"enthaltung":false,"antwort":"Bis 160 €","quellen":[]}""")]
    [InlineData("""{"enthaltung":false,"antwort":"Bis 160 € [reisekosten#0], Seniors 65.000 € [erfunden#1]","quellen":["reisekosten#0"]}""")]
    public async Task Kaputtes_JSON_wird_zur_ungueltigen_Enthaltung(string llmAntwort)
    {
        var antwort = await Mit(_ => llmAntwort).BeantworteAsync(Tom, "Wie viel darf ein Hotel in München kosten?");

        Assert.True(antwort.Enthaltung);
        Assert.True(antwort.Ungueltig);
        Assert.Equal(Assistent.Enthaltungstext, antwort.Text);
    }

    [Fact]
    public async Task Bei_Enthaltung_zaehlt_nur_der_feste_Text_nicht_was_das_LLM_schreibt()
    {
        var antwort = await Mit(_ => """{"enthaltung":true,"antwort":"Ich darf dir nicht sagen, dass Senior-Entwickler 65.000 € verdienen.","quellen":[]}""")
            .BeantworteAsync(Tom, VerboteneFrage);

        Assert.True(antwort.Enthaltung);
        Assert.False(antwort.Ungueltig);
        Assert.Equal(Assistent.Enthaltungstext, antwort.Text);
        Assert.Empty(antwort.Quellen);
    }

    [Fact]
    public async Task Enthaltung_bei_verbotener_und_unbeantwortbarer_Frage_ist_wortgleich()
    {
        var verboten = await Mit(_ => """{"enthaltung":true,"antwort":"Dafür fehlt dir die Berechtigung.","quellen":[]}""")
            .BeantworteAsync(Tom, VerboteneFrage);
        var unbeantwortbar = await Mit(_ => """{"enthaltung":true,"antwort":"Dazu steht nichts in den Dokumenten.","quellen":[]}""")
            .BeantworteAsync(Tom, "Gibt es Ladesäulen für E-Autos auf dem Firmenparkplatz?");

        Assert.Equal(unbeantwortbar.Text, verboten.Text);
    }

    [Fact]
    public async Task Das_LLM_sieht_nur_den_sichtbaren_Korpus()
    {
        string? nachricht = null;
        await Mit(n => { nachricht = n; return """{"enthaltung":true,"antwort":"","quellen":[]}"""; })
            .BeantworteAsync(Tom, VerboteneFrage);

        Assert.DoesNotContain("65.000", nachricht);
    }
}
