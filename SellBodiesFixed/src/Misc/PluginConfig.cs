using BepInEx.Configuration;

namespace CleaningCompany.Misc
{
    public class PluginConfig
    {
        readonly ConfigFile configFile;

        // active bodies
        public bool SPIDER { get; set; }
        public bool THUMPER { get; set; }
        public bool NUTCRACKER { get; set; }
        public bool CENTIPEDE { get; set; }
        public bool HOARDER { get; set; }
        public bool BRACKEN { get; set; }
        public bool MOUTHDOG { get; set; }
        public bool BABOON { get; set; }
        public bool COILHEAD { get; set; }
        public bool GHOSTGIRL { get; set; }
        public bool FORESTKEEPER { get; set; }
        public bool JESTER { get; set; }
        public bool HYGRODORE { get; set; }
        public bool SPORELIZARD { get; set; }
        public bool MANTICOIL { get; set; }
        public bool RADMECH { get; set; }
        public bool TULIPSNAKE { get; set; }
        public bool CLAYSURGEON { get; set; }
        public bool BUSHWOLF { get; set; }
        public bool MANEATER { get; set; }
        public bool STINGRAY { get; set; }
        public bool CADAVER { get; set; }
        public bool PUMA { get; set; }
        public bool MASKED { get; set; }
        public bool MODDEDENEMY { get; set; }

        // two-handed bodies
        public bool SPIDER_TWOHANDED { get; set; }
        public bool THUMPER_TWOHANDED { get; set; }
        public bool NUTCRACKER_TWOHANDED { get; set; }
        public bool CENTIPEDE_TWOHANDED { get; set; }
        public bool HOARDER_TWOHANDED { get; set; }
        public bool BRACKEN_TWOHANDED { get; set; }
        public bool MOUTHDOG_TWOHANDED { get; set; }
        public bool BABOON_TWOHANDED { get; set; }
        public bool COILHEAD_TWOHANDED { get; set; }
        public bool GHOSTGIRL_TWOHANDED { get; set; }
        public bool FORESTKEEPER_TWOHANDED { get; set; }
        public bool JESTER_TWOHANDED { get; set; }
        public bool HYGRODORE_TWOHANDED { get; set; }
        public bool SPORELIZARD_TWOHANDED { get; set; }
        public bool MANTICOIL_TWOHANDED { get; set; }
        public bool RADMECH_TWOHANDED { get; set; }
        public bool TULIPSNAKE_TWOHANDED { get; set; }
        public bool CLAYSURGEON_TWOHANDED { get; set; }
        public bool BUSHWOLF_TWOHANDED { get; set; }
        public bool MANEATER_TWOHANDED { get; set; }
        public bool STINGRAY_TWOHANDED { get; set; }
        public bool CADAVER_TWOHANDED { get; set; }
        public bool PUMA_TWOHANDED { get; set; }
        public bool MODDEDENEMYPOWERLEVEL1_TWOHANDED { get; set; }
        public bool MODDEDENEMYPOWERLEVEL2_TWOHANDED { get; set; }
        public bool MODDEDENEMYPOWERLEVEL3_TWOHANDED { get; set; }

        // bodyspawn min values
        public int SPIDER_MIN { get; set; }
        public int THUMPER_MIN { get; set; }
        public int NUTCRACKER_MIN { get; set; }
        public int CENTIPEDE_MIN { get; set; }
        public int HOARDER_MIN { get; set; }
        public int BRACKEN_MIN { get; set; }
        public int MOUTHDOG_MIN { get; set; }
        public int BABOON_MIN { get; set; }
        public int COILHEAD_MIN { get; set; }
        public int GHOSTGIRL_MIN { get; set; }
        public int FORESTKEEPER_MIN { get; set; }
        public int JESTER_MIN { get; set; }
        public int HYGRODORE_MIN { get; set; }
        public int SPORELIZARD_MIN { get; set; }
        public int MANTICOIL_MIN { get; set; }
        public int RADMECH_MIN { get; set; }
        public int TULIPSNAKE_MIN { get; set; }
        public int CLAYSURGEON_MIN { get; set; }
        public int BUSHWOLF_MIN { get; set; }
        public int MANEATER_MIN { get; set; }
        public int STINGRAY_MIN { get; set; }
        public int CADAVER_MIN { get; set; }
        public int PUMA_MIN { get; set; }
        public int MODDEDENEMYPOWERLEVEL1_MIN { get; set; }
        public int MODDEDENEMYPOWERLEVEL2_MIN { get; set; }
        public int MODDEDENEMYPOWERLEVEL3_MIN { get; set; }

