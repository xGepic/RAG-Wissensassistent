namespace Wissensassistent.Core;

public sealed record Nutzer(string Id, string Name, IReadOnlyList<string> Gruppen);

public static class Gruppen
{
    public static readonly IReadOnlySet<string> Alle = new HashSet<string> { "alle", "it", "hr", "finanzen", "gf" };
}

public static class Personas
{
    public static readonly IReadOnlyList<Nutzer> Alle =
    [
        new("anna", "Anna", ["alle", "it"]),
        new("markus", "Markus", ["alle", "hr"]),
        new("petra", "Petra", ["alle", "finanzen"]),
        new("sabine", "Sabine", ["alle", "gf", "finanzen"]),
        new("tom", "Tom", ["alle"]),
        new("lea", "Lea", ["alle"]),
    ];

    public static Nutzer Finde(string id) =>
        Alle.FirstOrDefault(p => p.Id == id) ?? throw new ArgumentException($"Unbekannte Persona '{id}'");
}
