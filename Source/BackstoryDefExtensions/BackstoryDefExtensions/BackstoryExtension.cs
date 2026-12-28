using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public abstract class BackstoryExtension : DefModExtension
{
    public abstract IEnumerable<string> DescriptionLines();

    protected static IEnumerable<string> MissingDefErrors<T>(List<T> defs, string listName) where T : Def
    {
        for (var i = 0; i < defs.Count; i++)
        {
            if (defs[i] == null)
                yield return $"{listName}[{i}] has no def (typo, or def from a mod that is not loaded, MayRequire missing?)";
        }
    }
}

public static class BackstoryExtensionUtility
{
    public static IEnumerable<T> AllExtensions<T>(this BackstoryDef? backstory) where T : BackstoryExtension
    {
        return backstory?.modExtensions?.OfType<T>() ?? [];
    }
}
