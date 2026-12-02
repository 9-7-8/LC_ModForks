using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Monsters;

public class CrawlerRevamp : MonoBehaviour
{
	private CrawlerAI crawler;

	private static float slowAmount = Configuration.crawlerSlowAmount.Value;

	private static float timeElapsed = 0f;

	private static float cooldown = 0f;

	public bool onCooldown = false;

	public bool hasBeenhit = false;

	public float previousAgentSpeed = 0f;

	public float previousAgentAcceleration = 0f;

	public float currentAgentSpeed = 0f;

	public float currentAgentAcceleration = 0f;

	private void Start()
	{
		crawler = ((Component)this).gameObject.GetComponent<CrawlerAI>();
	}

	private void Update()
	{
		if (!((Object)(object)crawler))
		{
			return;
		}
		if (hasBeenhit)
		{
			if (timeElapsed < 2f)
			{
				currentAgentSpeed = Mathf.Lerp(currentAgentSpeed - currentAgentSpeed * slowAmount, previousAgentSpeed, timeElapsed / 2f);
				currentAgentAcceleration = Mathf.Lerp(currentAgentAcceleration - currentAgentAcceleration * slowAmount, previousAgentAcceleration + 5f, timeElapsed / 2f);
				timeElapsed += Time.deltaTime;
			}
			else
			{
				currentAgentSpeed = previousAgentSpeed;
				currentAgentAcceleration = previousAgentAcceleration;
			}
			if (currentAgentSpeed == previousAgentSpeed)
			{
				hasBeenhit = false;
			}
			((EnemyAI)crawler).agent.speed = currentAgentSpeed;
			((EnemyAI)crawler).agent.acceleration = currentAgentAcceleration;
		}
		if (onCooldown)
		{
			cooldown += Time.deltaTime;
		}
		if (onCooldown && cooldown > 2f && hasBeenhit)
		{
			Diversity.mls.LogDebug((object)"Crawler debuff hit is over.");
			hasBeenhit = false;
			timeElapsed = 0f;
		}
		if (onCooldown && cooldown > 3f)
		{
			Diversity.mls.LogDebug((object)"Crawler debuff cooldown is over.");
			onCooldown = false;
			cooldown = 0f;
		}
	}
}
