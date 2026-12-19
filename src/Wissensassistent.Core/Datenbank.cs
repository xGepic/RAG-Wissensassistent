using Npgsql;
using Pgvector.Npgsql;

namespace Wissensassistent.Core;

public static class Datenbank
{
    public const string StandardVerbindung = "Host=localhost;Port=5432;Username=wissen;Password=wissen;Database=wissen";

    public static NpgsqlDataSource Erstelle(string verbindung)
    {
        var builder = new NpgsqlDataSourceBuilder(verbindung);
        builder.UseVector();
        return builder.Build();
    }

    internal const string Schema = """
        create extension if not exists vector;
        create table if not exists chunk (
            id text primary key,
            dokument_id text not null,
            titel text not null,
            pfad text not null,
            text text not null,
            gruppen text[] not null,
            gueltig_ab date not null,
            tsv tsvector generated always as (to_tsvector('german', text)) stored
        );
        create index if not exists chunk_tsv on chunk using gin (tsv);
        create table if not exists embedding (
            chunk_id text not null references chunk(id) on delete cascade,
            modell text not null,
            vektor vector not null,
            primary key (chunk_id, modell)
        );
        """;
}
