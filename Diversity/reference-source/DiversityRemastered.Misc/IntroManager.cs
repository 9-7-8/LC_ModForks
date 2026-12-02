using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiversityRemastered.Misc;

public class IntroManager : MonoBehaviour
{
	public static bool hasLoaded;

	public Animator animator;

	public GameObject sfx;

	private void Start()
	{
		hasLoaded = true;
		((MonoBehaviour)this).StartCoroutine(WaitASecBro());
	}

	public IEnumerator WaitASecBro()
	{
		yield return (object)new WaitForSeconds(1f);
		sfx.SetActive(true);
		yield return (object)new WaitForSeconds(1f);
		((Behaviour)animator).enabled = true;
		((MonoBehaviour)this).Invoke("LoadMenu", 36f);
	}

	public void LoadMenu()
	{
		SceneManager.LoadScene("MainMenu", (LoadSceneMode)0);
	}
}
