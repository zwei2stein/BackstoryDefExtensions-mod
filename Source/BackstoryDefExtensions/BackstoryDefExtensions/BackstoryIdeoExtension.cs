using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryIdeoExtension : BackstoryExtension
{
    //Note: if pawn is generated with fixed ideo, this will be skipped
    //Note: memes of both backstories are matched together. Ideo which fulfills the most of them is picked, player ideos win ties
    //Note: pawn keeps its ideo if no other ideo fulfills more memes

    //Preferred: fulfilled if ideo has that meme
    public List<MemeDef> preferredMemes = new();
    //Avoided: fulfilled if ideo does not have that meme
    public List<MemeDef> avoidedMemes = new();

    public int CountFulfilled(Ideo ideo)
    {
        return preferredMemes.Count(meme => ideo.memes.Contains(meme)) + avoidedMemes.Count(meme => !ideo.memes.Contains(meme));
    }

    public override IEnumerable<string> ConfigErrors()
    {
        var repeatedMemes = preferredMemes.Concat(avoidedMemes)
            .Where(meme => meme != null)
            .GroupBy(meme => meme)
            .Where(group => group.Count() > 1);

        return MissingDefErrors(preferredMemes, nameof(preferredMemes))
            .Concat(MissingDefErrors(avoidedMemes, nameof(avoidedMemes)))
            .Concat(repeatedMemes.Select(repeated => $"has meme {repeated.Key.defName} multiple times in {nameof(preferredMemes)} and {nameof(avoidedMemes)}, use it only once."));
    }

    public override IEnumerable<string> DescriptionLines()
    {
        foreach (var meme in preferredMemes.Where(meme => meme != null))
            yield return "BackstoryDefExtensions_IdeoAdopted".Translate(meme.label.Named("MEME"));

        foreach (var meme in avoidedMemes.Where(meme => meme != null))
            yield return "BackstoryDefExtensions_IdeoNotAdopted".Translate(meme.label.Named("MEME"));
    }
}
