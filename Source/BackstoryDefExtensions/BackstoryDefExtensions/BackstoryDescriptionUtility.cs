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
        var passions = Lines<BackstoryPassionExtension>(backstory);
        var hediffs = Lines<BackstoryHediffExtension>(backstory);
        var genes = ModsConfig.BiotechActive ? Lines<BackstoryGeneExtension>(backstory) : [];
        var ideos = ModsConfig.IdeologyActive ? Lines<BackstoryIdeoExtension>(backstory) : [];

        return passions.Concat(hediffs).Concat(genes).Concat(ideos);
    }

    private static IEnumerable<string> Lines<T>(BackstoryDef backstory) where T : BackstoryExtension
    {
        return backstory.AllExtensions<T>().SelectMany(extension => extension.DescriptionLines());
    }
}
