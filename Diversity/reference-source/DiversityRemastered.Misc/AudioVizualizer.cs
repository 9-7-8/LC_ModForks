using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class AudioVizualizer : MonoBehaviour
{
	public AudioSource audioSource;

	public float updateStep = 0.1f;

	public int sampleDataLength = 1024;

	private float currentUpdateTime = 0f;

	private float clipLoudness;

	private float[] clipSampleData;

	private int currentVizualizer = 0;

	public RectTransform[] audioVizualizer;

	private void Awake()
	{
		clipSampleData = new float[sampleDataLength];
		((MonoBehaviour)this).StartCoroutine(SetSize(audioVizualizer, updateStep));
	}

	private void Update()
	{
		currentUpdateTime += Time.deltaTime;
		if (currentUpdateTime >= updateStep)
		{
			currentUpdateTime = 0f;
			if (((Object)(object)audioSource.clip))
			{
				audioSource.clip.GetData(clipSampleData, audioSource.timeSamples);
			}
			clipLoudness = 0f;
			float[] array = clipSampleData;
			foreach (float num in array)
			{
				clipLoudness += Mathf.Abs(num);
			}
			clipLoudness /= sampleDataLength;
		}
	}

	private IEnumerator SetSize(RectTransform[] samples, float time)
	{
		while (true)
		{
			float size = Mathf.Clamp(clipLoudness * 10f, 0.03f, 1f);
			bool playing = audioSource.isPlaying;
			yield return (object)new WaitForSeconds(time);
			for (int i = samples.Length - 1; i >= 0; i--)
			{
				if (i > 0)
				{
					Vector3 previousSampleSize = ((Transform)samples[i - 1]).localScale;
					((Transform)samples[i]).localScale = previousSampleSize;
				}
			}
			Vector3 firstSampleSize = ((Transform)samples[0]).localScale;
			if (playing)
			{
				firstSampleSize.y = size;
			}
			else
			{
				firstSampleSize.y = 0.03f;
			}
			((Transform)samples[0]).localScale = firstSampleSize;
		}
	}
}
