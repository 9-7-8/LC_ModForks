// Diversity v81 Patch: makes IntegrityChaos's Diversity 3.1.0 run on Lethal Company v81, without shipping or changing
// any of its files. A BepInEx preloader patcher (it loads before plugins do):
//  1. When BepInEx loads "Diversity Remastered.dll", the v81 fixes are applied to a copy in BepInEx/cache (rebuilt only
//     when the original changes), and that copy is loaded instead. Diversity's own folder is never written to.
//  2. When Diversity looks for DiversityDungeonGen.dll next to itself and it isn't there, it's pointed at the original
//     package folder (Diversity 3.1.0 ships it one folder up), so its setup no longer stops on its first line.
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; Diversity is
// IntegrityChaos's, under CC BY-NC-SA 4.0, and isn't included).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Mono.Cecil;

namespace DiversityV81Patch
{
    /// <summary>The preloader entry point: points every load of Diversity at the fixed copy (Patcher.Cache.cs makes it),
    /// points it at its DiversityDungeonGen.dll, keeps FixPluginTypesSerialization's list in step, and adds the runtime
    /// fixes (Fixes.Runtime.cs) once the fixed copy has loaded.</summary>
    public static partial class Patcher
    {
        // BepInEx 5 preloader patcher contract: nothing in the game folder is patched.
        public static IEnumerable<string> TargetDLLs { get; } = Array.Empty<string>();
        public static void Patch(AssemblyDefinition _) { }

        internal static readonly ManualLogSource Log = Logger.CreateLogSource("Diversity v81 Patch");
        internal static string OriginalFolder;   // where the original Diversity Remastered.dll lives
        [ThreadStatic] static bool busy;

        internal static string OriginalPath;   // plugins/.../Diversity Remastered.dll
        internal static string LoadPath;       // what gets loaded instead: the fixed copy (or the original if nothing to fix)
        static readonly Harmony harmony = new Harmony("nine78.diversityv81patch");

        public static void Initialize()
        {
            var loadFile = typeof(Assembly).GetMethod(nameof(Assembly.LoadFile), new[] { typeof(string) });
            var loadFrom = typeof(Assembly).GetMethod(nameof(Assembly.LoadFrom), new[] { typeof(string) });
            harmony.Patch(loadFile, prefix: new HarmonyMethod(typeof(Patcher), nameof(Redirect)) { priority = Priority.First });
            harmony.Patch(loadFrom, prefix: new HarmonyMethod(typeof(Patcher), nameof(Redirect)) { priority = Priority.First });
            AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;

            // Build the fixed copy now, before anything loads Diversity, so every loader can be pointed at the same file.
            try
            {
                OriginalPath = Directory.GetFiles(Paths.PluginPath, "Diversity Remastered.dll", SearchOption.AllDirectories)
                    .FirstOrDefault(p => !p.StartsWith(CacheDir, StringComparison.OrdinalIgnoreCase));
                if (OriginalPath == null) { Log.LogWarning("Diversity isn't installed; nothing to do."); return; }
                OriginalFolder = Path.GetDirectoryName(Path.GetFullPath(OriginalPath));
                busy = true;
                try { LoadPath = PatchedCopy(OriginalPath); } finally { busy = false; }
            }
            catch (Exception e) { Log.LogError("Couldn't prepare the fixed Diversity; it will load as it is: " + e); }
            PointFixPluginTypesSerialization();
            Log.LogInfo("Ready: Diversity will load as its v81-fixed copy.");
        }

        /// <summary>BepInEx 5 calls this after all patchers have run: the last chance to fix FPTS's list if it loaded after us.</summary>
        public static void Finish() => PointFixPluginTypesSerialization();

        static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs e)
        {
            string name = e.LoadedAssembly.GetName().Name;
            if (name == "FixPluginTypesSerialization") PointFixPluginTypesSerialization();
            else if (name == "Diversity Remastered") { Fixes.GuardSaveOnQuit(e.LoadedAssembly, harmony, Log); Fixes.LetClientsJoin(harmony, Log); }
        }

        /// <summary>FixPluginTypesSerialization (FPTS) hands Unity a list of every plugin DLL path so Unity can serialize
        /// plugin types; Unity then loads those files itself. If that list still has the original Diversity while BepInEx
        /// loads our fixed copy, the game ends up with two "Diversity Remastered" assemblies (Diversity then rejects its own
        /// Watcher and its HUD throws every frame). So the list entry is swapped for the fixed copy: one file, one assembly.</summary>
        static void PointFixPluginTypesSerialization()
        {
            if (OriginalPath == null || LoadPath == null || string.Equals(OriginalPath, LoadPath, StringComparison.OrdinalIgnoreCase)) return;
            var fpts = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "FixPluginTypesSerialization");
            var field = fpts?.GetType("FixPluginTypesSerialization.FixPluginTypesSerializationPatcher")
                ?.GetField("PluginPaths", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (!(field?.GetValue(null) is List<string> paths)) return;   // FPTS not installed (or not loaded yet)
            string original = Path.GetFullPath(OriginalPath);
            int swapped = 0;
            for (int i = 0; i < paths.Count; i++)
                if (string.Equals(Path.GetFullPath(paths[i]), original, StringComparison.OrdinalIgnoreCase)) { paths[i] = LoadPath; swapped++; }
            if (swapped > 0) Log.LogInfo("Pointed FixPluginTypesSerialization at the fixed Diversity, so only one copy loads.");
        }

        // prefix for Assembly.LoadFile(string) and Assembly.LoadFrom(string)
        static void Redirect(ref string __0)
        {
            if (busy || string.IsNullOrEmpty(__0)) return;
            string name = Path.GetFileName(__0);
            try
            {
                busy = true;
                if (name.Equals("Diversity Remastered.dll", StringComparison.OrdinalIgnoreCase) && !__0.StartsWith(CacheDir, StringComparison.OrdinalIgnoreCase))
                {
                    string full = Path.GetFullPath(__0);
                    if (LoadPath != null && string.Equals(full, Path.GetFullPath(OriginalPath), StringComparison.OrdinalIgnoreCase)) __0 = LoadPath;
                    else { OriginalFolder = Path.GetDirectoryName(full); __0 = PatchedCopy(__0); }
                }
                else if (name.Equals("DiversityDungeonGen.dll", StringComparison.OrdinalIgnoreCase) && !File.Exists(__0))
                {
                    // Diversity asks next to itself (now the cache); 3.1.0 ships the file one folder above its DLL.
                    string asked = Path.GetDirectoryName(Path.GetFullPath(__0));
                    var dirs = OriginalFolder != null
                        ? new[] { OriginalFolder, Path.GetDirectoryName(OriginalFolder) }
                        : new[] { Path.GetDirectoryName(asked) };
                    string found = dirs.Where(d => d != null).Select(d => Path.Combine(d, "DiversityDungeonGen.dll")).FirstOrDefault(File.Exists);
                    if (found != null) { __0 = found; Log.LogInfo("Pointed Diversity at its DiversityDungeonGen.dll (" + found.Replace(Paths.PluginPath, "plugins") + ")."); }
                    else Log.LogError("DiversityDungeonGen.dll is missing from the Diversity package; Diversity's generated rooms won't work. Reinstall Diversity 3.1.0.");
                }
            }
            catch (Exception e) { Log.LogError("Couldn't fix Diversity, loading it as it is: " + e); }
            finally { busy = false; }
        }
    }
}
