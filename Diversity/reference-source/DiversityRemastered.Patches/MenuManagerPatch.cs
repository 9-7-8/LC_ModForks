using System.Linq;
using DiversityRemastered.Misc;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(MenuManager))]
internal class MenuManagerPatch
{
	[HarmonyPatch(typeof(MenuManager), "Awake")]
	[HarmonyPrefix]
	private static void Awake(MenuManager __instance)
	{
		bool flag = false;
		if (ES3.KeyExists("DiversityIntro1"))
		{
			flag = ES3.Load<bool>("DiversityIntro1");
		}
		if (!IntroManager.hasLoaded && (Configuration.introCutscene.Value || !flag))
		{
			SceneManager.LoadScene((from x in ContentLoader.sceneAssets.GetAllScenePaths()
				where x.Contains("Cutscene1")
				select x).ToArray()[0]);
			ES3.Save<bool>("DiversityIntro1", true);
		}
		if (Configuration.menuMusic.Value)
		{
			AudioClip menuMusic = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Remastered/audios/menu.wav");
			__instance.menuMusic = menuMusic;
		}
	}
}
