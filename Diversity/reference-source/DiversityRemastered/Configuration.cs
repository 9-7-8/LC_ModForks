using BepInEx.Configuration;

namespace DiversityRemastered;

public class Configuration
{
	public static ConfigEntry<bool> spiderRevamp;

	public static ConfigEntry<float> spiderSlowAmount;

	public static ConfigEntry<bool> crawlerRevamp;

	public static ConfigEntry<float> crawlerSlowAmount;

	public static ConfigEntry<bool> centipedeRevamp;

	public static ConfigEntry<int> clickAmount;

	public static ConfigEntry<int> hurtChance;

	public static ConfigEntry<bool> brakenRevamp;

	public static ConfigEntry<bool> brakenFlashight;

	public static ConfigEntry<bool> brakenSpace;

	public static ConfigEntry<bool> brakenSnatchCompatibility;

	public static ConfigEntry<float> brakenRange;

	public static ConfigEntry<bool> brakenAnger;

	public static ConfigEntry<float> brakenAngerTime;

	public static ConfigEntry<int> flickerChance;

	public static ConfigEntry<int> breakerChance;

	public static ConfigEntry<bool> apparatusAnger;

	public static ConfigEntry<bool> chaseTriggerer;

	public static ConfigEntry<bool> dressGirlRevamp;

	public static ConfigEntry<float> walkieTalkieFrequency;

	public static ConfigEntry<bool> dressGirlIsolation;

	public static ConfigEntry<float> interactRange;

	public static ConfigEntry<bool> walker;

	public static ConfigEntry<int> walkerContactAmount;

	public static ConfigEntry<float> walkerLurkTimeMultiplier;

	public static ConfigEntry<int> walkerChance;

	public static ConfigEntry<float> stairsLengthMultiplier;

	public static ConfigEntry<bool> watcher;

	public static ConfigEntry<int> watcherWeight;

	public static ConfigEntry<float> watcherSlamMultiplier;

	public static ConfigEntry<bool> speaker;

	public static ConfigEntry<bool> posters;

	public static ConfigEntry<bool> shipCutscene;

	public static ConfigEntry<bool> pufferRevamp;

	public static ConfigEntry<bool> hydrogeneRevamp;

	public static ConfigEntry<bool> introCutscene;

	public static ConfigEntry<bool> menuMusic;

