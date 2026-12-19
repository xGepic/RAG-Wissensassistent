using Npgsql;

namespace Wissensassistent.Core;

public static class Ingest
{
    /// Baut den Index komplett neu auf (Ingest ist ein manueller Schritt).
    public static async Task AusfuehrenAsync(NpgsqlDataSource db, IReadOnlyList<Dokument> dokumente)
    {
        var chunks = dokumente.SelectMany(d => Chunker.Zerlege(d).Select(c => (Dok: d, Chunk: c))).ToList();

        await using var con = await db.OpenConnectionAsync();
        await using var tx = await con.BeginTransactionAsync();
        await using (var schema = new NpgsqlCommand(Datenbank.Schema + "truncate chunk cascade;", con, tx))
            await schema.ExecuteNonQueryAsync();

        foreach (var (dok, chunk) in chunks)
        {
            await using var cmd = new NpgsqlCommand(
                "insert into chunk (id, dokument_id, titel, pfad, text, gruppen, gueltig_ab) values ($1,$2,$3,$4,$5,$6,$7)", con, tx);
            cmd.Parameters.Add(new() { Value = chunk.Id });
            cmd.Parameters.Add(new() { Value = dok.Id });
            cmd.Parameters.Add(new() { Value = dok.Titel });
            cmd.Parameters.Add(new() { Value = chunk.Pfad });
            cmd.Parameters.Add(new() { Value = chunk.Text });
            cmd.Parameters.Add(new() { Value = dok.Gruppen.ToArray() });
            cmd.Parameters.Add(new() { Value = dok.GueltigAb });
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
    }
}