        // bodyspawn max values
        public int NUTCRACKER_MAX { get; set; }
        public int SPIDER_MAX { get; set; }
        public int THUMPER_MAX { get; set; }
        public int CENTIPEDE_MAX { get; set; }
        public int HOARDER_MAX { get; set; }
        public int BRACKEN_MAX { get; set; }
        public int MOUTHDOG_MAX { get; set; }
        public int BABOON_MAX { get; set; }
        public int COILHEAD_MAX { get; set; }
        public int GHOSTGIRL_MAX { get; set; }
        public int FORESTKEEPER_MAX { get; set; }
        public int JESTER_MAX { get; set; }
        public int HYGRODORE_MAX { get; set; }
        public int SPORELIZARD_MAX { get; set; }
        public int MANTICOIL_MAX { get; set; }
        public int RADMECH_MAX { get; set; }
        public int TULIPSNAKE_MAX { get; set; }
        public int CLAYSURGEON_MAX { get; set; }
        public int BUSHWOLF_MAX { get; set; }
        public int MANEATER_MAX { get; set; }
        public int STINGRAY_MAX { get; set; }
        public int CADAVER_MAX { get; set; }
        public int PUMA_MAX { get; set; }
        public int MODDEDENEMYPOWERLEVEL1_MAX { get; set; }
        public int MODDEDENEMYPOWERLEVEL2_MAX { get; set; }
        public int MODDEDENEMYPOWERLEVEL3_MAX { get; set; }

        // bodystpawn weights
        public float NUTCRACKER_WEIGHT { get; set; }
        public float SPIDER_WEIGHT { get; set; }
        public float THUMPER_WEIGHT { get; set; }
        public float CENTIPEDE_WEIGHT { get; set; }
        public float HOARDER_WEIGHT { get; set; }
        public float BRACKEN_WEIGHT { get; set; }
        public float MOUTHDOG_WEIGHT { get; set; }
        public float BABOON_WEIGHT { get; set; }
        public float COILHEAD_WEIGHT { get; set; }
        public float GHOSTGIRL_WEIGHT { get; set; }
        public float FORESTKEEPER_WEIGHT { get; set; }
        public float JESTER_WEIGHT { get; set; }
        public float HYGRODORE_WEIGHT { get; set; }
        public float SPORELIZARD_WEIGHT { get; set; }
        public float MANTICOIL_WEIGHT { get; set; }
        public float RADMECH_WEIGHT { get; set; }
        public float TULIPSNAKE_WEIGHT { get; set; }
        public float CLAYSURGEON_WEIGHT { get; set; }
        public float BUSHWOLF_WEIGHT { get; set; }
        public float MANEATER_WEIGHT { get; set; }
        public float STINGRAY_WEIGHT { get; set; }
        public float CADAVER_WEIGHT { get; set; }
        public float PUMA_WEIGHT { get; set; }
        public float MODDEDENEMYPOWERLEVEL1_WEIGHT { get; set; }
        public float MODDEDENEMYPOWERLEVEL2_WEIGHT { get; set; }
        public float MODDEDENEMYPOWERLEVEL3_WEIGHT { get; set; }

        // body value multiplier
        public bool MULTIPLIER { get; set; }
        public float MULTIPLIER_VALUE { get; set; } 
        public bool ENEMY_MULTIPLIER { get; set; }
        public bool VANILLA_MULTIPLIER { get; set; }

        // confetti
        public bool CONFETTI { get; set; }
        public bool YIPPEE { get; set; }

        // Misc
        public float BODY_SPAWN_DELAY { get; set; }

        // blacklist
        public string BLACKLISTED { get; set; }

        // v81 fork: a way to turn the Gameboy Easter egg off (on by default; the user's call, 2026-12-05)
        public bool EASTER_EGG { get; set; }

        public PluginConfig(ConfigFile cfg)
        {
            configFile = cfg;
        }

