using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public static class BackstoryGeneUtility
{
    public static void Apply(Pawn pawn)
    {
        if (pawn.story == null || pawn.genes == null)
            return;

        ApplyFrom(pawn, pawn.story.Childhood);
        ApplyFrom(pawn, pawn.story.Adulthood);
    }

    private static void ApplyFrom(Pawn pawn, BackstoryDef backstory)
    {
        foreach (var extension in backstory.AllExtensions<BackstoryGeneExtension>())
        {
            // Gene can be twice (Xeno + Endo)
            var genesToRemove = pawn.genes.GenesListForReading.Where(gene => extension.removedGenes.Contains(gene.def)).ToList();
            foreach (var gene in genesToRemove)
                pawn.genes.RemoveGene(gene);

            foreach (var geneDef in extension.endogenes.Where(geneDef => geneDef != null))
                pawn.genes.AddGene(geneDef, false);

            foreach (var geneDef in extension.xenogenes.Where(geneDef => geneDef != null))
                pawn.genes.AddGene(geneDef, true);
        }
    }
}
