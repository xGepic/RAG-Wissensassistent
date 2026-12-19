using System.Text;

namespace Wissensassistent.Core;

public sealed record Chunk(string Id, string DokumentId, string Pfad, string Text);

public static class Chunker
{
    // shortcut: ~4 Zeichen pro Token statt echtem Tokenizer, reicht für die Obergrenze von ~500 Tokens.
    private const int MaxZeichen = 2000;
    private const int Ueberlappung = 200;

    public static IEnumerable<Chunk> Zerlege(Dokument dok)
    {
        var pfad = new List<(int Ebene, string Titel)>();
        var abschnitt = new StringBuilder();
        var nr = 0;
        var imCode = false;

        IEnumerable<Chunk> Abschliessen()
        {
            var body = abschnitt.ToString().Trim();
            abschnitt.Clear();
            if (body.Length == 0) yield break;
            var pfadText = string.Join(" > ", pfad.Select(p => p.Titel));
            foreach (var teil in Teile(body))
                yield return new Chunk($"{dok.Id}#{nr++}", dok.Id, pfadText, $"{dok.Titel}\n{pfadText}\n\n{teil}");
        }

        foreach (var zeile in dok.Inhalt.Split('\n'))
        {
            if (zeile.TrimStart().StartsWith("```")) imCode = !imCode;
            var ebene = imCode ? 0 : zeile.TakeWhile(c => c == '#').Count();
            if (ebene is > 0 and <= 6 && zeile.Length > ebene && zeile[ebene] == ' ')
            {
                foreach (var c in Abschliessen()) yield return c;
                pfad.RemoveAll(p => p.Ebene >= ebene);
                pfad.Add((ebene, zeile[(ebene + 1)..].Trim()));
            }
            else abschnitt.AppendLine(zeile);
        }
        foreach (var c in Abschliessen()) yield return c;
    }

    private static IEnumerable<string> Teile(string body)
    {
        if (body.Length <= MaxZeichen) { yield return body; yield break; }
        for (var start = 0; start < body.Length; start += MaxZeichen - Ueberlappung)
        {
            yield return body.Substring(start, Math.Min(MaxZeichen, body.Length - start));
            if (start + MaxZeichen >= body.Length) yield break;
        }
    }
}
