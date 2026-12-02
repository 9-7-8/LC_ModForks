using HarmonyLib;
using LethalExpansion.Utils;
using UnityEngine;

namespace LethalExpansion.Patches
{
    [HarmonyPatch(typeof(HUDManager))]
    public class HUDManager_Patch
    {
        [HarmonyPatch("AddChatMessage")]
        [HarmonyPrefix]
        static bool ChatInterpreter(HUDManager __instance, string chatMessage)
        {
            //if the message begins and ends with [sync], don't show it in chat and process it's content
            if (ChatMessageProcessor.ProcessMessage(chatMessage))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        [HarmonyPatch("Update")]
        [HarmonyPostfix]
        static void Update_Postfix_Patch(HUDManager __instance)
        {
            if(GameNetworkManager.Instance.localPlayerController != null)
            {
                float num2 = (float)Mathf.RoundToInt(Mathf.Clamp(GameNetworkManager.Instance.localPlayerController.carryWeight - 1f, 0f, 100f) * 105f);
                switch (ConfigManager.Instance.FindItemValue<int>("WeightUnit"))
                {
                    case 1:
                        __instance.weightCounter.text = string.Format("{0} kg", ConfigManager.Instance.FindItemValue<bool>("ConvertPoundsToKilograms") ? Mathf.RoundToInt(num2 * 0.4536f) : num2);
                        break;
                    case 2:
                        __instance.weightCounter.text = string.Format("{0} kg\n{1} lb", Mathf.RoundToInt(num2 * 0.4536f), num2);
                        break;
                    default:
                        break;
                }
            }
        }
        // v81 fork: SetClock no longer returns the text (the original's copy of it failed to patch), and the game's own
        // 12-hour clock is fine, so only the 24-hour option replaces it now.
        [HarmonyPatch(nameof(HUDManager.SetClock))]
        [HarmonyPrefix]
        public static bool SetClock_Prefix_Patch(HUDManager __instance, float timeNormalized, float numberOfHours)
        {
            if (!ConfigManager.Instance.FindItemValue<bool>("24HoursClock") || __instance.clockNumber == null)
            {
                return true;
            }
            int minutes = (int)(timeNormalized * (60f * numberOfHours)) + 360;
            string text = string.Format("{0:0}:{1:00}", (minutes / 60) % 24, minutes % 60);
            if (__instance.clockNumber.text != text)
            {
                __instance.clockNumber.text = text;
            }
            return false;
        }
        [HarmonyPatch(nameof(HUDManager.SetClockVisible))]
        [HarmonyPostfix]
        public static void SetClockVisible_Postfix_Patch(HUDManager __instance)
        {
            if (ConfigManager.Instance.FindItemValue<bool>("ClockAlwaysVisible"))
            {
                __instance.Clock.targetAlpha = 1f;
            }
        }
    }
}
