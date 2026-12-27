using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public abstract class BackstoryExtension : DefModExtension
{
    public abstract IEnumerable<string> DescriptionLines();
}

public static class BackstoryExtensionUtility
{
    public static IEnumerable<T> AllExtensions<T>(this BackstoryDef? backstory) where T : BackstoryExtension
    {
        return backstory?.modExtensions?.OfType<T>() ?? [];
    }
}
