// MemeSoundboard v81 Patch (GPL-3.0).
using System.Linq;
using BepInEx.Logging;
using LethalLib.Modules;
using MemeSoundboard;

namespace MemeSoundboardV81Patch
{
    /// <summary>
    /// MemeSoundboard 1.1.2 registers its shop item with LethalLib together with a brand-new, empty TerminalNode as the
    /// item's info page (no name, <c>displayText</c> null). LethalLib only fills in a default page when it gets no node at
    /// all, so the terminal's "info soundboard" result has no text. Code that reads every info page as the terminal
    /// starts (DawnLib's <c>TerminalCommandRegistration.AssignTerminalPriorites</c>, on Terminal.Start) then throws a
    /// NullReferenceException. This fills in that same node, once, right after MemeSoundboard has registered it and long
    /// before any terminal exists, so nothing has to be patched in the game.
    /// </summary>
    internal static class InfoPageFix
    {
        /// <summary>The info page, written like the game's own (plain text, ends with a blank line).</summary>
        internal const string InfoText =
            "A handheld soundboard loaded with meme sounds: Vine Boom, Metal Pipe, Yippee and more. "
            + "Everyone nearby hears it.\n\n"
            + "While holding it, press R for the next sound and Q for the previous one; the selected sound shows on its screen. "
            + "Use it to play the sound.\n\n";

        internal static void Apply(ManualLogSource log)
        {
            var prefab = MemeSoundboardBase.soundboardItemPrefab;
            if (prefab == null)
            {
                log.LogError("MemeSoundboard didn't finish loading (it has no soundboard item), so there is no info page to fix. See its own errors above.");
                return;
            }

            var shopItem = Items.shopItems.FirstOrDefault(s => s.item != null && s.item.spawnPrefab == prefab);
            if (shopItem == null)
            {
                log.LogError("MemeSoundboard's soundboard isn't in LethalLib's shop list, so there is no info page to fix.");
                return;
            }

            var node = shopItem.itemInfo;
            if (node == null)
            {
                log.LogInfo("MemeSoundboard registered no info page of its own; LethalLib adds its default one. Nothing to fix.");
                return;
            }
            if (!string.IsNullOrEmpty(node.displayText))
            {
                log.LogInfo("MemeSoundboard's info page already has text. Nothing to fix.");
                return;
            }

            string itemName = string.IsNullOrEmpty(shopItem.item.itemName) ? "Soundboard" : shopItem.item.itemName;
            node.name = itemName.Replace(" ", "-") + "InfoNode";   // LethalLib's naming for the info pages it makes
            node.displayText = InfoText;
            node.clearPreviousText = true;
            node.maxCharactersToType = 25;
            log.LogInfo($"Gave the {itemName} its terminal info page (MemeSoundboard registered it empty).");
        }
    }
}
