using DiversityRemastered.Properties;
using UnityEngine;
using Resources = DiversityRemastered.Properties.Resources;
using Object = UnityEngine.Object;

namespace DiversityRemastered;

public class ContentLoader
{
	public static AssetBundle MainAssets;

	public static AssetBundle extraAssets;

	public static AssetBundle sceneAssets;

	public static void Load()
	{
		Diversity.mls.LogDebug((object)"Loading internal assets...");
		if ((Object)(object)MainAssets == (Object)null)
		{
			MainAssets = AssetBundle.LoadFromMemory(Resources.diversity);
		}
		if ((Object)(object)extraAssets == (Object)null)
		{
			extraAssets = AssetBundle.LoadFromMemory(Resources.diversity_extra);
		}
		if ((Object)(object)sceneAssets == (Object)null)
		{
			sceneAssets = AssetBundle.LoadFromMemory(Resources.diversity_scenes);
		}
		Diversity.mls.LogDebug((object)"Internal assets loaded!");
	}
}
