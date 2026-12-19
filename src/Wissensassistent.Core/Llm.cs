using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Wissensassistent.Core;

/// Die einzige austauschbare Abhängigkeit des Core (Spec, Modul LLM-Anbindung).
public interface ILlm
{
    string EmbeddingModell { get; }
    Task<float[][]> EmbedAsync(IReadOnlyList<string> texte, CancellationToken ct = default);
    /// Liefert die Rohantwort des Modells als JSON nach dem übergebenen JSON-Schema.
    Task<string> ChatAsync(string system, string nachricht, JsonObject format, CancellationToken ct = default);
}

/// Spricht die Ollama-HTTP-API an. HttpClient.BaseAddress zeigt auf den Ollama-Server.
public sealed class OllamaLlm(HttpClient http, string? embeddingModell, string? chatModell = null, int seed = 42, double temperatur = 0) : ILlm
{
    public string EmbeddingModell => embeddingModell ?? throw new InvalidOperationException("Kein Embedding-Modell konfiguriert");

    public async Task<float[][]> EmbedAsync(IReadOnlyList<string> texte, CancellationToken ct = default)
    {
        var antwort = await PostAsync("api/embed", new JsonObject
        {
            ["model"] = EmbeddingModell,
            ["input"] = new JsonArray([.. texte.Select(t => JsonValue.Create(t))]),
        }, ct);
        var vektoren = antwort["embeddings"]!.Deserialize<float[][]>()!;
        if (vektoren.Length != texte.Count) throw new InvalidOperationException($"Ollama lieferte {vektoren.Length} statt {texte.Count} Embeddings");
        return vektoren;
    }

    public async Task<string> ChatAsync(string system, string nachricht, JsonObject format, CancellationToken ct = default)
    {
        var antwort = await PostAsync("api/chat", new JsonObject
        {
            ["model"] = chatModell ?? throw new InvalidOperationException("Kein Chat-Modell konfiguriert"),
            ["stream"] = false,
            ["format"] = format.DeepClone(),
            ["think"] = false, // Denkphase aus: Der Judge schrieb sonst über 1.000 Token vor dem JSON
            // Prompts haben unter 2.000 Token; ohne Grenze reserviert Ollama 32K Kontext, und der Judge passt nicht mehr ganz auf die GPU
            ["options"] = new JsonObject { ["temperature"] = temperatur, ["seed"] = seed, ["num_ctx"] = 8192 },
            ["messages"] = new JsonArray(
                new JsonObject { ["role"] = "system", ["content"] = system },
                new JsonObject { ["role"] = "user", ["content"] = nachricht }),
        }, ct);
        return antwort["message"]!["content"]!.GetValue<string>();
    }

    private async Task<JsonNode> PostAsync(string pfad, JsonObject body, CancellationToken ct)
    {
        using var res = await http.PostAsJsonAsync(pfad, body, ct);
        if (!res.IsSuccessStatusCode)
            throw new HttpRequestException($"Ollama {pfad}: {(int)res.StatusCode} {await res.Content.ReadAsStringAsync(ct)}");
        return (await res.Content.ReadFromJsonAsync<JsonNode>(ct))!;
    }
}
