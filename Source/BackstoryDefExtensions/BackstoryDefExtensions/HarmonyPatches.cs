using HarmonyLib;
using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

[HarmonyPatch(typeof(PawnGenerator), "GenerateInitialHediffs")]
public static class Patch_PawnGenerator_GenerateInitialHediffs
{
    // Vanilla sets ideo just before this method. Scars, blindness, style and gear come after and depend on ideo.
    // Only called for new pawns, never for redressed world pawns.
    public static void Prefix(Pawn pawn, PawnGenerationRequest request)
    {
        try
        {
            // FixedIdeo: caller wants this exact ideo, do not override
            if (ModsConfig.IdeologyActive && request.FixedIdeo == null)
                BackstoryIdeoUtility.Apply(pawn);
        }
        catch (Exception ex)
        {
            var error = $"[BackstoryDefExtensions] Failed to apply backstory ideo to {pawn?.LabelShort}: {ex}";
            Log.ErrorOnce(error, error.GetHashCode());
        }
    }

    public static void Postfix(Pawn pawn)
    {
        try
        {
            BackstoryHediffUtility.Apply(pawn);
        }
        catch (Exception ex)
        {
            var error = $"[BackstoryDefExtensions] Failed to add backstory hediffs to {pawn?.LabelShort}: {ex}";
            Log.ErrorOnce(error, error.GetHashCode());
        }
    }
}

[HarmonyPatch(typeof(PawnGenerator), "GenerateSkills")]
public static class Patch_PawnGenerator_GenerateSkills
{
    public static void Postfix(Pawn pawn)
    {
        try
        {
            BackstoryPassionUtility.Apply(pawn);
        }
        catch (Exception ex)
        {
            var error = $"[BackstoryDefExtensions] Failed to add backstory passions to {pawn?.LabelShort}: {ex}";
            Log.ErrorOnce(error, error.GetHashCode());
        }
    }
}

[HarmonyPatch(typeof(PawnGenerator),  "GenerateGenes")]
public static class Patch_PawnGenerator_GenerateGenes
{
    public static void Postfix(Pawn pawn)
    {
        try
        {
            if (ModsConfig.BiotechActive)
                BackstoryGeneUtility.Apply(pawn);
        }
        catch (Exception ex)
        {
            var error = $"[BackstoryDefExtensions] Failed to add backstory genes to {pawn?.LabelShort}: {ex}";
            Log.ErrorOnce(error, error.GetHashCode());
        }
    }
}

[HarmonyPatch(typeof(BackstoryDef), nameof(BackstoryDef.FullDescriptionFor))]
public static class Patch_BackstoryDef_FullDescriptionFor
{
    public static void Postfix(BackstoryDef __instance, ref TaggedString __result)
    {
        try
        {
            __result = BackstoryDescriptionUtility.AddTo((string)__result, __instance);
        }
        catch (Exception ex)
        {
            var error = $"[BackstoryDefExtensions] Failed to describe backstory {__instance?.defName}: {ex}";
            Log.ErrorOnce(error, error.GetHashCode());
        }
    }
}