	public static void Load()
	{
		spiderRevamp = Diversity.config.Bind<bool>("Spider", "SpiderRevamp", true, "Should spider revamp be enabled?");
		spiderSlowAmount = Diversity.config.Bind<float>("Spider", "SpiderSlow", 0.8f, "How much slown should spiders be on hit?");
		crawlerRevamp = Diversity.config.Bind<bool>("Crawler", "CrawlerRevamp", true, "Should crawler revamp be enabled?");
		crawlerSlowAmount = Diversity.config.Bind<float>("Crawler", "CrawlerSlow", 0.9f, "How much slown should crawlers be on hit?");
		centipedeRevamp = Diversity.config.Bind<bool>("Centipede", "CentipedeRevamp", true, "Should centipede revamp be enabled?");
		clickAmount = Diversity.config.Bind<int>("Centipede", "ClickAmount", 30, "How many times should you have to click to remove the centipede from someone's head?");
		hurtChance = Diversity.config.Bind<int>("Centipede", "HurtChance", 10, "Chance of hurting the player when trying to free the centipede.");
		brakenRevamp = Diversity.config.Bind<bool>("Bracken", "BrakenRevamp", true, "Should Bracken revamp be enabled?");
		brakenFlashight = Diversity.config.Bind<bool>("Bracken", "Braken Flashlight", true, "Should Bracken dim flashlights?");
		brakenSpace = Diversity.config.Bind<bool>("Bracken", "BrakenPersonnalSpace", true, "Should the Bracken have his own personnal space?");
		brakenSnatchCompatibility = Diversity.config.Bind<bool>("Bracken", "Braken Snatch Compatibility", false, "Enables compatibility with snatching bracken mod. (RECOMMENDED TO DISABLE IT IN SOLO!)");
		brakenRange = Diversity.config.Bind<float>("Bracken", "BrakenRange", 15f, "From how far should the Bracken be able to turn off lights?");
		brakenAnger = Diversity.config.Bind<bool>("Bracken", "BrakenAnger", true, "Should Bracken get angered from the breaker box?");
		brakenAngerTime = Diversity.config.Bind<float>("Bracken", "BrakenAngerTime", 90f, "How long should the Bracken stay angered when fully angered?");
		flickerChance = Diversity.config.Bind<int>("Bracken", "FlickerChance", 100, "Chance on flickering and turning off lights.");
		breakerChance = Diversity.config.Bind<int>("Bracken", "BreakerChance", 75, "Chance for the Bracken to turn off the breaker box.");
		apparatusAnger = Diversity.config.Bind<bool>("Bracken", "ApparatusAnger", true, "Should taking the Apparatus anger the Bracken?");
		chaseTriggerer = Diversity.config.Bind<bool>("Bracken", "ChaseTriggerer", true, "Should the Bracken chase the one who angered him?");
		dressGirlRevamp = Diversity.config.Bind<bool>("Dress Girl", "DressGirlRevamp", true, "Should Dress girl revamp be enabled?");
		walkieTalkieFrequency = Diversity.config.Bind<float>("Dress Girl", "WalkieTalkieFrequency", 1f, "How frequent should the Dress girl haunt the walkie-talkie?");
		dressGirlIsolation = Diversity.config.Bind<bool>("Dress Girl", "DressGirlIsolation", true, "Should Dress girl be able to isolate you and give you hallucinations? (Requires DressGirlRevamp to be enabled.)");
		pufferRevamp = Diversity.config.Bind<bool>("Puffer", "Puffer Revamp", true, "Should the puffer revamp be enabled?");
		hydrogeneRevamp = Diversity.config.Bind<bool>("Hydregene", "Hydrogene Revamp", true, "Should the hydrogene revamp be enabled?");
		interactRange = Diversity.config.Bind<float>("Player", "InteractRange", 3f, "How far can players remove centipede from their head?");
		walker = Diversity.config.Bind<bool>("Walker", "Walker", true, "Should the Walker be enabled?");
		walkerContactAmount = Diversity.config.Bind<int>("Walker", "Walker Contact Amount", 3, "How many contact should the walker do before sending them to the stairs?");
		walkerLurkTimeMultiplier = Diversity.config.Bind<float>("Walker", "Walker Lurk Time Multiplier", 1f, "Multiplier of the time the walker lurks before chasing its target.");
		walkerChance = Diversity.config.Bind<int>("Walker", "Walker Spawn Weight", 10, "Spawn weight of the walker.");
		stairsLengthMultiplier = Diversity.config.Bind<float>("Walker", "Walker Stairs Length", 1f, "Multiplier of the stairs length.");
		watcher = Diversity.config.Bind<bool>("Watcher", "Watcher", true, "Should the Watcher be enabled?");
		watcherWeight = Diversity.config.Bind<int>("Watcher", "Watcher Weight", 30, "Spawn weight of the Watcher.");
		watcherSlamMultiplier = Diversity.config.Bind<float>("Watcher", "Watcher Slam Multiplier", 1f, "Slam multiplier for the Watcher. (Capped between 1 to 2)");
		speaker = Diversity.config.Bind<bool>("Speaker", "Voice lines", true, "Should the speaker voice lines be enabled?");
		posters = Diversity.config.Bind<bool>("Posters", "Posters", true, "Should the posters be enabled?");
		shipCutscene = Diversity.config.Bind<bool>("Cutscene", "Ship Cutscene", true, "Should the ship cutscene be enabled?");
		introCutscene = Diversity.config.Bind<bool>("Cutscene", "Mysterious Intro Cutscene", false, "Should it always play when you start the game?");
		menuMusic = Diversity.config.Bind<bool>("Menu", "Custom Menu Music", true, "Spooky menu music yes?");
	}
}
