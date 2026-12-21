using Wissensassistent.Core;
using Wissensassistent.Eval;

namespace Wissensassistent.Tests;

public sealed class DemoTests
{
    [Fact]
    public void Jede_zitierte_Stelle_der_gespeicherten_Laeufe_steht_noch_im_Korpus()
    {
        var korpus = Korpus.Lade(Path.Combine(Repo.Wurzel, "korpus"));
        var laeufe = LaufDatei.LadeAlle(Path.Combine(Repo.Wurzel, "laeufe"));

        var aufzeichnungen = Demo.Aufzeichnungen(laeufe, korpus);

        Assert.Contains(aufzeichnungen, a => a.Quellen.Count > 0);
        Assert.All(aufzeichnungen.Where(a => a.Enthaltung), a => Assert.Empty(a.Quellen));
    }

    [Fact]
    public void Jeder_Text_der_englischen_Fassung_steht_noch_in_der_Seite()
    {
        var html = File.ReadAllText(Path.Combine(Repo.Wurzel, "src", "Wissensassistent.Api", "wwwroot", "index.html"));

        var englisch = Demo.Uebersetze(html, DemoEnglisch.Texte);

        Assert.Contains("An assistant that knows the company's documents", englisch);
    }

    [Fact]
    public void Ein_Text_ueber_Zeilenumbrueche_wird_uebersetzt_ein_fehlender_bricht_ab()
    {
        Assert.Equal("<p>Hello ${x}</p>", Demo.Uebersetze("<p>Hallo\n    Welt</p>", [("Hallo Welt", "Hello ${x}")]));
        Assert.Throws<InvalidDataException>(() => Demo.Uebersetze("<p>Hallo</p>", [("Tschüss", "Bye")]));
    }

    [Fact]
    public void Eine_Quelle_ausserhalb_des_Korpus_bricht_ab()
    {
        var dok = new Dokument("urlaub", "Urlaub", ["alle"], new DateOnly(2025, 1, 1), "# Anspruch\n30 Tage");
        var antwort = new Antwortergebnis("30 Tage [urlaub#7]", false, false, [new("urlaub", "urlaub#7")], [], null, null);
        var lauf = new Lauf(DateTimeOffset.Now, new Konfiguration("dev", Suchmodus.Vektor, "bge-m3"), null!,
            [new("dev-x", "tom", "beantwortbar", "Wie viel Urlaub?", "", [], [], [], null, null, null, antwort)]);

        Assert.Throws<InvalidDataException>(() => Demo.Aufzeichnungen([lauf], [dok]));
    }
}
