using System.Collections;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace CustomSounds.Patches;

/// <summary>Only applied when CustomSounds just changed BepInEx.cfg: tells the player on the main menu to restart.</summary>
[HarmonyPatch(typeof(MenuManager))]
internal class MenuPatcher
{
    [HarmonyPatch("Start")]
    [HarmonyPostfix]
    public static void StartPostFix(MenuManager __instance)
    {
        __instance.StartCoroutine(DelayedMainMenuModification());
    }

    private static IEnumerator DelayedMainMenuModification()
    {
        yield return new WaitForSeconds(0f);
        ChangeHostButtonFromMainMenu();
    }

    private static void ChangeHostButtonFromMainMenu()
    {
        Plugin.Instance.logger.LogDebug("Adding the restart note to the Host button...");
        GameObject menu = GameObject.Find("MenuContainer");
        Transform mainButtons = menu != null ? menu.transform.Find("MainButtons") : null;
        Transform hostButton = mainButtons != null ? mainButtons.Find("HostButton") : null;
        TextMeshProUGUI label = hostButton != null ? hostButton.GetComponentInChildren<TextMeshProUGUI>() : null;
        if (label == null)
            return;
        label.text = "<line-height=0.28em>" + label.text
            + "\n<size=8><color=#B0B0B0>     Please restart the game for <color=#E6B800>CustomSounds</color> to work properly!</color></size></line-height>";
    }
}
