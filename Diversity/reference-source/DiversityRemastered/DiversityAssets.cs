using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered;

public class DiversityAssets : MonoBehaviour
{
	[Serializable]
	public class RandomSoundAudioClip
	{
		public DiversitySoundManager.SoundType soundType;

		public AudioClip[] audioClips;
	}

	[Serializable]
	public class SoundAudioClip
	{
		public DiversitySoundManager.SoundType soundType;

		public AudioClip audioClip;
	}

	public SoundAudioClip[] soundAudioClipArray;

	public RandomSoundAudioClip[] randomSoundAudioClipArray;

	public static DiversityAssets Instance { get; private set; }

	private void Awake()
	{
		if ((Object)(object)Instance == (Object)null)
		{
			Instance = this;
			Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
		}
		else
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}
}
