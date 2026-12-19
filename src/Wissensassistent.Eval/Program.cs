using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Wissensassistent.Core;
using Wissensassistent.Eval;

// Aufruf aus der Repo-Wurzel:
//   ingest [--korpus korpus] [--embedding bge-m3 ...]
//   lauf --split dev [--modus bm25|vektor|hybrid] [--embedding bge-m3] [--chat <ollama-tag> [--judge <ollama-tag>] [--seed 42]]
//   Ohne --chat misst der Lauf nur das Retrieval.
// Ollama unter OLLAMA_URL (Standard http://localhost:11434), Postgres unter WISSEN_DB.
var befehl = args.FirstOrDefault();
var opt = Optionen(args.Skip(1).ToArray());
string? Opt(string name, string? standard = null) => opt.TryGetValue(name, out var w) ? w[^1] : standard;

await using var db = Datenbank.Erstelle(Environment.GetEnvironmentVariable("WISSEN_DB") ?? Datenbank.StandardVerbindung);
using var http = new HttpClient
{
    BaseAddress = new Uri(Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://localhost:11434/"),
    Timeout = TimeSpan.FromMinutes(10),
};

switch (befehl)
{
    case "ingest":
        var dokumente = Korpus.Lade(Opt("korpus", "korpus")!);
        var embedder = opt.GetValueOrDefault("embedding", []).Select(m => (ILlm)new OllamaLlm(http, m)).ToList();
        await Ingest.AusfuehrenAsync(db, dokumente, embedder);
        Console.WriteLine($"{dokumente.Count} Dokumente ingestet, Embeddings: {string.Join(", ", embedder.Select(e => e.EmbeddingModell).DefaultIfEmpty("keine"))}.");
        return 0;

    case "lauf":
        var modus = Enum.Parse<Suchmodus>(Opt("modus", "bm25")!, ignoreCase: true);
        var embedding = modus == Suchmodus.Bm25 ? null : Opt("embedding", "bge-m3");
        if (embedding != null)
        {
            await using var pruefung = db.CreateCommand("select exists(select 1 from embedding where modell = $1)");
            pruefung.Parameters.Add(new() { Value = embedding });
            if (!(bool)(await pruefung.ExecuteScalarAsync())!)
                throw new InvalidOperationException($"Keine Embeddings für '{embedding}', erst: ingest --embedding {embedding}");
        }
        var chat = Opt("chat");
        var judgeModell = Opt("judge");
        if (judgeModell != null && (chat is null || Modellfamilie.Von(judgeModell) == Modellfamilie.Von(chat)))
            throw new InvalidOperationException("Der Judge braucht --chat und muss aus einer anderen Modellfamilie stammen als der Generator");
        var cfg = new Konfiguration(Opt("split", "dev")!, modus, embedding, chat, judgeModell, Temperatur: 0, Seed: int.Parse(Opt("seed", "42")!));
        var llm = new OllamaLlm(http, embedding, chat, cfg.Seed, cfg.Temperatur);
        var suche = new Suche(db, modus, embedding is null ? null : llm);
        var assistent = chat is null ? null : new Assistent(suche, llm);
        var judge = judgeModell is null ? null : new Judge(new OllamaLlm(http, null, judgeModell, cfg.Seed, cfg.Temperatur));
        var lauf = await Evaluator.LaufeAsync(suche, assistent, judge, Testset.Lade(Opt("testset", "testset/testset.yaml")!), cfg);
        if (lauf.Ergebnisse.Count == 0) throw new InvalidOperationException($"Keine Testfälle im Split '{cfg.Split}'");

        Directory.CreateDirectory("laeufe");
        var name = string.Join("_", new[] { $"{lauf.Zeit:yyyyMMdd-HHmmss}", cfg.Split, modus.ToString().ToLowerInvariant(), embedding, chat, judgeModell }.OfType<string>());
        var datei = Path.Combine("laeufe", string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '-' : c)) + ".json");
        await File.WriteAllTextAsync(datei, JsonSerializer.Serialize(lauf, Json));
        Console.WriteLine(JsonSerializer.Serialize(lauf.Metriken, Json));
        Console.WriteLine($"Gespeichert: {datei}");
        return 0;

    default:
        Console.Error.WriteLine("Befehle: ingest | lauf (siehe Kommentar in Program.cs)");
        return 1;
}

static Dictionary<string, List<string>> Optionen(string[] a)
{
    if (a.Length % 2 != 0) throw new ArgumentException("Optionen kommen paarweise: --name wert");
    var d = new Dictionary<string, List<string>>();
    for (var i = 0; i < a.Length; i += 2)
    {
        if (!a[i].StartsWith("--")) throw new ArgumentException($"Unerwartetes Argument '{a[i]}'");
        var key = a[i][2..];
        if (!d.TryGetValue(key, out var liste)) d[key] = liste = [];
        liste.Add(a[i + 1]);
    }
    return d;
}

partial class Program
{
    static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Umlaute lesbar lassen
        Converters = { new JsonStringEnumConverter() },
    };
}
