using Npgsql;

namespace Wissensassistent.Core;

public sealed record Treffer(string ChunkId, string DokumentId, string Titel, string Pfad, string Text, DateOnly GueltigAb, double Score);

public sealed class Suche(NpgsqlDataSource db)
{
    /// Liefert die besten k Chunks, ausschließlich aus dem sichtbaren Korpus des Nutzers (ADR 0001).
    public async Task<IReadOnlyList<Treffer>> SucheAsync(Nutzer nutzer, string frage, int k = 5)
    {
        // plainto_tsquery verknüpft mit UND; für Fragen in natürlicher Sprache brauchen wir ODER.
        const string sql = """
            with q as (select replace(plainto_tsquery('german', $1)::text, '&', '|')::tsquery as q)
            select c.id, c.dokument_id, c.titel, c.pfad, c.text, c.gueltig_ab, ts_rank_cd(c.tsv, q.q) as score
            from chunk c, q
            where c.gruppen && $2 and c.tsv @@ q.q
            order by score desc, c.id
            limit $3
            """;
        return await LeseAsync(sql, frage, nutzer.Gruppen.ToArray(), k);
    }

    private async Task<IReadOnlyList<Treffer>> LeseAsync(string sql, params object[] parameter)
    {
        await using var cmd = db.CreateCommand(sql);
        foreach (var p in parameter) cmd.Parameters.Add(new() { Value = p });
        await using var r = await cmd.ExecuteReaderAsync();
        var treffer = new List<Treffer>();
        while (await r.ReadAsync())
            treffer.Add(new(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4),
                r.GetFieldValue<DateOnly>(5), Convert.ToDouble(r.GetValue(6))));
        return treffer;
    }
}
