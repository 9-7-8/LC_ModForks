using HarmonyLib;
using LethalLib.Modules;

namespace SellBodies.Patches
{
    /// <summary>v81 fork: with the Easter egg setting off, takes the Strange Device (Gameboy) out of the store.
    /// LethalLib adds its shop items in Terminal.Awake (and puts removed ones back there), so this runs after it, on
    /// every lobby load. The item stays registered, so saves and other mods' items keep their places.</summary>
    [HarmonyPatch(typeof(Terminal), "Start")]
    internal static class TerminalPatch
    {
        [HarmonyPostfix]
        static void RemoveGameboyFromStore()
        {
            if (Plugin.cfg.EASTER_EGG || Plugin.instance?.Gameboy == null) return;
            Items.RemoveShopItem(Plugin.instance.Gameboy);
        }
    }
}
