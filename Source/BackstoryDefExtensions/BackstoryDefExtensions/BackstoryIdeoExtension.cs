using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryIdeoExtension : BackstoryExtension
{
    public List<BackstoryIdeo> ideos = new();

    public override IEnumerable<string> ConfigErrors()
    {
        for (var i = 0; i < ideos.Count; i++)
        {
            if (ideos[i].memeDef == null)
                yield return $"ideos[{i}] has no memeDef (typo, or meme from a mod that is not loaded, MayRequire missing?)";
        }

        var conflicts = ideos
            .Where(entry => entry?.memeDef != null)
            .GroupBy(entry => entry.memeDef)
            .Where(group => group.Count() > 1);

        foreach (var conflict in conflicts)
            yield return $"ideos has meme {conflict.Key.defName} multiple times, use it only once.";
    }

    public override IEnumerable<string> DescriptionLines()
    {
        foreach (var entry in ideos)
        {
            if (entry?.memeDef == null)
                continue;

            var key = entry.action == MemeAction.Adopted
                ? "BackstoryDefExtensions_IdeoAdopted"
                : "BackstoryDefExtensions_IdeoNotAdopted";
            yield return key.Translate(entry.memeDef.label.Named("MEME"));
        }
    }
}

public class BackstoryIdeo
{
    //Note: if pawn is generated with fixed ideo, this will be skipped
    //Note: entries of both backstories are matched together. Ideo which fulfills the most entries is picked, player ideos win ties
    //Note: pawn keeps its ideo if no other ideo fulfills more entries
    
    public MemeDef memeDef;
    public MemeAction action = MemeAction.Adopted;
}

public enum MemeAction : byte
{
    //Adopted: fulfilled if ideo has that meme
    Adopted,
    //NotAdopted: fulfilled if ideo does not have that meme
    NotAdopted
}