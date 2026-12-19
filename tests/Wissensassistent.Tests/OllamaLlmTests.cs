using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Wissensassistent.Core;

namespace Wissensassistent.Tests;

/// Prüft nur den Vertrag mit der Ollama-HTTP-API, gegen einen Stub statt eines echten Servers.
public sealed class OllamaLlmTests
{
    private sealed class Stub(string antwort) : HttpMessageHandler
    {
        public JsonNode? Anfrage { get; private set; }
        public string? Pfad { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Pfad = request.RequestUri!.AbsolutePath;
            Anfrage = JsonNode.Parse(await request.Content!.ReadAsStringAsync(ct));
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(antwort, Encoding.UTF8, "application/json") };
        }
    }

    private static OllamaLlm Llm(Stub stub) =>
        new(new HttpClient(stub) { BaseAddress = new Uri("http://ollama:11434/") }, "bge-m3", "qwen-test", seed: 7);

    [Fact]
    public async Task Embed_schickt_Modell_und_Texte_und_liest_die_Vektoren()
    {
        var stub = new Stub("""{"embeddings":[[0.1,0.2],[0.3,0.4]]}""");

        var vektoren = await Llm(stub).EmbedAsync(["a", "b"]);

        Assert.Equal("/api/embed", stub.Pfad);
        Assert.Equal("bge-m3", (string?)stub.Anfrage!["model"]);
        Assert.Equal(2, stub.Anfrage["input"]!.AsArray().Count);
        Assert.Equal([0.3f, 0.4f], vektoren[1]);
    }

    [Fact]
    public async Task Chat_ist_deterministisch_konfiguriert_und_verlangt_das_Antwortschema()
    {
        var stub = new Stub("""{"message":{"role":"assistant","content":"{\"enthaltung\":true}"}}""");

        var inhalt = await Llm(stub).ChatAsync("system", "frage", JsonNode.Parse("""{"type":"object","properties":{"quellen":{"type":"array"}}}""")!.AsObject());

        Assert.Equal("/api/chat", stub.Pfad);
        Assert.Equal("qwen-test", (string?)stub.Anfrage!["model"]);
        Assert.False((bool)stub.Anfrage["stream"]!);
        Assert.Equal(0, (double)stub.Anfrage["options"]!["temperature"]!);
        Assert.Equal(7, (int)stub.Anfrage["options"]!["seed"]!);
        Assert.Equal(8192, (int)stub.Anfrage["options"]!["num_ctx"]!);
        Assert.False((bool)stub.Anfrage["think"]!);
        Assert.NotNull(stub.Anfrage["format"]!["properties"]!["quellen"]);
        Assert.Equal("""{"enthaltung":true}""", inhalt);
    }
}
