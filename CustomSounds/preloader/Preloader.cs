// CustomSounds v81 Fork: makes sure the fork's CustomSounds.dll is the only CustomSounds the game uses, even when another
// mod bundles an old copy of CustomSounds.dll (SCP-087-B Death Music Replacement ships 2.2.0 inside its own folder).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using Mono.Cecil;

namespace CustomSoundsV81Fork.Preloader
{
    /// <summary>Several 2024 sound packs ship their own copy of CustomSounds.dll next to their sounds. All copies have the same
    /// assembly name ("CustomSounds") and plugin GUID. BepInEx picks the plugin with the highest version (the fork, 81.x), but
    /// .NET can hold only one assembly called CustomSounds: whichever file is loaded first is the one every later load by that
    /// name gets. FixPluginTypesSerialization (FPTS, in most big packs) hands Unity every DLL in BepInEx/plugins, in folder
    /// order, so an old copy could be loaded first and the old code would run. This preloader patcher, before any plugin loads:
    /// (1) points FPTS's list at the fork's file instead of each old copy, and (2) loads the fork's CustomSounds.dll itself, so
    /// it is the CustomSounds in the game whatever the load order. It changes no file, and does nothing when the fork isn't
    /// installed or no old copy is.</summary>
    public static class Patcher
    {
        // BepInEx 5 preloader patcher contract: nothing in the game folder is patched.
        public static IEnumerable<string> TargetDLLs { get; } = Array.Empty<string>();
        public static void Patch(AssemblyDefinition _) { }

        const string AssemblyName = "CustomSounds";
        const int ForkMajor = 81;
        static readonly ManualLogSource Log = Logger.CreateLogSource("CustomSounds v81 Fork preloader");
        static List<string> stale = new List<string>();
        static string fork;   // the fork's own CustomSounds.dll

        public static void Initialize()
        {
            try
            {
                var found = Directory.GetFiles(Paths.PluginPath, AssemblyName + ".dll", SearchOption.AllDirectories)
                    .Select(p => (path: Path.GetFullPath(p), name: NameOf(p))).Where(x => x.name?.Name == AssemblyName).ToList();
                fork = found.Where(x => x.name.Version.Major >= ForkMajor).OrderByDescending(x => x.name.Version).Select(x => x.path).FirstOrDefault();
                if (fork == null) return;   // the fork isn't installed (only its patcher is)
                stale = found.Where(x => x.name.Version.Major < ForkMajor).Select(x => x.path).ToList();
                foreach (var (path, name) in found.Where(x => stale.Contains(x.path)))
                    Log.LogInfo($"Ignoring an old copy of CustomSounds.dll ({name.Version}) at {Shown(path)}: the v81 fork's is used instead.");
            }
            catch (Exception e) { Log.LogWarning("Couldn't look for other copies of CustomSounds.dll: " + e.Message); return; }
            if (stale.Count == 0) return;
            AppDomain.CurrentDomain.AssemblyLoad += (_, e) => { if (e.LoadedAssembly.GetName().Name == "FixPluginTypesSerialization") SwapInFpts(); };
            SwapInFpts();
        }

        /// <summary>BepInEx 5 calls this after all patchers have run and before Unity or the chainloader load any plugin.</summary>
        public static void Finish()
        {
            if (stale.Count == 0) return;
            SwapInFpts();
            try
            {
                var loaded = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == AssemblyName);
                if (loaded == null)
                    loaded = Assembly.LoadFile(fork);   // loads only; runs none of its code
                if (loaded.GetName().Version.Major < ForkMajor)
                    Log.LogError($"An old CustomSounds.dll ({loaded.GetName().Version}) was loaded before this preloader ran; its code will run instead of the v81 fork's.");
            }
            catch (Exception e) { Log.LogWarning("Couldn't load the v81 fork's CustomSounds.dll early: " + e.Message); }
        }

        static AssemblyName NameOf(string path)
        {
            try { return System.Reflection.AssemblyName.GetAssemblyName(path); }
            catch (Exception) { return null; }   // not a readable .NET assembly: leave it alone
        }

        // The path below BepInEx/plugins, so the log doesn't carry the user's folders.
        static string Shown(string path)
        {
            string root = Path.GetFullPath(Paths.PluginPath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return path.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? "plugins/" + path.Substring(root.Length).Replace('\\', '/') : Path.GetFileName(path);
        }

        static void SwapInFpts()
        {
            if (stale.Count == 0) return;
            var fpts = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "FixPluginTypesSerialization");
            var field = fpts?.GetType("FixPluginTypesSerialization.FixPluginTypesSerializationPatcher")
                ?.GetField("PluginPaths", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (!(field?.GetValue(null) is List<string> paths)) return;   // FPTS not installed (or not loaded yet)
            // Swapped, not removed: FPTS keeps its own count of this list's entries, and a shorter list made it throw and the
            // game close (seen with the SkullEnemy fork's preloader, 2026-12-04). The fork's path twice is harmless.
            int swapped = 0;
            for (int i = 0; i < paths.Count; i++)
            {
                string full;
                try { full = Path.GetFullPath(paths[i]); } catch (Exception) { continue; }
                if (stale.Contains(full, StringComparer.OrdinalIgnoreCase)) { paths[i] = fork; swapped++; }
            }
            if (swapped > 0) Log.LogInfo($"Pointed FixPluginTypesSerialization at the v81 fork's CustomSounds.dll instead of {swapped} old copy(s).");
        }
    }
}
