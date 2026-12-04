// HoarderBugUseItems v81 Patch: makes mattplays' HoarderBugUseItems 1.0.3 run on Lethal Company v81, without shipping or changing any
// of its files. A BepInEx preloader patcher (it loads before plugins do): when BepInEx loads HoarderBugUseItems.dll, the v81
// fixes are applied to a copy in BepInEx/cache (rebuilt only when the original, this patch or the game changes), and
// that copy is loaded instead. HoarderBugUseItems's own folder is never written to.
// Based on the Diversity v81 Patch's loader (same repo).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; HoarderBugUseItems is
// its creator's, has no licence, and isn't included).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Mono.Cecil;

namespace HoarderBugUseItemsV81Patch
{
    /// <summary>The preloader entry point: points every load of HoarderBugUseItems at the fixed copy (Patcher.Cache.cs makes it),
    /// keeps FixPluginTypesSerialization's list in step, and adds the shotgun guard (ShotgunGuard.cs) and the Coroner support (Coroner.cs) once the copy has loaded.</summary>
    public static partial class Patcher
    {
        // BepInEx 5 preloader patcher contract: nothing in the game folder is patched.
        public static IEnumerable<string> TargetDLLs { get; } = Array.Empty<string>();
        public static void Patch(AssemblyDefinition _) { }

        internal const string DllName = "HoarderBugUseItems.dll";
        internal static readonly ManualLogSource Log = Logger.CreateLogSource("HoarderBugUseItems v81 Patch");
        [ThreadStatic] static bool busy;

        internal static string OriginalPath;   // plugins/.../HoarderBugUseItems.dll
        internal static string LoadPath;       // what gets loaded instead: the fixed copy (or the original if there's nothing to fix)
        static readonly Harmony harmony = new Harmony("nine78.hoarderbuguseitemsv81patch");

        public static void Initialize()
        {
            var loadFile = typeof(Assembly).GetMethod(nameof(Assembly.LoadFile), new[] { typeof(string) });
            var loadFrom = typeof(Assembly).GetMethod(nameof(Assembly.LoadFrom), new[] { typeof(string) });
            harmony.Patch(loadFile, prefix: new HarmonyMethod(typeof(Patcher), nameof(Redirect)) { priority = Priority.First });
            harmony.Patch(loadFrom, prefix: new HarmonyMethod(typeof(Patcher), nameof(Redirect)) { priority = Priority.First });
            AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;

            // Build the fixed copy now, before anything loads HoarderBugUseItems, so every loader can be pointed at the same file.
            try
            {
                OriginalPath = Directory.GetFiles(Paths.PluginPath, DllName, SearchOption.AllDirectories)
                    .FirstOrDefault(p => !p.StartsWith(CacheDir, StringComparison.OrdinalIgnoreCase));
                if (OriginalPath == null) { Log.LogWarning("HoarderBugUseItems isn't installed; nothing to do."); return; }
                busy = true;
                try { LoadPath = PatchedCopy(OriginalPath); } finally { busy = false; }
            }
            catch (Exception e) { Log.LogError("Couldn't prepare the fixed HoarderBugUseItems; it will load as it is: " + e); }
            PointFixPluginTypesSerialization();
            Log.LogInfo("Ready: HoarderBugUseItems will load as its v81-fixed copy.");
        }

        /// <summary>BepInEx 5 calls this after all patchers have run: the last chance to fix FPTS's list if it loaded after us.</summary>
        public static void Finish() => PointFixPluginTypesSerialization();

        static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs e)
        {
            string name = e.LoadedAssembly.GetName().Name;
            if (name == "FixPluginTypesSerialization") PointFixPluginTypesSerialization();
            else if (name == "HoarderBugUseItems") { ShotgunGuard.Hook(e.LoadedAssembly, harmony, Log); Coroner.Hook(e.LoadedAssembly, harmony, Log); }
        }

        /// <summary>FixPluginTypesSerialization (FPTS) hands Unity a list of every plugin DLL path, and Unity then loads those
        /// files itself. If that list still has the original HoarderBugUseItems while BepInEx loads our fixed copy, the game ends up
        /// with two "HoarderBugUseItems" assemblies (the Diversity patch hit exactly this). So the entry is swapped for the fixed copy.</summary>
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
            if (swapped > 0) Log.LogInfo("Pointed FixPluginTypesSerialization at the fixed HoarderBugUseItems, so only one copy loads.");
        }

        // prefix for Assembly.LoadFile(string) and Assembly.LoadFrom(string)
        static void Redirect(ref string __0)
        {
            if (busy || string.IsNullOrEmpty(__0) || LoadPath == null) return;
            if (!Path.GetFileName(__0).Equals(DllName, StringComparison.OrdinalIgnoreCase) || __0.StartsWith(CacheDir, StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                if (string.Equals(Path.GetFullPath(__0), Path.GetFullPath(OriginalPath), StringComparison.OrdinalIgnoreCase)) __0 = LoadPath;
            }
            catch (Exception e) { Log.LogError("Couldn't point HoarderBugUseItems at its fixed copy, loading it as it is: " + e); }
        }
    }
}
