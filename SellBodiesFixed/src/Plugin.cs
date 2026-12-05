using BepInEx;
using CleaningCompany.Misc;
using HarmonyLib;
using LethalLib.Modules;
using SellBodies.Compat;
using SellBodies.Monos;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SellBodies
{
    [BepInPlugin(GUID, NAME, VERSION)]
    [BepInDependency("evaisa.lethallib", "0.16.1")]
    [BepInDependency("com.rune580.LethalCompanyInputUtils")]
    public class Plugin : BaseUnityPlugin
    {
        readonly Harmony harmony = new Harmony(GUID);
        const string GUID = "Entity378.sellbodies";
        const string NAME = "Sell Bodies";
        const string VERSION = "81.0.1";

        static string bodiesRoot = "Assets/LethalCompany/SellBodies/Items/";
        static string mainRoot = "Assets/LethalCompany/SellBodies/";

        public Dictionary<string, Item> BodySpawns = new Dictionary<string, Item>();

        public List<string> VanillaBody = new List<string>()
        {
            "Flowerman",
            "Crawler",
            "Hoarding bug",
            "Centipede",
            "Bunker Spider",
            "Puffer",
            "Jester",
            "Blob",
            "Girl",
            "Spring",
            "Nutcracker",
            "Masked",
            "Butler",
            "MouthDog",
            "Earth Leviathan",
            "ForestGiant",
            "Baboon hawk",
            "RadMech",
            "Red Locust Bees",
            "Docile Locust Bees",
            "Manticoil",
            "Tulip Snake",
            "Clay Surgeon",
            "Bush Wolf",
            "Maneater",
            "GiantKiwi",
            "Stingray",
            "Cadaver Growths",
            "Cadaver Bloom",
            "Feiopar"
        };

        public List<string> BlackListed = new List<string>();

        AssetBundle bundle;

        public static Plugin instance;

        public static PluginConfig cfg { get; private set; }

        public static GameObject ConfettiPrefab;

        public Item Gameboy;
        public Item[] GameboyCartridges;
        public static GameBoyInput InputActionsInstance;

        void Awake()
        {
            instance = this;
            InputActionsInstance = new GameBoyInput();

            cfg = new PluginConfig(Config);
            cfg.InitBindings();

            // v81 fork: the original scanned every method of every type here for [RuntimeInitializeOnLoadMethod] and ran
            // them (older NetcodePatcher versions registered RPCs that way). NetcodePatcher 4.5 registers RPCs in each
            // NetworkBehaviour's __initializeRpcs; the only such method it still emits,
            // NetworkVariableSerializationHelper.InitializeSerialization, is empty (Sell Bodies has no NetworkVariables).
            // So the scan did nothing but cost startup time: removed.

            // The fork ships the bundle LZ4-compressed (the original's was LZMA, which Unity has to unpack whole into
            // memory before reading anything), so it stays open cheaply: the Gameboy cartridges' videos and the sounds
            // are streamed from it later, and RegisterBody (public) can load more bodies from it.
            string assetDir = Path.Combine(Path.GetDirectoryName(typeof(Plugin).Assembly.Location), "sellbodies");
            bundle = AssetBundle.LoadFromFile(assetDir);
            if (bundle == null)
            {
                Logger.LogError($"Could not load the asset bundle at {assetDir}; Sell Bodies is off.");
                return;
            }

            ConfettiPrefab = bundle.LoadAsset<GameObject>(mainRoot + "KillEffects/ConfettiParticle.prefab");
            AudioClip Cheer = bundle.LoadAsset<AudioClip>(mainRoot + "KillEffects/Cheer.ogg");
            AudioClip Yippee = bundle.LoadAsset<AudioClip>(mainRoot + "KillEffects/Yippee.ogg");

            if (cfg.YIPPEE)
            {
                ConfettiPrefab.AddComponent<AudioSource>().clip = Yippee;
            }
            else
            {
                ConfettiPrefab.AddComponent<AudioSource>().clip = Cheer;
            }
            ConfettiPrefab.GetComponent<AudioSource>().playOnAwake = true;


            Gameboy = bundle.LoadAsset<Item>(mainRoot + "Gameboy/Gameboy.asset");
            Utilities.FixMixerGroups(Gameboy.spawnPrefab);
            NetworkPrefabs.RegisterNetworkPrefab(Gameboy.spawnPrefab);
            Items.RegisterShopItem(Gameboy, 20);

            GameboyCartridges = new Item[]
            {
                bundle.LoadAsset<Item>(mainRoot + "Gameboy/CartridgeRITN/CartridgeRITN.asset"),
                bundle.LoadAsset<Item>(mainRoot + "Gameboy/CartridgeRDA/CartridgeRDA.asset"),
                bundle.LoadAsset<Item>(mainRoot + "Gameboy/CartridgeURL/CartridgeURL.asset")
            };

            RemoveClearCoat(Gameboy.spawnPrefab);
            foreach (Item cartridge in GameboyCartridges)
            {
                RemoveClearCoat(cartridge.spawnPrefab);
                Utilities.FixMixerGroups(cartridge.spawnPrefab);
                NetworkPrefabs.RegisterNetworkPrefab(cartridge.spawnPrefab);
                Items.RegisterItem(cartridge);
            }

            ApplyConfig();
            RegisterDefaultBodies();
            LethalConfigSupport.TryRegister(Config, Logger);

            harmony.PatchAll();
            Logger.LogInfo($"Sell Bodies is patched! {BodySpawns.Count} enemies drop a body.");
        }

        // The Gameboy (Strange Device) and its cartridges are the only HDRP/Lit materials in the bundle with clear coat
        // (_CoatMask 0.55-0.7; the glass screen is transparent, smoothness 0.95). With one of them in the ship, both
        // players saw large flat black planes over the screen near scrap (2026-12-04, friends pack; hiding the
        // Strange Device's renderers cleared it). Clear coat adds a second reflection layer to HDRP's screen-space
        // passes; turning it off removes that layer and leaves the rest of the material as it was.
        void RemoveClearCoat(GameObject prefab)
        {
            if (prefab == null) return;
            var done = new HashSet<Material>();
            foreach (Renderer r in prefab.GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material m in r.sharedMaterials)
                {
                    if (m == null || !done.Add(m)) continue;
                    bool coat = m.IsKeywordEnabled("_MATERIAL_FEATURE_CLEAR_COAT") || (m.HasProperty("_CoatMask") && m.GetFloat("_CoatMask") > 0f);
                    if (!coat) continue;
                    if (m.HasProperty("_CoatMask")) m.SetFloat("_CoatMask", 0f);
                    m.DisableKeyword("_MATERIAL_FEATURE_CLEAR_COAT");
                    Logger.LogDebug($"Clear coat turned off on {m.name} ({prefab.name})");
                }
            }
        }

        void ApplyConfig()
        {
            BlackListed.Clear();
            string[] blackList = cfg.BLACKLISTED.Split(',');

            foreach (string enemy in blackList)
            {
                string trimmed = enemy.Trim();
                if (trimmed.Length > 0)
                {
                    BlackListed.Add(trimmed);
                }
            }
        }

        void RegisterDefaultBodies()
        {
            RegisterBody("Hoarding bug", bodiesRoot + "HoarderingBugBody.asset", cfg.HOARDER_MIN, cfg.HOARDER_MAX, cfg.HOARDER_WEIGHT, cfg.HOARDER_TWOHANDED, cfg.HOARDER);
            RegisterBody("Bunker Spider", bodiesRoot + "BunkerSpiderBody.asset", cfg.SPIDER_MIN, cfg.SPIDER_MAX, cfg.SPIDER_WEIGHT, cfg.SPIDER_TWOHANDED, cfg.SPIDER);
            RegisterBody("Crawler", bodiesRoot + "CrawlerBody.asset", cfg.THUMPER_MIN, cfg.THUMPER_MAX, cfg.THUMPER_WEIGHT, cfg.THUMPER_TWOHANDED, cfg.THUMPER);
            RegisterBody("Centipede", bodiesRoot + "CentipedeBody.asset", cfg.CENTIPEDE_MIN, cfg.CENTIPEDE_MAX, cfg.CENTIPEDE_WEIGHT, cfg.CENTIPEDE_TWOHANDED, cfg.CENTIPEDE);
            RegisterBody("Nutcracker", bodiesRoot + "NutcrackerBody.asset", cfg.NUTCRACKER_MIN, cfg.NUTCRACKER_MAX, cfg.NUTCRACKER_WEIGHT, cfg.NUTCRACKER_TWOHANDED, cfg.NUTCRACKER);
            RegisterBody("Flowerman", bodiesRoot + "FlowerManBody.asset", cfg.BRACKEN_MIN, cfg.BRACKEN_MAX, cfg.BRACKEN_WEIGHT, cfg.BRACKEN_TWOHANDED, cfg.BRACKEN);
            RegisterBody("Baboon hawk", bodiesRoot + "BaboonHawkBody.asset", cfg.BABOON_MIN, cfg.BABOON_MAX, cfg.BABOON_WEIGHT, cfg.BABOON_TWOHANDED, cfg.BABOON);
            RegisterBody("MouthDog", bodiesRoot + "MouthDogBody.asset", cfg.MOUTHDOG_MIN, cfg.MOUTHDOG_MAX, cfg.MOUTHDOG_WEIGHT, cfg.MOUTHDOG_TWOHANDED, cfg.MOUTHDOG);
            RegisterBody("Spring", bodiesRoot + "SpringBody.asset", cfg.COILHEAD_MIN, cfg.COILHEAD_MAX, cfg.COILHEAD_WEIGHT, cfg.COILHEAD_TWOHANDED, cfg.COILHEAD);
            RegisterBody("Girl", bodiesRoot + "GirlBody.asset", cfg.GHOSTGIRL_MIN, cfg.GHOSTGIRL_MAX, cfg.GHOSTGIRL_WEIGHT, cfg.GHOSTGIRL_TWOHANDED, cfg.GHOSTGIRL);
            RegisterBody("ForestGiant", bodiesRoot + "ForestGiantBody.asset", cfg.FORESTKEEPER_MIN, cfg.FORESTKEEPER_MAX, cfg.FORESTKEEPER_WEIGHT, cfg.FORESTKEEPER_TWOHANDED, cfg.FORESTKEEPER);
            RegisterBody("Jester", bodiesRoot + "JesterBody.asset", cfg.JESTER_MIN, cfg.JESTER_MAX, cfg.JESTER_WEIGHT, cfg.JESTER_TWOHANDED, cfg.JESTER);
            RegisterBody("Blob", bodiesRoot + "BlobBody.asset", cfg.HYGRODORE_MIN, cfg.HYGRODORE_MAX, cfg.HYGRODORE_WEIGHT, cfg.HYGRODORE_TWOHANDED, cfg.HYGRODORE);
            RegisterBody("Puffer", bodiesRoot + "PufferBody.asset", cfg.SPORELIZARD_MIN, cfg.SPORELIZARD_MAX, cfg.SPORELIZARD_WEIGHT, cfg.SPORELIZARD_TWOHANDED, cfg.SPORELIZARD);
            RegisterBody("Manticoil", bodiesRoot + "ManticoilBody.asset", cfg.MANTICOIL_MIN, cfg.MANTICOIL_MAX, cfg.MANTICOIL_WEIGHT, cfg.MANTICOIL_TWOHANDED, cfg.MANTICOIL);
            RegisterBody("RadMech", bodiesRoot + "RadMechBody.asset", cfg.RADMECH_MIN, cfg.RADMECH_MAX, cfg.RADMECH_WEIGHT, cfg.RADMECH_TWOHANDED, cfg.RADMECH);
            RegisterBody("Tulip Snake", bodiesRoot + "TulipSnakeBody.asset", cfg.TULIPSNAKE_MIN, cfg.TULIPSNAKE_MAX, cfg.TULIPSNAKE_WEIGHT, cfg.TULIPSNAKE_TWOHANDED, cfg.TULIPSNAKE);
            RegisterBody("Clay Surgeon", bodiesRoot + "ClaySurgeonBody.asset", cfg.CLAYSURGEON_MIN, cfg.CLAYSURGEON_MAX, cfg.CLAYSURGEON_WEIGHT, cfg.CLAYSURGEON_TWOHANDED, cfg.CLAYSURGEON);
            RegisterBody("Bush Wolf", bodiesRoot + "BushWolfBody.asset", cfg.BUSHWOLF_MIN, cfg.BUSHWOLF_MAX, cfg.BUSHWOLF_WEIGHT, cfg.BUSHWOLF_TWOHANDED, cfg.BUSHWOLF);
            RegisterBody("Maneater", bodiesRoot + "CaveDwellerBody.asset", cfg.MANEATER_MIN, cfg.MANEATER_MAX, cfg.MANEATER_WEIGHT, cfg.MANEATER_TWOHANDED, cfg.MANEATER);
            RegisterBody("Stingray", bodiesRoot + "StingrayBody.asset", cfg.STINGRAY_MIN, cfg.STINGRAY_MAX, cfg.STINGRAY_WEIGHT, cfg.STINGRAY_TWOHANDED, cfg.STINGRAY);
            RegisterBody("Cadaver Bloom", bodiesRoot + "CadaverBody.asset", cfg.CADAVER_MIN, cfg.CADAVER_MAX, cfg.CADAVER_WEIGHT, cfg.CADAVER_TWOHANDED, cfg.CADAVER);
            RegisterBody("Feiopar", bodiesRoot + "PumaBody.asset", cfg.PUMA_MIN, cfg.PUMA_MAX, cfg.PUMA_WEIGHT, cfg.PUMA_TWOHANDED, cfg.PUMA);
            RegisterBody("ModdedEnemyPowerLevel1", bodiesRoot + "ModdedEnemyPowerLevel1Body.asset", cfg.MODDEDENEMYPOWERLEVEL1_MIN, cfg.MODDEDENEMYPOWERLEVEL1_MAX, cfg.MODDEDENEMYPOWERLEVEL1_WEIGHT, cfg.MODDEDENEMYPOWERLEVEL1_TWOHANDED, cfg.MODDEDENEMY);
            RegisterBody("ModdedEnemyPowerLevel2", bodiesRoot + "ModdedEnemyPowerLevel2Body.asset", cfg.MODDEDENEMYPOWERLEVEL2_MIN, cfg.MODDEDENEMYPOWERLEVEL2_MAX, cfg.MODDEDENEMYPOWERLEVEL2_WEIGHT, cfg.MODDEDENEMYPOWERLEVEL2_TWOHANDED, cfg.MODDEDENEMY);
            RegisterBody("ModdedEnemyPowerLevel3", bodiesRoot + "ModdedEnemyPowerLevel3Body.asset", cfg.MODDEDENEMYPOWERLEVEL3_MIN, cfg.MODDEDENEMYPOWERLEVEL3_MAX, cfg.MODDEDENEMYPOWERLEVEL3_WEIGHT, cfg.MODDEDENEMYPOWERLEVEL3_TWOHANDED, cfg.MODDEDENEMY);
        }

        public void RegisterBody(string enemyName, string assetPath, int minValue, int maxValue, float weight, bool twoHanded, bool enabled = true)
        {
            if (string.IsNullOrWhiteSpace(enemyName) || string.IsNullOrWhiteSpace(assetPath))
            {
                Logger.LogWarning("Invalid body definition provided. Skipping.");
                return;
            }

            Item body = bundle != null ? bundle.LoadAsset<Item>(assetPath) : null;
            if (bundle == null || body == null)
            {
                Logger.LogWarning($"Could not load body asset at path: {assetPath}");
                return;
            }

            Utilities.FixMixerGroups(body.spawnPrefab);
            body.spawnPrefab.AddComponent<BodySyncer>();

            body.twoHanded = twoHanded;
            body.maxValue = maxValue;
            body.minValue = minValue;
            body.weight = weight;

            NetworkPrefabs.RegisterNetworkPrefab(body.spawnPrefab);
            Items.RegisterItem(body);

            // The original logged one line per body here (26 at every start); the fork logs one summary in Awake
            if (enabled && !BlackListed.Contains(enemyName))
            {
                BodySpawns[enemyName] = body;
            }
            else
            {
                Logger.LogDebug($"Disregarding {body.itemName} - disabled in config");
            }
        }
    }
}