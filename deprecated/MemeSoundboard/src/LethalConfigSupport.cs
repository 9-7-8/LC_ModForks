// MemeSoundboard v81 Patch (GPL-3.0).
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using MemeSoundboard;

namespace MemeSoundboardV81Patch
{
    /// <summary>
    /// LethalConfig support (soft dependency). The patch has no settings of its own; MemeSoundboard's two settings live in
    /// its own <c>BepInEx/config/Soundboard.cfg</c> (not its plugin config), so LethalConfig can't find them by itself.
    /// This shows both as sliders, with MemeSoundboard's own names, defaults and descriptions. Only
    /// <see cref="Register"/> touches LethalConfig's types, and only when it is installed.
    /// </summary>
    internal static class LethalConfigSupport
    {
        internal const string Guid = "ainavt.lc.lethalconfig";

        internal static void TryRegister(ManualLogSource log)
        {
            if (!Chainloader.PluginInfos.ContainsKey(Guid)) return;
            var volume = OriginalEntry("soundboardVolume");
            var doppler = OriginalEntry("dopplerLevel");
            if (volume == null || doppler == null)
            {
                log.LogWarning("Couldn't find MemeSoundboard's settings, so they aren't in LethalConfig (edit BepInEx/config/Soundboard.cfg instead).");
                return;
            }
            try { Register(volume, doppler); }
            catch (Exception e) { log.LogWarning("Couldn't add MemeSoundboard's settings to LethalConfig: " + e.Message); }
        }

        /// <summary>One of MemeSoundboard's settings (a private static field of its internal Configuration class).</summary>
        private static ConfigEntry<float> OriginalEntry(string field) =>
            typeof(MemeSoundboardBase).Assembly.GetType("MemeSoundboard.Configuration")
                ?.GetField(field, BindingFlags.NonPublic | BindingFlags.Static)
                ?.GetValue(null) as ConfigEntry<float>;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Register(ConfigEntry<float> volume, ConfigEntry<float> doppler)
        {
            LethalConfig.LethalConfigManager.SetModDescription(
                "Fixes Flof's MemeSoundboard for v81. Below are MemeSoundboard's own settings (Soundboard.cfg); both are read when the game starts.");
            // MemeSoundboard clamps them to these ranges and applies them to the soundboard when the game loads: restart to change.
            LethalConfig.LethalConfigManager.AddConfigItem(new LethalConfig.ConfigItems.FloatSliderConfigItem(volume,
                new LethalConfig.ConfigItems.Options.FloatSliderOptions { Min = 0f, Max = 1f, RequiresRestart = true }));
            LethalConfig.LethalConfigManager.AddConfigItem(new LethalConfig.ConfigItems.FloatSliderConfigItem(doppler,
                new LethalConfig.ConfigItems.Options.FloatSliderOptions { Min = 0f, Max = 2f, RequiresRestart = true }));
        }
    }
}
