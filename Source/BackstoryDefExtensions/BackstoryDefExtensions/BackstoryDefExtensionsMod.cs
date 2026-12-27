using Verse;

namespace BackstoryDefExtensions
{
    [StaticConstructorOnStartup]
    public class BackstoryDefExtensionsModStatic
    {
        static BackstoryDefExtensionsModStatic()
        {
            //Run harmony patches
            var harmony = new HarmonyLib.Harmony("BackstoryDefExtensions");
            harmony.PatchAll();

            if (Prefs.DevMode)
                Log.Message("[BackstoryDefExtensions] loaded!");
        }
    }

}