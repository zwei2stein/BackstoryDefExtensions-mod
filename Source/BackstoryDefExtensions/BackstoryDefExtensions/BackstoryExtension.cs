using Verse;

namespace BackstoryDefExtensions;

public abstract class BackstoryExtension : DefModExtension
{
    public abstract IEnumerable<string> DescriptionLines();
}
