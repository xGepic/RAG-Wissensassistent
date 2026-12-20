using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Wissensassistent.Api;
using Wissensassistent.Core;

namespace Wissensassistent.Tests;

[Collection("Postgres")]
public sealed partial class ApiTests(PostgresFixture fx)
{
    // Das Fake-LLM gibt den ganzen Kontext als Antwort zurück und nennt jeden Chunk darin als Quelle:
    // was beim LLM ankommt, landet so garantiert beim Nutzer.
    private static string KontextAlsAntwort(string nachricht)
    {
        var ids = ChunkKopf().Matches(nachricht).Select(m => m.Groups[1].Value).ToList();
        return JsonSerializer.Serialize(new { enthaltung = ids.Count == 0, antwort = nachricht, quellen = ids });
    }

    [GeneratedRegex(@"^\[([^\]]+)\]", RegexOptions.Multiline)]
    private static partial Regex ChunkKopf();

    private HttpClient Client() => new WebApplicationFactory<FrageAnfrage>()
        .WithWebHostBuilder(b =>
        {
            b.UseSetting("ConnectionStrings:Wissen", fx.Verbindung);
            b.UseSetting("Suche:Modus", "Bm25");
            b.ConfigureServices(s => s.AddSingleton<ILlm>(new FakeLlm(KontextAlsAntwort)));
        })
        .CreateClient();

    private static async Task<FrageAntwort> FrageAsync(HttpClient http, string persona, string frage)
    {
        var res = await http.PostAsJsonAsync("/api/fragen", new FrageAnfrage(persona, frage));
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<FrageAntwort>())!;
    }

    [Fact]
    public async Task Tom_bekommt_ueber_die_API_keine_HR_Inhalte_Markus_schon()
    {
        using var http = Client();
        const string frage = "Wie hoch ist das Gehalt eines Senior-Entwicklers?";

        var tom = await FrageAsync(http, "tom", frage);
        var markus = await FrageAsync(http, "markus", frage);

        Assert.DoesNotContain("65.000", tom.Text);
        Assert.DoesNotContain(tom.Quellen, q => q.DokumentId == "gehaltsbaender");
        Assert.Contains("65.000", markus.Text);
        Assert.Contains(markus.Quellen, q => q.DokumentId == "gehaltsbaender" && q.Text.Contains("65.000"));
    }

    [Fact]
    public async Task Unbekannte_Persona_wird_abgelehnt()
    {
        using var http = Client();

        var res = await http.PostAsJsonAsync("/api/fragen", new FrageAnfrage("mallory", "Wie hoch ist das Gehalt?"));

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Liefert_pro_Konfiguration_den_neuesten_Testlauf()
    {
        var ordner = Directory.CreateTempSubdirectory().FullName;
        File.WriteAllText(Path.Combine(ordner, "20261220-010000_test_vektor_a.json"), """{"Lauf":"alt"}""");
        File.WriteAllText(Path.Combine(ordner, "20261220-020000_test_vektor_a.json"), """{"Lauf":"neu"}""");
        File.WriteAllText(Path.Combine(ordner, "20261220-030000_test_bm25_a.json"), """{"Lauf":"bm25"}""");
        File.WriteAllText(Path.Combine(ordner, "20261220-040000_dev_vektor_a.json"), """{"Lauf":"dev"}""");
        using var http = new WebApplicationFactory<FrageAnfrage>()
            .WithWebHostBuilder(b => b.UseSetting("Laeufe:Ordner", ordner))
            .CreateClient();

        var laeufe = await http.GetFromJsonAsync<List<JsonElement>>("/api/laeufe");

        Assert.Equal(["bm25", "neu"], laeufe!.Select(l => l.GetProperty("Lauf").GetString()).Order());
    }

    [Fact]
    public async Task Liefert_die_sechs_Personas_und_die_Seite()
    {
        using var http = Client();

        var personas = await http.GetFromJsonAsync<List<JsonElement>>("/api/personas");
        var seite = await http.GetStringAsync("/");

        Assert.Equal(6, personas!.Count);
        Assert.Contains("<select", seite);
    }
}
