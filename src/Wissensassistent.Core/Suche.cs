using Npgsql;
using Pgvector;

namespace Wissensassistent.Core;

public sealed record Treffer(string ChunkId, string DokumentId, string Titel, string Pfad, string Text, DateOnly GueltigAb, double Score);

public enum Suchmodus { Bm25, Vektor, Hybrid }

public sealed class Suche
{
    private readonly NpgsqlDataSource _db;
    private readonly Suchmodus _modus;
    private readonly ILlm? _llm;

    public Suche(NpgsqlDataSource db, Suchmodus modus = Suchmodus.Bm25, ILlm? llm = null)
    {
        if (modus != Suchmodus.Bm25 && llm is null) throw new ArgumentException($"Suchmodus {modus} braucht ein Embedding-Modell", nameof(llm));
        (_db, _modus, _llm) = (db, modus, llm);
    }

    /// Liefert die besten k Chunks, ausschließlich aus dem sichtbaren Korpus des Nutzers (ADR 0001).
    /// Der Gruppenfilter steht in jeder Abfrage vor dem Ranking.
    public async Task<IReadOnlyList<Treffer>> SucheAsync(Nutzer nutzer, string frage, int k = 5)
    {
        var gruppen = nutzer.Gruppen.ToArray();
        return _modus switch
        {
            Suchmodus.Bm25 => await Bm25Async(gruppen, frage, k),
            Suchmodus.Vektor => await VektorAsync(gruppen, frage, k),
            _ => await HybridAsync(gruppen, frage, k),
        };
    }

    // "BM25" heißt der Modus wie in der Spec; gerankt wird mit Postgres ts_rank_cd (Cover Density), nicht mit echtem BM25.
    private Task<List<Treffer>> Bm25Async(string[] gruppen, string frage, int k) => LeseAsync("""
        with q as (select replace(plainto_tsquery('german', $1)::text, '&', '|')::tsquery as q)
        select c.id, c.dokument_id, c.titel, c.pfad, c.text, c.gueltig_ab, ts_rank_cd(c.tsv, q.q)::float8
        from chunk c, q
        where c.gruppen && $2 and c.tsv @@ q.q
        order by 7 desc, c.id
        limit $3
        """, frage, gruppen, k); // plainto_tsquery verknüpft mit UND; Fragen in natürlicher Sprache brauchen ODER.

    private async Task<List<Treffer>> VektorAsync(string[] gruppen, string frage, int k)
    {
        var vektor = new Vector((await _llm!.EmbedAsync([frage]))[0]);
        // Exakte Suche ohne ANN-Index: das Korpus ist klein (Spec).
        return await LeseAsync("""
            select c.id, c.dokument_id, c.titel, c.pfad, c.text, c.gueltig_ab, 1 - (e.vektor <=> $1)
            from chunk c join embedding e on e.chunk_id = c.id and e.modell = $2
            where c.gruppen && $3
            order by e.vektor <=> $1, c.id
            limit $4
            """, vektor, _llm.EmbeddingModell, gruppen, k);
    }

    private async Task<List<Treffer>> HybridAsync(string[] gruppen, string frage, int k)
    {
        // Reciprocal Rank Fusion über beide Listen.
        const int rrfK = 60;
        var tiefe = Math.Max(k, 20);
        var punkte = new Dictionary<string, (Treffer Treffer, double Score)>();
        foreach (var liste in new[] { await Bm25Async(gruppen, frage, tiefe), await VektorAsync(gruppen, frage, tiefe) })
            for (var i = 0; i < liste.Count; i++)
            {
                var t = liste[i];
                punkte[t.ChunkId] = (t, punkte.GetValueOrDefault(t.ChunkId).Score + 1.0 / (rrfK + i + 1));
            }
        return punkte.Values
            .OrderByDescending(p => p.Score).ThenBy(p => p.Treffer.ChunkId, StringComparer.Ordinal)
            .Take(k)
            .Select(p => p.Treffer with { Score = p.Score })
            .ToList();
    }

    private async Task<List<Treffer>> LeseAsync(string sql, params object[] parameter)
    {
        await using var cmd = _db.CreateCommand(sql);
        foreach (var p in parameter) cmd.Parameters.Add(new() { Value = p });
        await using var r = await cmd.ExecuteReaderAsync();
        var treffer = new List<Treffer>();
        while (await r.ReadAsync())
            treffer.Add(new(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4),
                r.GetFieldValue<DateOnly>(5), r.GetDouble(6)));
        return treffer;
    }
}
