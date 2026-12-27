using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public static class BackstoryIdeoUtility
{
    public static void Apply(Pawn pawn)
    {
        if (pawn.kindDef.preventIdeo || pawn.DevelopmentalStage.Baby())
            return;
        
        if (pawn.story == null || pawn.ideo?.Ideo == null)
            return;

        ApplyFrom(pawn, pawn.story.Childhood);
        ApplyFrom(pawn, pawn.story.Adulthood);
    }

    private static void ApplyFrom(Pawn pawn, BackstoryDef backstory)
    {
        var extension = backstory?.GetModExtension<BackstoryIdeoExtension>();
        if (extension == null)
            return;

        foreach (var entry in extension.ideos)
        {
            switch (entry.action)
            {
                case MemeAction.Adopted:
                {
                    if (pawn.ideo.Ideo.memes.Contains(entry.memeDef))
                    {
                        if (Prefs.DevMode)
                            Log.Message($"[BackstoryIdeoUtility] pawn already has ideo with {entry.memeDef} meme, skipping.");
                        continue;
                    }

                    var foundIdeo = FindIdeoWithMeme(entry.memeDef);
                    if (foundIdeo != null)
                        pawn.ideo.SetIdeo(foundIdeo);
                    
                    break;
                }
                case MemeAction.NotAdopted:
                {
                    if (!pawn.ideo.Ideo.memes.Contains(entry.memeDef))
                    {
                        if (Prefs.DevMode)
                            Log.Message($"[BackstoryIdeoUtility] pawn's ideo already does not have {entry.memeDef} meme, skipping.");
                        continue;
                    }
                    
                    var foundIdeo = FindIdeoWithoutMeme(entry.memeDef);
                    if (foundIdeo != null)
                        pawn.ideo.SetIdeo(foundIdeo);
                    
                    break;
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    private static Ideo? FindIdeoWithFallback(List<Ideo> matchingIdeos)
    {
        var playerFaction = Faction.OfPlayerSilentFail;
        if (playerFaction != null)
        {
            var playerMatchingIdeos = matchingIdeos.FindAll(ideo => playerFaction.ideos.Has(ideo));

            if (!playerMatchingIdeos.Empty())
                return playerMatchingIdeos.RandomElement();
        }

        if (!matchingIdeos.Empty())
            return matchingIdeos.RandomElement();
        
        return null;
    }

    private static Ideo? FindIdeoWithMeme(MemeDef memeDef)
    {
        var matchingIdeos = Find.IdeoManager.IdeosListForReading.FindAll(ideo => ideo.memes.Contains(memeDef));
        return FindIdeoWithFallback(matchingIdeos);
    }
    
    private static Ideo? FindIdeoWithoutMeme(MemeDef memeDef)
    {
        var matchingIdeos = Find.IdeoManager.IdeosListForReading.FindAll(ideo => !ideo.memes.Contains(memeDef));
        return FindIdeoWithFallback(matchingIdeos);
    }
    
}