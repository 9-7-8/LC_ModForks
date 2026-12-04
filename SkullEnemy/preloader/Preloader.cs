// SkullEnemy v81 Fork: keeps an older SkullEnemy.dll (the original 1.2.0) out of FixPluginTypesSerialization's list.
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using Mono.Cecil;

namespace SkullEnemyV81Fork.Preloader
{
    /// <summary>With the original Skull Enemy installed next to this fork, BepInEx loads the fork's plugin (same GUID,
    /// higher version) and skips the original's. But FixPluginTypesSerialization (FPTS, in many packs) hands Unity every
    /// DLL in BepInEx/plugins, so Unity also loads the original SkullEnemy.dll, and the Skull's asset bundle then binds
    /// its SkullEnemyAI script to the original's class: the old code runs (it throws on v81) and finds no settings (its
    /// plugin never started). Seen in a test run on 2026-12-04. This BepInEx preloader patcher replaces every SkullEnemy.dll
    /// older than the fork in FPTS's list with the fork's, so Unity only knows the fork's. It changes no file, and does nothing when
    /// FPTS or the original isn't installed.</summary>
    public static class Patcher
    {
        // BepInEx 5 preloader patcher contract: nothing in the game folder is patched.
        public static IEnumerable<string> TargetDLLs { get; } = Array.Empty<string>();
        public static void Patch(AssemblyDefinition _) { }

        const string DllName = "SkullEnemy.dll";
        const int ForkMajor = 81;
        static readonly ManualLogSource Log = Logger.CreateLogSource("SkullEnemy v81 Fork preloader");
        static List<string> stale = new List<string>();
        static string fork;   // the fork's own SkullEnemy.dll

        public static void Initialize()
        {
            try
            {
                var found = Directory.GetFiles(Paths.PluginPath, DllName, SearchOption.AllDirectories)
                    .Select(p => (path: Path.GetFullPath(p), version: VersionOf(p))).Where(x => x.version != null).ToList();
                fork = found.Where(x => x.version.Major >= ForkMajor).OrderByDescending(x => x.version).Select(x => x.path).FirstOrDefault();
                if (fork == null) return;   // the fork isn't installed (only its patcher is)
                stale = found.Where(x => x.version.Major < ForkMajor).Select(x => x.path).ToList();
            }
            catch (Exception e) { Log.LogWarning("Couldn't look for other copies of SkullEnemy.dll: " + e.Message); return; }
            if (stale.Count == 0) return;
            AppDomain.CurrentDomain.AssemblyLoad += (_, e) => { if (e.LoadedAssembly.GetName().Name == "FixPluginTypesSerialization") RemoveFromFpts(); };
            RemoveFromFpts();
        }

        /// <summary>BepInEx 5 calls this after all patchers have run: the last chance if FPTS loaded after us.</summary>
        public static void Finish() => RemoveFromFpts();

        static Version VersionOf(string path)
        {
            try { return AssemblyName.GetAssemblyName(path).Version; }
            catch (Exception) { return null; }   // not a readable .NET assembly: leave it alone
        }

        static void RemoveFromFpts()
        {
            if (stale.Count == 0) return;
            var fpts = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "FixPluginTypesSerialization");
            var field = fpts?.GetType("FixPluginTypesSerialization.FixPluginTypesSerializationPatcher")
                ?.GetField("PluginPaths", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (!(field?.GetValue(null) is List<string> paths)) return;   // FPTS not installed (or not loaded yet)
            // Swapped, not removed: FPTS keeps its own count of this list's entries, and a shorter list made it throw and
            // the game close (tried 2026-12-04). The fork's path twice is harmless: that file is already loaded.
            int swapped = 0;
            for (int i = 0; i < paths.Count; i++)
            {
                string full;
                try { full = Path.GetFullPath(paths[i]); } catch (Exception) { continue; }
                if (stale.Contains(full, StringComparer.OrdinalIgnoreCase)) { paths[i] = fork; swapped++; }
            }
            if (swapped > 0) Log.LogInfo($"The original SkullEnemy.dll is installed too: pointed FixPluginTypesSerialization at the v81 fork's instead ({swapped}), so only the fork's Skull loads.");
        }
    }
}
