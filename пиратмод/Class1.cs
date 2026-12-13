using MelonLoader;
using HarmonyLib;

[assembly: MelonInfo(typeof(PirateMod.Main), "Pirate Mod", "1.0.0", "Пират")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace PirateMod
{
    public class Main : MelonMod
    {
        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Пират на борту! 🏴‍☠️");
        }
    }
}
