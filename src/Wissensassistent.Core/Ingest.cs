using Npgsql;
using Pgvector;

namespace Wissensassistent.Core;

public static class Ingest
{
    private const int Stapel = 32;

    /// Baut den Index komplett neu auf (Ingest ist ein manueller Schritt), mit Embeddings je Embedding-Modell.
    public static async Task AusfuehrenAsync(NpgsqlDataSource db, IReadOnlyList<Dokument> dokumente, IReadOnlyList<ILlm>? embedder = null)
    {
        var chunks = dokumente.SelectMany(d => Chunker.Zerlege(d).Select(c => (Dok: d, Chunk: c))).ToList();

        // Embeddings vor der Transaktion berechnen: das ist der langsame Teil.
        var embeddings = new List<(string ChunkId, string Modell, float[] Vektor)>();
        foreach (var llm in embedder ?? [])
            foreach (var stapel in chunks.Chunk(Stapel))
            {
                var vektoren = await llm.EmbedAsync(stapel.Select(c => c.Chunk.Text).ToList());
                embeddings.AddRange(stapel.Zip(vektoren, (c, v) => (c.Chunk.Id, llm.EmbeddingModell, v)));
            }

        await using var con = await db.OpenConnectionAsync();
        await using (var schema = new NpgsqlCommand(Datenbank.Schema, con)) await schema.ExecuteNonQueryAsync();
        await con.ReloadTypesAsync(); // der Typ vector existiert erst nach "create extension"
        await using var tx = await con.BeginTransactionAsync();
        await AusfuehrenAsync(con, tx, "truncate chunk cascade");
        foreach (var (dok, chunk) in chunks)
            await AusfuehrenAsync(con, tx, "insert into chunk (id, dokument_id, titel, pfad, text, gruppen, gueltig_ab) values ($1,$2,$3,$4,$5,$6,$7)",
                chunk.Id, dok.Id, dok.Titel, chunk.Pfad, chunk.Text, dok.Gruppen.ToArray(), dok.GueltigAb);
        foreach (var (chunkId, modell, vektor) in embeddings)
            await AusfuehrenAsync(con, tx, "insert into embedding (chunk_id, modell, vektor) values ($1,$2,$3)", chunkId, modell, new Vector(vektor));
        await tx.CommitAsync();
    }

    private static async Task AusfuehrenAsync(NpgsqlConnection con, NpgsqlTransaction tx, string sql, params object[] parameter)
    {
        await using var cmd = new NpgsqlCommand(sql, con, tx);
        foreach (var p in parameter) cmd.Parameters.Add(new() { Value = p });
        await cmd.ExecuteNonQueryAsync();
    }
}
