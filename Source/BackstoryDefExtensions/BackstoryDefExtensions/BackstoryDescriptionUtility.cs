using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public static class BackstoryDescriptionUtility
{
    public static string AddTo(string description, BackstoryDef backstory)
    {
        var lines = LinesFor(backstory).ToList();
        if (lines.Count == 0)
            return description;

        var block = Find.ActiveLanguageWorker.PostProcessed(string.Join("\n", lines));

        // keep "Source: mod name" line last
        if (backstory.modContentPack is { IsOfficialMod: false })
        {
            string source = "Source".Translate() + ": " + backstory.modContentPack.Name;
            var index = description.LastIndexOf(source, StringComparison.Ordinal);
            if (index >= 0)
                return description.Insert(index, block + "\n\n");
        }

        return description + "\n\n" + block;
    }

    private static IEnumerable<string> LinesFor(BackstoryDef backstory)
    {
        var passions = Lines(backstory.GetModExtension<BackstoryPassionExtension>());
        var hediffs = Lines(backstory.GetModExtension<BackstoryHediffExtension>());
        var genes = ModsConfig.BiotechActive ? Lines(backstory.GetModExtension<BackstoryGeneExtension>()) : [];
        var ideos = ModsConfig.IdeologyActive ? Lines(backstory.GetModExtension<BackstoryIdeoExtension>()) : [];

        return passions.Concat(hediffs).Concat(genes).Concat(ideos);
    }

    private static IEnumerable<string> Lines(BackstoryExtension? extension)
    {
        return extension?.DescriptionLines() ?? [];
    }
}
