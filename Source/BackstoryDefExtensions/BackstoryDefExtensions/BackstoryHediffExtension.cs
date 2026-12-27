using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryHediffExtension : DefModExtension
{
    public List<BackstoryHediff> hediffs = new();

    public override IEnumerable<string> ConfigErrors()
    {
        for (var i = 0; i < hediffs.Count; i++)
        {
            if (hediffs[i]?.def == null)
                yield return $"hediffs[{i}] has no def (typo, or hediff from a mod that is not loaded, MayRequire missing?)";
        }
    }
}

// same fields as vanilla StartingHediff (from PawnKindDef), plus the part and a duplicate check
public class BackstoryHediff : StartingHediff
{
    public BodyPartDef part; // null: whole body
    public bool skipIfAlreadyExists = true;
}

// Implement this if you want a custom hediff to do something special before it is added to the pawn
public interface IBackstoryHediff
{
    void PreAddFromBackstory(Pawn pawn, BackstoryDef backstory);
}


