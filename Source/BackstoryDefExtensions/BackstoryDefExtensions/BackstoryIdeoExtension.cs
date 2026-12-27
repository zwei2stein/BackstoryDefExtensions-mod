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
    
    public MemeDef memeDef;
    public MemeAction action = MemeAction.Adopted;
}

public enum MemeAction : byte
{
    //Adopted: if the pawn's ideo does not have that meme, try to find an existing ideo with it and assign it, with player ideos being the first pick
    Adopted,
    //NotAdopted: if the pawn's ideo has that meme, try to find an existing ideo without it and assign it, with player ideos being the first pick
    NotAdopted
}