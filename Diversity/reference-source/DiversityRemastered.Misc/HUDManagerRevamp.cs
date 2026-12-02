using UnityEngine;

namespace DiversityRemastered.Misc;

public class HUDManagerRevamp : MonoBehaviour
{
	private void Update()
	{
		DiversityManager.haunted.weight = Mathf.Lerp(DiversityManager.haunted.weight, DiversityManager.hauntedIntensity, 2f * Time.deltaTime);
		if (DiversityManager.fullscreenPass == null || DiversityManager.cameraFSPass == null || DiversityManager.eyeFSPass == null)
		{
			return;
		}
		DiversityManager.fullscreenPass.fullscreenPassMaterial.SetFloat("_intensity", DiversityManager.sinkingIntensity);
		DiversityManager.cameraFSPass.fullscreenPassMaterial.SetFloat("_magnetude", Mathf.Lerp(DiversityManager.cameraFSPass.fullscreenPassMaterial.GetFloat("_magnetude"), DiversityManager.shakeIntensity, Time.deltaTime));
		DiversityManager.cameraFSPass.fullscreenPassMaterial.SetFloat("_staticAmount", Mathf.Lerp(DiversityManager.cameraFSPass.fullscreenPassMaterial.GetFloat("_staticAmount"), DiversityManager.staticIntensity, Time.deltaTime * 2f));
		DiversityManager.cameraFSPass.fullscreenPassMaterial.SetFloat("_staticIntensity", Mathf.Lerp(DiversityManager.cameraFSPass.fullscreenPassMaterial.GetFloat("_staticIntensity"), DiversityManager.staticIntensity * 2.5f, Time.deltaTime * 2f));
		if (DiversityManager.blinking)
		{
			DiversityManager.closedIntensity = Mathf.Lerp(0f, 1f, DiversityManager.blinkingTime);
			DiversityManager.blinkingTime += Time.deltaTime * 14f;
			if (DiversityManager.blinkingTime > 1f)
			{
				DiversityManager.blinkingTime = 1f;
			}
		}
		else
		{
			DiversityManager.closedIntensity = Mathf.Lerp(0f, 1f, DiversityManager.blinkingTime);
			DiversityManager.blinkingTime -= Time.deltaTime * 6f;
			if (DiversityManager.blinkingTime < 0f)
			{
				DiversityManager.blinkingTime = 0f;
			}
		}
		DiversityManager.eyeFSPass.fullscreenPassMaterial.SetFloat("_close", DiversityManager.closedIntensity);
	}
}
