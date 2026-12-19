using System.Text.Encodings.Web;
using System.Text.Json;
using Wissensassistent.Core;
using Wissensassistent.Eval;

// Aufruf aus der Repo-Wurzel:
//   ingest [--korpus korpus]
//   lauf --split dev [--modus bm25]
var befehl = args.FirstOrDefault();
var opt = Optionen(args.Skip(1).ToArray());
string Opt(string name, string standard) => opt.TryGetValue(name, out var w) ? w[^1] : standard;

await using var db = Datenbank.Erstelle(Environment.GetEnvironmentVariable("WISSEN_DB") ?? Datenbank.StandardVerbindung);

switch (befehl)
{
    case "ingest":
        var dokumente = Korpus.Lade(Opt("korpus", "korpus"));
        await Ingest.AusfuehrenAsync(db, dokumente);
        Console.WriteLine($"{dokumente.Count} Dokumente ingestet.");
        return 0;

    case "lauf":
        var cfg = new Konfiguration(Opt("split", "dev"), Opt("modus", "bm25"));
        var lauf = await Evaluator.LaufeAsync(new Suche(db), Testset.Lade(Opt("testset", "testset/testset.yaml")), cfg);
        Directory.CreateDirectory("laeufe");
        var datei = Path.Combine("laeufe", $"{lauf.Zeit:yyyyMMdd-HHmmss}_{cfg.Split}_{cfg.Modus}.json");
        await File.WriteAllTextAsync(datei, JsonSerializer.Serialize(lauf, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Umlaute lesbar lassen
        }));
        Console.WriteLine(JsonSerializer.Serialize(lauf.Metriken));
        Console.WriteLine($"Gespeichert: {datei}");
        return 0;

    default:
        Console.Error.WriteLine("Befehle: ingest | lauf (siehe Kommentar in Program.cs)");
        return 1;
}

static Dictionary<string, List<string>> Optionen(string[] a)
{
    var d = new Dictionary<string, List<string>>();
    if (a.Length % 2 != 0) throw new ArgumentException("Optionen kommen paarweise: --name wert");
    for (var i = 0; i < a.Length; i += 2)
    {
        if (!a[i].StartsWith("--")) throw new ArgumentException($"Unerwartetes Argument '{a[i]}'");
        var key = a[i][2..];
        if (!d.TryGetValue(key, out var liste)) d[key] = liste = [];
        liste.Add(a[i + 1]);
    }
    return d;
}
