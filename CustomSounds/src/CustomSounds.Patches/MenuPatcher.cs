using System.Collections;
using HarmonyLib;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomSounds.Patches;

[HarmonyPatch(typeof(MenuManager))]
internal class MenuPatcher
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void StartPostFix(MenuManager __instance)
	{
		((MonoBehaviour)__instance).StartCoroutine(DelayedMainMenuModification());
	}

	private static IEnumerator DelayedMainMenuModification()
	{
		yield return (object)new WaitForSeconds(0f);
		ChangeHostButtonFromMainMenu();
	}

	private static void ChangeHostButtonFromMainMenu()
	{
		Debug.Log((object)"Attempting to add a description to the Host button...");
		GameObject val = GameObject.Find("MenuContainer");
		Transform val2 = ((val != null) ? val.transform.Find("MainButtons") : null);
		object obj;
		if (val2 == null)
		{
			obj = null;
		}
		else
		{
			Transform obj2 = val2.Find("HostButton");
			obj = ((obj2 != null) ? ((Component)obj2).gameObject : null);
		}
		GameObject val3 = (GameObject)obj;
		if (!((Object)(object)val == (Object)null) && !((Object)(object)val2 == (Object)null) && !((Object)(object)val3 == (Object)null))
		{
			string text = ((TMP_Text)val3.GetComponentInChildren<TextMeshProUGUI>()).text;
			((TMP_Text)val3.GetComponentInChildren<TextMeshProUGUI>()).text = "<line-height=0.28em>" + text + "\n<size=8><color=#B0B0B0>     Please restart the game for <color=#E6B800>CustomSounds</color> to work properly!</color></size></line-height>";
		}
	}
}
