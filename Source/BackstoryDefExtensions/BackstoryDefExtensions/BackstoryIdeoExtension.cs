using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryIdeoExtension : DefModExtension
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
}

public class BackstoryIdeo
{
    //Note: if pawn is generated with fixed ideo, this will be skipped
    
    public MemeDef memeDef;
    public MemeAction action = MemeAction.Adopted;
}

public enum MemeAction : byte
{
    //Adopted: if not already assigned ideo with that meme, try to find one of existing ideos with that mem  and assign, with player ideo being first pick
    Adopted,
    //Not-Adopted: if pawn is assigned ideo with that meme, try to find one of existing ideos without that meme and assign it, with player ideo being first pick
    NotAdopted
}