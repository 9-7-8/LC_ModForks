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
using System.Security.Cryptography;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace DiversityV81Patch
{
    public static class Patcher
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

        static string CacheDir => Path.Combine(Paths.CachePath, "DiversityV81Patch");

        const string PatchVersion = "81.1.0-fpts";
        const string DoneMarker = "complete";

        /// <summary>Returns the path to load: a fixed copy in BepInEx/cache, or the original if there's nothing to fix.
        /// The cache key covers Diversity's DLL, this patch's version and the game's Assembly-CSharp, so an update to
        /// any of them builds a fresh copy. A copy only counts once its marker file is written (a crash mid-write rebuilds it).</summary>
        static string PatchedCopy(string original)
        {
            byte[] bytes = File.ReadAllBytes(original);
            string game = Path.Combine(Paths.ManagedPath, "Assembly-CSharp.dll");
            var gameInfo = new FileInfo(game);
            string key;
            using (var sha = SHA256.Create())
            {
                byte[] extra = System.Text.Encoding.UTF8.GetBytes($"|{PatchVersion}|{gameInfo.Length}|{gameInfo.LastWriteTimeUtc.Ticks}");
                sha.TransformBlock(bytes, 0, bytes.Length, null, 0);
                sha.TransformFinalBlock(extra, 0, extra.Length);
                key = BitConverter.ToString(sha.Hash).Replace("-", "").Substring(0, 16);
            }
            string dir = Path.Combine(CacheDir, key);
            string outPath = Path.Combine(dir, "Diversity Remastered.dll");
            string marker = Path.Combine(dir, DoneMarker);
            if (File.Exists(outPath) && File.Exists(marker))
            {
                string kept = File.ReadAllText(marker).Trim();
                if (kept == "original") { Log.LogInfo("Nothing to fix in this Diversity build (from cache); loading it as it is."); return original; }
                Log.LogInfo("Loading the fixed copy of Diversity from cache.");
                return outPath;
            }

            Directory.CreateDirectory(dir);
            using (var resolver = new DefaultAssemblyResolver())
            {
                foreach (var d in new[] { Paths.ManagedPath, Paths.BepInExAssemblyDirectory, Path.GetDirectoryName(original), Path.GetDirectoryName(Path.GetDirectoryName(original)) }
                             .Concat(Directory.GetDirectories(Paths.PluginPath, "*", SearchOption.AllDirectories)).Distinct(StringComparer.OrdinalIgnoreCase))
                    resolver.AddSearchDirectory(d);
                using (var ms = new MemoryStream(bytes))
                using (var asm = AssemblyDefinition.ReadAssembly(ms, new ReaderParameters { AssemblyResolver = resolver }))
                {
                    var version = asm.Name.Version;
                    int n = Fixes.Apply(asm.MainModule, resolver, Log);
                    if (n == 0)
                    {   // e.g. an official update already fixed it: don't make a copy at all
                        File.WriteAllText(marker, "original");
                        Log.LogInfo($"Diversity {version} needs none of the v81 fixes; loading it as it is.");
                        return original;
                    }
                    string tmp = outPath + ".tmp";
                    asm.Write(tmp);
                    if (File.Exists(outPath)) File.Delete(outPath);
                    File.Move(tmp, outPath);
                    File.WriteAllText(marker, "fixed");
                    Log.LogInfo($"Fixed Diversity {version} for v81 ({n} changes); cached as {key}.");
                }
            }
            CleanOldCopies(key);
            return outPath;
        }

        /// <summary>Removes cached copies made for older Diversity/patch/game versions. Best effort: a locked folder is left for next time.</summary>
        static void CleanOldCopies(string keep)
        {
            foreach (var d in Directory.GetDirectories(CacheDir))
            {
                if (string.Equals(Path.GetFileName(d), keep, StringComparison.OrdinalIgnoreCase)) continue;
                try { Directory.Delete(d, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }
    }

    /// <summary>The v81 fixes. Each one swaps a call v81 removed for its v81 replacement, with the same effect.</summary>
    public static class Fixes
    {
        static PropertyInfo singleton;
        static bool guarded;

        /// <summary>Diversity's prefix on GameNetworkManager.SaveGame reads NetworkManager.Singleton, which is already gone
        /// when the game quits; the exception then skipped the game's own save on quit. Diversity's part is skipped in that
        /// case only. Applied to the fixed copy once it has loaded, so Harmony only ever reads code that's valid on v81.</summary>
        public static void GuardSaveOnQuit(Assembly diversity, Harmony harmony, ManualLogSource log)
        {
            if (guarded) return;
            try
            {
                var target = diversity.GetType("DiversityRemastered.Patches.GameNetworkManagerPatch")?.GetMethod("SaveGame", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
                if (target == null) { log.LogWarning("Diversity's save hook wasn't found; the quit-save guard is off."); return; }
                harmony.Patch(target, prefix: new HarmonyMethod(typeof(Fixes), nameof(SaveGuard)));
                guarded = true;
            }
            catch (Exception e) { log.LogWarning("Couldn't add the quit-save guard: " + e.Message); }
        }

        static bool SaveGuard()
        {
            singleton ??= AccessTools.TypeByName("Unity.Netcode.NetworkManager")?.GetProperty("Singleton", BindingFlags.Public | BindingFlags.Static);
            object nm = singleton?.GetValue(null);
            return nm is UnityEngine.Object o ? o != null : nm != null;   // false = skip Diversity's part; the game's save still runs
        }

        static bool joinFixed, joinLogged;
        static FieldInfo syncList;
        static PropertyInfo isSpawned, isSceneObject;

        /// <summary>Diversity puts four posters in the ship (DiversityManager.SetupGame). Their prefabs carry a NetworkObject that is
        /// never spawned; each game makes its own posters. When a player joins, v81's Netcode sends every NetworkObject below a
        /// spawned one, spawned or not (SceneEventData.SortParentedNetworkObjects), and an unspawned one throws
        /// "Nullable object must have a value" (its IsSceneObject was never set). The joining player is then refused, every time:
        /// nobody could join a host with Diversity. Found by an automated two-client LAN check on 2026-12-02.
        /// The fix drops, from the list sent to the joining player, only the objects that would throw: never spawned and with no
        /// scene flag. Nothing else in the list changes, and the posters stay as they are in each game.</summary>
        public static void LetClientsJoin(Harmony harmony, ManualLogSource log)
        {
            if (joinFixed) return;
            try
            {
                var sed = AccessTools.TypeByName("Unity.Netcode.SceneEventData");
                var no = AccessTools.TypeByName("Unity.Netcode.NetworkObject");
                var target = sed == null ? null : AccessTools.Method(sed, "AddSpawnedNetworkObjects");
                syncList = sed == null ? null : AccessTools.Field(sed, "m_NetworkObjectsSync");
                isSpawned = no == null ? null : AccessTools.Property(no, "IsSpawned");
                isSceneObject = no == null ? null : AccessTools.Property(no, "IsSceneObject");
                if (target == null || syncList == null || isSpawned == null || isSceneObject == null)
                { log.LogWarning("Netcode's join code wasn't found as expected; the join fix is off."); return; }
                harmony.Patch(target, postfix: new HarmonyMethod(typeof(Fixes), nameof(DropUnspawned)));
                joinFixed = true;
            }
            catch (Exception e) { log.LogWarning("Couldn't add the join fix: " + e.Message); }
        }

        static void DropUnspawned(object __instance)
        {
            if (!(syncList.GetValue(__instance) is System.Collections.IList list)) return;
            var dropped = new List<string>();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var o = list[i] as UnityEngine.Component;
                if (o == null || (bool)isSpawned.GetValue(o) || isSceneObject.GetValue(o) != null) continue;
                dropped.Add(o.name);
                list.RemoveAt(i);
            }
            if (dropped.Count > 0 && !joinLogged)
            {
                joinLogged = true;
                Patcher.Log.LogInfo($"Not sending {dropped.Count} never-spawned network objects to the joining player (Diversity's ship posters): {string.Join(", ", dropped)}");
            }
        }

        public static int Apply(ModuleDefinition mod, IAssemblyResolver resolver, ManualLogSource log)
        {
            var gameRef = mod.AssemblyReferences.First(a => a.Name == "Assembly-CSharp");
            var game = resolver.Resolve(gameRef).MainModule;
            var pcb = game.GetType("GameNetcodeStuff.PlayerControllerB");
            var sewr = game.GetType("SpawnableEnemyWithRarity");
            var ctor2 = mod.ImportReference(sewr.Methods.First(m => m.IsConstructor && m.Parameters.Count == 2));
            var dropNew = mod.ImportReference(pcb.Methods.First(m => m.Name == "DropAllHeldItemsAndSyncNonexact"));
            var kill6 = mod.ImportReference(pcb.Methods.First(m => m.Name == "KillPlayer" && m.Parameters.Count == 6));
            var los5 = mod.ImportReference(pcb.Methods.First(m => m.Name == "HasLineOfSightToPosition" && m.Parameters.Count == 5));
            int n = 0;
            foreach (var t in mod.GetTypes())
            foreach (var m in t.Methods.Where(x => x.HasBody))
            {
                var il = m.Body.GetILProcessor();
                foreach (var ins in m.Body.Instructions.ToList())
                {
                    if (ins.OpCode == OpCodes.Newobj && ins.Operand is MethodReference c && c.DeclaringType.FullName == "SpawnableEnemyWithRarity" && c.Parameters.Count == 0)
                    {   // v81 removed the empty constructor; new X(null, 0) followed by the same field stores is identical
                        il.InsertBefore(ins, il.Create(OpCodes.Ldnull));
                        il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_0));
                        ins.Operand = ctor2; n++;
                    }
                    else if ((ins.OpCode == OpCodes.Call || ins.OpCode == OpCodes.Callvirt) && ins.Operand is MethodReference r && r.DeclaringType.Name == "PlayerControllerB")
                    {
                        if (r.Name == "DropAllHeldItemsServerRpc") { ins.Operand = dropNew; n++; }
                        else if (r.Name == "KillPlayer" && r.Parameters.Count == 5) { il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_0)); ins.Operand = kill6; n++; }
                        else if (r.Name == "HasLineOfSightToPosition" && r.Parameters.Count == 4) { il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_M1)); ins.Operand = los5; n++; }
                    }
                }
            }
            return n;
        }
    }
}
