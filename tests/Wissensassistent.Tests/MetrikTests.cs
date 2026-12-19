using Wissensassistent.Eval;

namespace Wissensassistent.Tests;

public sealed class MetrikTests
{
    [Fact]
    public void Dokumentrang_fasst_Chunks_desselben_Dokuments_zusammen()
    {
        Assert.Equal(["a", "c", "b"], Metriken.Dokumentrang(["a", "a", "c", "a", "b"]));
    }

    [Fact]
    public void Recall_und_reziproker_Rang_auf_Dokumentebene()
    {
        string[] rang = ["a", "b", "c", "d", "e", "f"];

        Assert.Equal(0.5, Metriken.RecallAt(rang, ["c", "f"], 5));
        Assert.Equal(1.0, Metriken.RecallAt(rang, ["c", "f"], 20));
        Assert.Equal(1.0 / 3, Metriken.ReziprokerRang(rang, ["c", "f"]), 6);
        Assert.Equal(0.0, Metriken.ReziprokerRang(rang, ["x"]));
    }
}