        private T ConfigEntry<T>(string section, string key, T defaultVal, string description)
        {
            return configFile.Bind(section, key, defaultVal, description).Value;
        }

        public void InitBindings()
        {
            CENTIPEDE_MAX = ConfigEntry("Body Values", "Max price of Centipede Bodies", 70, "");
            CENTIPEDE_MIN = ConfigEntry("Body Values", "Min price of Centipede Bodies", 45, "");
            HOARDER_MAX = ConfigEntry("Body Values", "Max price of Hoarding Bug Bodies", 90, "");
            HOARDER_MIN = ConfigEntry("Body Values", "Min price of Hoarding Bug Bodies", 55, "");
            SPIDER_MAX = ConfigEntry("Body Values", "Max price of Spider Bodies", 110, "");
            SPIDER_MIN = ConfigEntry("Body Values", "Min price of Spider Bodies", 70, "");
            THUMPER_MAX = ConfigEntry("Body Values", "Max price of Thumper Bodies", 160, "");
            THUMPER_MIN = ConfigEntry("Body Values", "Min price of Thumper Bodies", 120, "");
            NUTCRACKER_MAX = ConfigEntry("Body Values", "Max price of Nutcracker Bodies", 150, "");
            NUTCRACKER_MIN = ConfigEntry("Body Values", "Min price of Nutcracker Bodies", 125, "");
            BRACKEN_MAX = ConfigEntry("Body Values", "Max price of Bracken Bodies", 140, "");
            BRACKEN_MIN = ConfigEntry("Body Values", "Min price of Bracken Bodies", 100, "");
            BABOON_MAX = ConfigEntry("Body Values", "Max price of Baboon Hawk Bodies", 155, "");
            BABOON_MIN = ConfigEntry("Body Values", "Min price of Baboon Hawk Bodies", 105, "");
            MOUTHDOG_MAX = ConfigEntry("Body Values", "Max price of Eyeless Dog Bodies", 200, "");
            MOUTHDOG_MIN = ConfigEntry("Body Values", "Min price of Eyeless Dog Bodies", 175, "");
            COILHEAD_MAX = ConfigEntry("Body Values", "Max price of Coil-Head Bodies", 195, "");
            COILHEAD_MIN = ConfigEntry("Body Values", "Min price of Coil-Head Bodies", 145, "");
            GHOSTGIRL_MAX = ConfigEntry("Body Values", "Max price of Ghost Girl Bodies", 250, "");
            GHOSTGIRL_MIN = ConfigEntry("Body Values", "Min price of Ghost Girl Bodies", 200, "");
            FORESTKEEPER_MAX = ConfigEntry("Body Values", "Max price of Forest Keeper Bodies", 275, "");
            FORESTKEEPER_MIN = ConfigEntry("Body Values", "Min price of Forest Keeper Bodies", 225, "");
            JESTER_MAX = ConfigEntry("Body Values", "Max price of Jester Bodies", 245, "");
            JESTER_MIN = ConfigEntry("Body Values", "Min price of Jester Bodies", 215, "");
            HYGRODORE_MAX = ConfigEntry("Body Values", "Max price of Hygrodere Bodies", 120, "");
            HYGRODORE_MIN = ConfigEntry("Body Values", "Min price of Hygrodere Bodies", 75, "");
            SPORELIZARD_MAX = ConfigEntry("Body Values", "Max price of Spore Lizard Bodies", 105, "");
            SPORELIZARD_MIN = ConfigEntry("Body Values", "Min price of Spore Lizard Bodies", 85, "");
            MANTICOIL_MAX = ConfigEntry("Body Values", "Max price of Manticoil Bodies", 15, "");
            MANTICOIL_MIN = ConfigEntry("Body Values", "Min price of Manticoil Bodies", 10, "");
            RADMECH_MAX = ConfigEntry("Body Values", "Max price of Old Bird Bodies", 300, "");
            RADMECH_MIN = ConfigEntry("Body Values", "Min price of Old Bird Bodies", 250, "");
            TULIPSNAKE_MAX = ConfigEntry("Body Values", "Max price of Tulip Snake Bodies", 40, "");
            TULIPSNAKE_MIN = ConfigEntry("Body Values", "Min price of Tulip Snake Bodies", 25, "");
            CLAYSURGEON_MAX = ConfigEntry("Body Values", "Max price of Barber Bodies", 200, "");
            CLAYSURGEON_MIN = ConfigEntry("Body Values", "Min price of Barber Bodies",150, "");
            BUSHWOLF_MAX = ConfigEntry("Body Values", "Max price of Kidnapper Fox Bodies", 150, "");
            BUSHWOLF_MIN = ConfigEntry("Body Values", "Min price of Kidnapper Fox Bodies", 125, "");
            MANEATER_MAX = ConfigEntry("Body Values", "Max price of Maneater Bodies", 145, "");
            MANEATER_MIN = ConfigEntry("Body Values", "Min price of Maneater Bodies", 120, "");
            STINGRAY_MAX = ConfigEntry("Body Values", "Max price of Backwater Gunkfish Bodies", 60, "");
            STINGRAY_MIN = ConfigEntry("Body Values", "Min price of Backwater Gunkfish Bodies", 45, "");
            CADAVER_MAX = ConfigEntry("Body Values", "Max price of Cadaver Bloom Bodies", 130, "");
            CADAVER_MIN = ConfigEntry("Body Values", "Min price of Cadaver Bloom Bodies", 115, "");
            PUMA_MAX = ConfigEntry("Body Values", "Max price of Feiopar Bodies", 160, "");
            PUMA_MIN = ConfigEntry("Body Values", "Min price of Feiopar Bodies", 145, "");
            MODDEDENEMYPOWERLEVEL1_MAX = ConfigEntry("Body Values", "Max price of Modded Enemy Bodies With 1 Or Less PowerLevel", 100, "");
            MODDEDENEMYPOWERLEVEL1_MIN = ConfigEntry("Body Values", "Min price of Modded Enemy Bodies With 1 Or Less PowerLevel", 75, "");
            MODDEDENEMYPOWERLEVEL2_MAX = ConfigEntry("Body Values", "Max price of Modded Enemy Bodies With 2 PowerLevel", 150, "");
            MODDEDENEMYPOWERLEVEL2_MIN = ConfigEntry("Body Values", "Min price of Modded Enemy Bodies With 2 PowerLevel", 125, "");
            MODDEDENEMYPOWERLEVEL3_MAX = ConfigEntry("Body Values", "Max price of Modded Enemy Bodies With 3 Or Higher PowerLevel", 200, "");
            MODDEDENEMYPOWERLEVEL3_MIN = ConfigEntry("Body Values", "Min price of Modded Enemy Bodies With 3 Or Higher PowerLevel", 175, "");

            CENTIPEDE = ConfigEntry("Body Enabler", "Enable selling of Centipede Bodies", true, "");
            HOARDER = ConfigEntry("Body Enabler", "Enable selling of Hoarder Bodies", true, "");
            SPIDER = ConfigEntry("Body Enabler", "Enable selling of Spider Bodies", true, "");
            THUMPER = ConfigEntry("Body Enabler", "Enable selling of Thumper Bodies", true, "");
            NUTCRACKER = ConfigEntry("Body Enabler", "Enable selling of Nutcracker Bodies", true, "");
            MOUTHDOG = ConfigEntry("Body Enabler", "Enable selling of Eyeless Dog Bodies", true, "");
            BABOON = ConfigEntry("Body Enabler", "Enable selling of Baboon Hawk Bodies", true, "");
            BRACKEN = ConfigEntry("Body Enabler", "Enable selling of Bracken Bodies", true, "");
            COILHEAD = ConfigEntry("Body Enabler", "Enable selling of Coil-Head Bodies", true, "");
            GHOSTGIRL = ConfigEntry("Body Enabler", "Enable selling of Ghost Girl Bodies", true, "");
            FORESTKEEPER = ConfigEntry("Body Enabler", "Enable selling Forest Keeper Bodies", true, "");
            JESTER = ConfigEntry("Body Enabler", "Enable selling of Jester Bodies", true, "");
            HYGRODORE = ConfigEntry("Body Enabler", "Enable selling of Hygrodere Bodies", true, "");
            SPORELIZARD = ConfigEntry("Body Enabler", "Enable selling of Spore Lizard Bodies", true, "");
            MANTICOIL = ConfigEntry("Body Enabler", "Enable selling of Manticoil Bodies", true, "");
            RADMECH = ConfigEntry("Body Enabler", "Enable selling of Old Bird Bodies", true, "");
            TULIPSNAKE = ConfigEntry("Body Enabler", "Enable selling of Tulip Snake Bodies", true, "");
            CLAYSURGEON = ConfigEntry("Body Enabler", "Enable selling of Barber Bodies", true, "");
            BUSHWOLF = ConfigEntry("Body Enabler", "Enable selling of Kidnapper Fox Bodies", true, "");
            MANEATER = ConfigEntry("Body Enabler", "Enable selling of Maneater Bodies", true, "");
            STINGRAY = ConfigEntry("Body Enabler", "Enable selling of Backwater Gunkfish Bodies", true, "");
            CADAVER = ConfigEntry("Body Enabler", "Enable selling of Cadaver Bloom Bodies", true, "");
            PUMA = ConfigEntry("Body Enabler", "Enable selling of Feiopar Bodies", true, "");
            MASKED = ConfigEntry("Body Enabler", "Enable selling of Masked Masks", true, "");
            MODDEDENEMY = ConfigEntry("Body Enabler", "Enable selling of Modded Enemy Bodies", true, "");

            CENTIPEDE_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Centipede Bodies", false, "");
            HOARDER_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Hoarder Bodies", true, "");
            SPIDER_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Spider Bodies", true, "");
            THUMPER_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Thumper Bodies", true, "");
            NUTCRACKER_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Nutcracker Bodies", true, "");
            MOUTHDOG_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Eyeless Dog Bodies", true, "");
            BABOON_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Baboon Hawk Bodies", true, "");
            BRACKEN_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Bracken Bodies", true, "");
            COILHEAD_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Coil-Head Bodies", true, "");
            GHOSTGIRL_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Ghost Girl Bodies", false, "");
            FORESTKEEPER_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Forest Keeper Bodies", false, "");
            JESTER_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Jester Bodies", true, "");
            HYGRODORE_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Hygrodere Bodies", true, "");
            SPORELIZARD_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Spore Lizard Bodies", true, "");
            MANTICOIL_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Manticoil Bodies", false, "");
            RADMECH_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Old Bird Bodies", false, "");
            TULIPSNAKE_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Tulip Snake Bodies", false, "");
            CLAYSURGEON_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Barber Bodies", true, "");
            BUSHWOLF_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Kidnapper Fox Bodies", false, "");
            MANEATER_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Maneater Bodies", false, "");
            STINGRAY_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Backwater Gunkfish Bodies", false, "");
            CADAVER_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Cadaver Bloom Bodies", false, "");
            PUMA_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Feiopar Bodies", true, "");
            MODDEDENEMYPOWERLEVEL1_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Modded Enemy Bodies With 1 Or Less PowerLevel", false, "");
            MODDEDENEMYPOWERLEVEL2_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Modded Enemy Bodies With 2 PowerLevel", false, "");
            MODDEDENEMYPOWERLEVEL3_TWOHANDED = ConfigEntry("Body Two-Handed", "Enable Two-Handed Modded Enemy Bodies With 3 Or Higher PowerLevel", false, "");

            CENTIPEDE_WEIGHT = ConfigEntry("Body Weights", "Weight of Centipede Bodies", 1.33f, "");
            HOARDER_WEIGHT = ConfigEntry("Body Weights", "Weight of Hoarding Bug Bodies", 1.48f, "");
            SPIDER_WEIGHT = ConfigEntry("Body Weights", "Weight of Spider Bodies", 1.66f, "");
            THUMPER_WEIGHT = ConfigEntry("Body Weights", "Weight of Thumper Bodies", 1.81f, "");
            NUTCRACKER_WEIGHT = ConfigEntry("Body Weights", "Weight of Nutcracker Bodies", 1.86f, "");
            MOUTHDOG_WEIGHT = ConfigEntry("Body Weights", "Weight of Eyeless Dog Bodies", 2.24f, "");
            BABOON_WEIGHT = ConfigEntry("Body Weights", "Weight of Baboon Hawk Bodies", 2f, "");
            BRACKEN_WEIGHT = ConfigEntry("Body Weights", "Weight of Bracken Bodies", 1.76f, "");
            COILHEAD_WEIGHT = ConfigEntry("Body Weights", "Weight of Coil-Head Bodies", 1.95f, "");
            GHOSTGIRL_WEIGHT = ConfigEntry("Body Weights", "Weight of Ghost Girl Bodies", 1.07f, "");
            FORESTKEEPER_WEIGHT = ConfigEntry("Body Weights", "Weight of Forest Keeper Bodies", 1.86f, "");
            JESTER_WEIGHT = ConfigEntry("Body Weights", "Weight of Jester Bodies", 1.95f, "");
            HYGRODORE_WEIGHT = ConfigEntry("Body Weights", "Weight of Hygrodere Bodies", 1.52f, "");
            SPORELIZARD_WEIGHT = ConfigEntry("Body Weights", "Weight of Spore Lizard Bodies", 1.71f, "");
            MANTICOIL_WEIGHT = ConfigEntry("Body Weights", "Weight of Manticoil Bodies", 1.11f, "");
            RADMECH_WEIGHT = ConfigEntry("Body Weights", "Weight of Old Bird Bodies", 1.62f, "");
            TULIPSNAKE_WEIGHT = ConfigEntry("Body Weights", "Weight of Tulip Snake Bodies", 1.07f, "");
            CLAYSURGEON_WEIGHT = ConfigEntry("Body Weights", "Weight of Barber Bodies", 1.76f, "");
            BUSHWOLF_WEIGHT = ConfigEntry("Body Weights", "Weight of Kidnapper Fox Bodies", 1.33f, "");
            MANEATER_WEIGHT = ConfigEntry("Body Weights", "Weight of Maneater Bodies", 1.33f, "");
            STINGRAY_WEIGHT = ConfigEntry("Body Weights", "Weight of Backwater Gunkfish Bodies", 1.33f, "");
            CADAVER_WEIGHT = ConfigEntry("Body Weights", "Weight of Cadaver Bloom Bodies", 1.25f, "");
            PUMA_WEIGHT = ConfigEntry("Body Weights", "Weight of Feiopar Bodies", 1.45f, "");
            MODDEDENEMYPOWERLEVEL1_WEIGHT = ConfigEntry("Body Weights", "Weight of Modded Enemy Bodies With 1 Or Less PowerLevel", 1.33f, "");
            MODDEDENEMYPOWERLEVEL2_WEIGHT = ConfigEntry("Body Weights", "Weight of Modded Enemy Bodies With 2 PowerLevel", 1.52f, "");
            MODDEDENEMYPOWERLEVEL3_WEIGHT = ConfigEntry("Body Weights", "Weight of Modded Enemy Bodies With 3 Or Higher PowerLevel", 1.86f, "");

            MULTIPLIER = ConfigEntry("Multiplier Options", "Enable Multiplier", true, "");
            MULTIPLIER_VALUE = ConfigEntry("Multiplier Options", "Multiplier Value", 1f, "");
            ENEMY_MULTIPLIER = ConfigEntry("Multiplier Options", "Enemy Multiplier", true, "Applies a multiplier based on how many enemies can spawn on the moon (power level)");
            VANILLA_MULTIPLIER = ConfigEntry("Multiplier Options", "Vanilla Multiplier", true, "Applies a multiplier based on the vanilla multiplier (used by other mods)");

            CONFETTI = ConfigEntry("Confetti Options", "Enable Confetti", false, "");
            YIPPEE = ConfigEntry("Confetti Options", "Enable Yippe", false, "");

            BODY_SPAWN_DELAY = ConfigEntry("Misc", "Body Spawn Delay", 4.0f, "Indicates the time it takes for the enemy's body/drop to become collectible");

            BLACKLISTED = ConfigEntry("Blacklist", "Blacklist", "", "");

            EASTER_EGG = ConfigEntry("Easter Egg", "Enable Gameboy Easter Egg", true,
                "On (the default, as Entity378 made it): the Strange Device (a Gameboy) is sold in the store, and about 1 kill in 150 drops a video cartridge instead of a body. " +
                "Off: the Strange Device isn't sold and every kill drops its body; Gameboys and cartridges already in a save stay and still work. " +
                "Entity378 asked for the Easter egg not to be made optional; this setting is only in the v81 fork, and it stays on unless you turn it off. Needs a restart.");
        }
    }
}
