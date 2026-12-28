using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public static class BackstoryIdeoUtility
{
    // Pawn has only one ideo, so memes of both backstories are matched together and ideo is set at most once.
    public static void Apply(Pawn pawn)
    {
        if (pawn.kindDef.preventIdeo || pawn.DevelopmentalStage.Baby())
            return;
        
        if (pawn.story == null || pawn.ideo?.Ideo == null)
            return;

        // Changing ideo causes error if there is no player faction due to recording of history events
        if (Faction.OfPlayerSilentFail == null)
            return;

        var extensions = pawn.story.Childhood.AllExtensions<BackstoryIdeoExtension>()
            .Concat(pawn.story.Adulthood.AllExtensions<BackstoryIdeoExtension>())
            .ToList();
        if (extensions.Count == 0)
            return;

        var bestIdeos = FindBetterIdeos(pawn.ideo.Ideo, extensions);
        if (bestIdeos.Empty())
        {
            if (Prefs.DevMode)
                Log.Message($"[BackstoryIdeoUtility] no ideo fits backstories of {pawn.LabelShort} better than the current one, skipping.");
            return;
        }

        pawn.ideo.SetIdeo(PickPreferringPlayerIdeo(bestIdeos));
    }

    private static List<Ideo> FindBetterIdeos(Ideo currentIdeo, List<BackstoryIdeoExtension> extensions)
    {
        var bestIdeos = new List<Ideo>();
        var bestCount = CountFulfilled(currentIdeo, extensions);

        foreach (var ideo in Find.IdeoManager.IdeosListForReading)
        {
            var count = CountFulfilled(ideo, extensions);
            if (count > bestCount)
            {
                bestIdeos.Clear();
                bestIdeos.Add(ideo);
                bestCount = count;
            }
            else if (count == bestCount && !bestIdeos.Empty())
            {
                bestIdeos.Add(ideo);
            }
        }

        return bestIdeos;
    }

    private static int CountFulfilled(Ideo ideo, List<BackstoryIdeoExtension> extensions)
    {
        return extensions.Sum(extension => extension.CountFulfilled(ideo));
    }

    private static Ideo PickPreferringPlayerIdeo(List<Ideo> ideos)
    {
        var playerIdeos = ideos.FindAll(ideo => Faction.OfPlayer.ideos.Has(ideo));
        return playerIdeos.Empty() ? ideos.RandomElement() : playerIdeos.RandomElement();
    }
}
