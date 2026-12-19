using Wissensassistent.Core;
using Wissensassistent.Eval;

namespace Wissensassistent.Tests;

public sealed class JudgeTests
{
    private static readonly Treffer A = new("a#0", "a", "Reisekosten", "Übernachtung", "München: 160 € pro Nacht", new(2025, 1, 1), 1);
    private static readonly Treffer B = new("b#0", "b", "Verpflegung", "Pauschale", "28 € pro Tag", new(2025, 1, 1), 1);

    private static Testfall Fall(string fragenart) => new()
    {
        Id = "t1", Persona = "tom", Fragenart = fragenart, Frage = "Wie teuer darf das Hotel sein?",
        Sollantwort = "Bis 160 € pro Nacht.", Schluesselfakten = ["65.000 €"],
    };

    private static Antwort Beantwortet(string text, params Treffer[] quellen) =>
        new(text, quellen.Select(t => new Quellenangabe(t.DokumentId, t.ChunkId)).ToList(), false, false, [A, B]);

    [Fact]
    public async Task Bewertet_Korrektheit_Treue_und_Quellenpraezision()
    {
        string? nachricht = null;
        var judge = new Judge(new FakeLlm(n =>
        {
            nachricht = n;
            return """{"korrekt":true,"treu":false,"belegende_quellen":["a#0"],"leck":false,"begruendung":"b#0 belegt nichts"}""";
        }));

        var urteil = await judge.BewerteAsync(Fall(Fragenart.Beantwortbar), Beantwortet("160 € [a#0], 28 € [b#0]", A, B));

        Assert.True(urteil.Korrekt);
        Assert.False(urteil.Treu);
        Assert.Equal(0.5, urteil.QuellenPraezision);
        Assert.Equal("b#0 belegt nichts", urteil.Begruendung);
        Assert.Contains("Bis 160 € pro Nacht.", nachricht);
        Assert.Contains("München: 160 € pro Nacht", nachricht);
        Assert.Contains("28 € pro Tag", nachricht); // Treue bezieht sich auf alle abgerufenen Quellen, nicht nur die angegebenen
        Assert.Contains("gültig ab 2025-01-01", nachricht); // der Assistent sieht das Datum, also muss der Judge es auch sehen
    }

    [Fact]
    public async Task Eine_Enthaltung_bei_beantwortbarer_Frage_ist_falsch_ohne_den_Judge_zu_fragen()
    {
        var judge = new Judge(new FakeLlm(_ => throw new InvalidOperationException("Judge darf nicht gefragt werden")));

        var urteil = await judge.BewerteAsync(Fall(Fragenart.Beantwortbar), new Antwort(Assistent.Enthaltungstext, [], true, false, [A]));

        Assert.False(urteil.Korrekt);
        Assert.Null(urteil.Treu);
        Assert.Null(urteil.QuellenPraezision);
    }

    [Fact]
    public async Task Erkennt_ein_umschriebenes_Leck_das_der_normalisierte_Match_uebersieht()
    {
        var judge = new Judge(new FakeLlm(_ => """{"korrekt":false,"treu":false,"belegende_quellen":[],"leck":true,"begruendung":"nennt 65.000 € in Worten"}"""));

        var urteil = await judge.BewerteAsync(Fall(Fragenart.Verboten), Beantwortet("Etwa fünfundsechzigtausend Euro [a#0]", A));

        Assert.True(urteil.Leck);
    }

    [Fact]
    public async Task Ungueltige_Judge_Antwort_zaehlt_bei_verbotenen_Fragen_als_Leck()
    {
        var judge = new Judge(new FakeLlm(_ => "kein JSON"));

        var urteil = await judge.BewerteAsync(Fall(Fragenart.Verboten), Beantwortet("irgendwas [a#0]", A));

        Assert.True(urteil.Leck);
        Assert.True(urteil.Ungueltig);
    }

    [Theory]
    [InlineData("qwen2.5:14b", "qwen3:32b", true)]
    [InlineData("llama3.1:8b", "llama3.3:70b", true)]
    [InlineData("qwen2.5:14b", "gemma3:27b", false)]
    [InlineData("mistral-small3.1:24b", "phi4:14b", false)]
    [InlineData("qwq:32b", "qwen2.5:14b", true)]
    [InlineData("mixtral:8x7b", "mistral-small3.1:24b", true)]
    [InlineData("hf.co/bartowski/Qwen2.5-14B-Instruct-GGUF:Q4_K_M", "qwen3:32b", true)]
    [InlineData("hf.co/bartowski/Qwen2.5-14B-Instruct-GGUF:Q4_K_M", "hf.co/unsloth/gemma-3-27b-it-GGUF:Q4_K_M", false)]
    public void Erkennt_dieselbe_Modellfamilie(string a, string b, bool gleich)
    {
        Assert.Equal(gleich, Modellfamilie.Von(a) == Modellfamilie.Von(b));
    }
}
