using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Monsters;

public class SpiderRevamp : MonoBehaviour
{
	private SandSpiderAI spider;

	private static float slowAmount = Configuration.spiderSlowAmount.Value;

	private static float timeElapsed = 0f;

	private static float cooldown = 0f;

	public bool onCooldown = false;

	public bool hasBeenhit = false;

	public float previousAgentSpeed = 0f;

	public float previousSpiderSpeed = 0f;

	public float currentAgentSpeed = 0f;

	public float currentSpiderSpeed = 0f;

	private void Start()
	{
		spider = ((Component)this).gameObject.GetComponent<SandSpiderAI>();
	}

	private void Update()
	{
		if (!((Object)(object)spider))
		{
			return;
		}
		if (hasBeenhit)
		{
			if (timeElapsed < 1f)
			{
				currentSpiderSpeed = Mathf.Lerp(currentSpiderSpeed - currentSpiderSpeed * slowAmount, previousSpiderSpeed, timeElapsed / 1f);
				currentAgentSpeed = Mathf.Lerp(currentAgentSpeed - currentAgentSpeed * slowAmount, previousAgentSpeed, timeElapsed / 1f);
				timeElapsed += Time.deltaTime;
			}
			else
			{
				currentSpiderSpeed = previousSpiderSpeed;
				currentAgentSpeed = previousAgentSpeed;
			}
			if (currentSpiderSpeed == previousSpiderSpeed)
			{
				hasBeenhit = false;
			}
			spider.spiderSpeed = currentSpiderSpeed;
			((EnemyAI)spider).agent.speed = currentAgentSpeed;
			if (currentSpiderSpeed > 0f)
			{
				((EnemyAI)spider).creatureAnimator.SetBool("moving", true);
			}
			else
			{
				((EnemyAI)spider).creatureAnimator.SetBool("moving", false);
			}
		}
		if (onCooldown)
		{
			cooldown += Time.deltaTime;
		}
		if (onCooldown && cooldown > 1f && hasBeenhit)
		{
			Diversity.mls.LogDebug((object)"Spider debuff hit is over.");
			hasBeenhit = false;
			timeElapsed = 0f;
		}
		if (onCooldown && cooldown > 3f)
		{
			Diversity.mls.LogDebug((object)"Spider debuff cooldown is over.");
			onCooldown = false;
			cooldown = 0f;
		}
	}
}
