using Npgsql;
using Testcontainers.PostgreSql;
using Wissensassistent.Core;

namespace Wissensassistent.Tests;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("pgvector/pgvector:pg17")
        .Build();

    public NpgsqlDataSource Db { get; private set; } = null!;
    public string Verbindung => _container.GetConnectionString();
    public FakeLlm Embedder { get; } = new();
    public IReadOnlyList<Dokument> Dokumente { get; } = Korpus.Lade(Path.Combine(Repo.Wurzel, "korpus"));

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        Db = Datenbank.Erstelle(_container.GetConnectionString());
        await Ingest.AusfuehrenAsync(Db, Dokumente, [Embedder]);
    }

    public async Task DisposeAsync()
    {
        await Db.DisposeAsync();
        await _container.DisposeAsync();
    }
}

[CollectionDefinition("Postgres")]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>;

public static class Repo
{
    public static string Wurzel { get; } = FindeWurzel();

    private static string FindeWurzel()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Wissensassistent.slnx"))) return dir.FullName;
        throw new InvalidOperationException("Repo-Wurzel nicht gefunden");
    }
}
