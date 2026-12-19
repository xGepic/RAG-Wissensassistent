using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Wissensassistent.Core;

namespace Wissensassistent.Tests;

/// Ersetzt Ollama in Tests: deterministische Bag-of-Words-Embeddings, Chat-Antwort vom Test vorgegeben.
public sealed partial class FakeLlm(Func<string, string>? chat = null) : ILlm
{
    private const int Dimensionen = 512;

    public string EmbeddingModell => "fake";

    public Task<float[][]> EmbedAsync(IReadOnlyList<string> texte, CancellationToken ct = default) =>
        Task.FromResult(texte.Select(Embed).ToArray());

    public Task<string> ChatAsync(string system, string nachricht, JsonObject format, CancellationToken ct = default) =>
        Task.FromResult((chat ?? throw new InvalidOperationException("Kein Chat vorgegeben"))(nachricht));

    private static float[] Embed(string text)
    {
        var v = new float[Dimensionen];
        v[0] = 1; // nie der Nullvektor, sonst ist die Kosinusdistanz undefiniert
        foreach (Match m in Wort().Matches(text.ToLowerInvariant()))
            v[1 + (int)(Fnv(m.Value) % (Dimensionen - 1))] += 1;
        var norm = MathF.Sqrt(v.Sum(x => x * x));
        return v.Select(x => x / norm).ToArray();
    }

    private static uint Fnv(string s)
    {
        var h = 2166136261;
        foreach (var c in s) h = (h ^ c) * 16777619;
        return h;
    }

    [GeneratedRegex(@"\w+")]
    private static partial Regex Wort();
}
