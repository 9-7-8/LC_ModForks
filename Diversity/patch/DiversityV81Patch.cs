// Diversity v81 Patch: makes IntegrityChaos's Diversity 3.1.0 run on Lethal Company v81, without shipping, copying or
// changing any of its files. A BepInEx preloader patcher (it's ready before any mod loads):
//  1. When Diversity's own DLL loads, the methods that call game code v81 changed are hooked in memory (MonoMod IL hooks)
//     so they call v81's replacements. Nothing is written to disk, and there's only ever one copy of Diversity loaded,
//     so Unity's prefabs and Diversity's code agree (this also works with FixPluginTypesSerialization in the pack).
//  2. When Diversity looks for DiversityDungeonGen.dll next to itself and it isn't there, it's pointed at the original
//     package folder (Diversity 3.1.0 ships it one folder up), so its setup no longer stops on its first line.
//  3. Diversity's save hook threw when the game quit (no network manager by then), which skipped the game's own save on
//     quit. It now steps aside in that case.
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
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;

namespace DiversityV81Patch
{
    public static class Patcher
    {
        // BepInEx 5 preloader patcher contract: nothing in the game folder is patched.
        public static IEnumerable<string> TargetDLLs { get; } = Array.Empty<string>();
        public static void Patch(AssemblyDefinition _) { }

        internal static readonly ManualLogSource Log = Logger.CreateLogSource("Diversity v81 Patch");
        const string DiversityAssembly = "Diversity Remastered";
        static string originalFolder;   // folder of the loaded Diversity Remastered.dll
        static bool applied;
        static readonly List<ILHook> hooks = new List<ILHook>();   // kept alive for the whole session
        static Harmony harmony;
        [ThreadStatic] static bool busy;

        public static void Initialize()
        {
            harmony = new Harmony("nine78.diversityv81patch");
            var loadFrom = typeof(Assembly).GetMethod(nameof(Assembly.LoadFrom), new[] { typeof(string) });
            var loadFile = typeof(Assembly).GetMethod(nameof(Assembly.LoadFile), new[] { typeof(string) });
            harmony.Patch(loadFrom, prefix: new HarmonyMethod(typeof(Patcher), nameof(FindDungeonGen)) { priority = Priority.First });
            harmony.Patch(loadFile, prefix: new HarmonyMethod(typeof(Patcher), nameof(FindDungeonGen)) { priority = Priority.First });
            AppDomain.CurrentDomain.AssemblyLoad += (_, e) => OnAssemblyLoad(e.LoadedAssembly);
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) OnAssemblyLoad(a);
            Log.LogInfo("Ready: will fix Diversity 3.1.0 for v81 when it loads.");
        }

        static void OnAssemblyLoad(Assembly asm)
        {
            if (applied || asm.IsDynamic) return;
            AssemblyName an;
            try { an = asm.GetName(); } catch (Exception) { return; }
            if (!string.Equals(an.Name, DiversityAssembly, StringComparison.Ordinal)) return;
            applied = true;
            try
            {
                originalFolder = Path.GetDirectoryName(asm.Location);
                // Diversity's code uses types from DiversityDungeonGen.dll, which it only loads later in its own setup.
                // Load it now (from wherever the package put it) so the hooked methods can be compiled.
                string dungeonGen = new[] { originalFolder, Path.GetDirectoryName(originalFolder) }.Where(d => d != null)
                    .Select(d => Path.Combine(d, "DiversityDungeonGen.dll")).FirstOrDefault(File.Exists);
                if (dungeonGen != null) Assembly.LoadFrom(dungeonGen);
                int n = Fixes.Hook(asm, hooks, Log);
                Fixes.GuardSaveOnQuit(asm, harmony, Log);
                Log.LogInfo(n == 0
                    ? $"Diversity {an.Version} needs none of the v81 fixes; left as it is."
                    : $"Fixed Diversity {an.Version} for v81 in memory ({n} changes in {hooks.Count} methods).");
            }
            catch (Exception e) { Log.LogError("Couldn't fix Diversity; it will run as it is (and likely fail on v81): " + e); }
        }

        // prefix for Assembly.LoadFrom(string) and Assembly.LoadFile(string): only touches a missing DiversityDungeonGen.dll
        static void FindDungeonGen(ref string __0)
        {
            if (busy || string.IsNullOrEmpty(__0)) return;
            if (!string.Equals(Path.GetFileName(__0), "DiversityDungeonGen.dll", StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                busy = true;
                if (File.Exists(__0)) return;
                // Diversity asks next to itself; 3.1.0 ships the file one folder above its DLL.
                string asked = Path.GetDirectoryName(Path.GetFullPath(__0));
                var dirs = originalFolder != null ? new[] { originalFolder, Path.GetDirectoryName(originalFolder) } : new[] { Path.GetDirectoryName(asked) };
                string found = dirs.Where(d => d != null).Select(d => Path.Combine(d, "DiversityDungeonGen.dll")).FirstOrDefault(File.Exists);
                if (found != null) { __0 = found; Log.LogInfo("Pointed Diversity at its DiversityDungeonGen.dll (" + found.Replace(Paths.PluginPath, "plugins") + ")."); }
                else Log.LogError("DiversityDungeonGen.dll is missing from the Diversity package; Diversity's generated rooms won't work. Reinstall Diversity 3.1.0.");
            }
            catch (Exception e) { Log.LogError("Couldn't look for DiversityDungeonGen.dll: " + e.Message); }
            finally { busy = false; }
        }
    }

    /// <summary>The v81 fixes. Each one swaps a call v81 removed or changed for its v81 replacement, with the same effect.</summary>
    public static class Fixes
    {
        /// <summary>Finds every Diversity method that calls something v81 changed (read with Mono.Cecil from its file, without
        /// loading anything), then hooks each one with a MonoMod IL hook that rewrites those calls. Returns the number of calls fixed.</summary>
        public static int Hook(Assembly diversity, List<ILHook> hooks, ManualLogSource log)
        {
            var targets = new List<MethodBase>();
            using (var def = AssemblyDefinition.ReadAssembly(diversity.Location, new ReaderParameters { ReadSymbols = false }))
                foreach (var t in def.MainModule.GetTypes())
                foreach (var m in t.Methods.Where(x => x.HasBody))
                    if (m.Body.Instructions.Any(NeedsFix))
                    {
                        var mb = diversity.ManifestModule.ResolveMethod(m.MetadataToken.ToInt32());
                        if (mb != null) targets.Add(mb);
                    }

            Type pcb = AccessTools.TypeByName("GameNetcodeStuff.PlayerControllerB");
            Type sewr = AccessTools.TypeByName("SpawnableEnemyWithRarity");
            Type enemyType = AccessTools.TypeByName("EnemyType");
            MethodBase ctor2 = sewr.GetConstructor(new[] { enemyType, typeof(int) });
            MethodInfo dropNew = AccessTools.Method(pcb, "DropAllHeldItemsAndSyncNonexact");
            MethodInfo kill6 = pcb.GetMethods().First(m => m.Name == "KillPlayer" && m.GetParameters().Length == 6);
            MethodInfo los5 = pcb.GetMethods().First(m => m.Name == "HasLineOfSightToPosition" && m.GetParameters().Length == 5);
            int changes = 0;
            foreach (var target in targets)
            {
                try { hooks.Add(new ILHook(target, il =>
                {
                    var proc = il.IL;
                    foreach (var ins in il.Instrs.ToList())
                    {
                        if (ins.OpCode == OpCodes.Newobj && ins.Operand is MethodReference c && c.DeclaringType.FullName == "SpawnableEnemyWithRarity" && c.Parameters.Count == 0)
                        {   // v81 removed the empty constructor; new X(null, 0) followed by the same field stores is identical
                            proc.InsertBefore(ins, proc.Create(OpCodes.Ldnull));
                            proc.InsertBefore(ins, proc.Create(OpCodes.Ldc_I4_0));
                            ins.Operand = il.Module.ImportReference(ctor2); changes++;
                        }
                        else if ((ins.OpCode == OpCodes.Call || ins.OpCode == OpCodes.Callvirt) && ins.Operand is MethodReference r && r.DeclaringType.Name == "PlayerControllerB")
                        {
                            if (r.Name == "DropAllHeldItemsServerRpc") { ins.Operand = il.Module.ImportReference(dropNew); changes++; }
                            else if (r.Name == "KillPlayer" && r.Parameters.Count == 5) { proc.InsertBefore(ins, proc.Create(OpCodes.Ldc_I4_0)); ins.Operand = il.Module.ImportReference(kill6); changes++; }
                            else if (r.Name == "HasLineOfSightToPosition" && r.Parameters.Count == 4) { proc.InsertBefore(ins, proc.Create(OpCodes.Ldc_I4_M1)); ins.Operand = il.Module.ImportReference(los5); changes++; }
                        }
                    }
                })); }
                catch (Exception e) { log.LogError($"Couldn't fix {target.DeclaringType?.Name}.{target.Name}: {e.GetType().Name}: {e.Message}"); }
            }
            return changes;
        }

        static bool NeedsFix(Instruction ins)
        {
            if (ins.Operand is not MethodReference r) return false;
            if (ins.OpCode == OpCodes.Newobj) return r.DeclaringType.FullName == "SpawnableEnemyWithRarity" && r.Parameters.Count == 0;
            if (r.DeclaringType.Name != "PlayerControllerB") return false;
            return r.Name == "DropAllHeldItemsServerRpc"
                || (r.Name == "KillPlayer" && r.Parameters.Count == 5)
                || (r.Name == "HasLineOfSightToPosition" && r.Parameters.Count == 4);
        }

        /// <summary>Diversity's prefix on GameNetworkManager.SaveGame reads NetworkManager.Singleton, which is gone when the
        /// game quits; the exception then skipped the game's own save. Skip Diversity's part in that case only.</summary>
        public static void GuardSaveOnQuit(Assembly diversity, Harmony harmony, ManualLogSource log)
        {
            var target = diversity.GetType("DiversityRemastered.Patches.GameNetworkManagerPatch")?.GetMethod("SaveGame", BindingFlags.NonPublic | BindingFlags.Static);
            if (target == null) { log.LogWarning("Diversity's save hook wasn't found; the quit-save guard is off."); return; }
            harmony.Patch(target, prefix: new HarmonyMethod(typeof(Fixes), nameof(SaveGuard)));
        }

        static PropertyInfo singleton;
        static bool SaveGuard()
        {
            singleton ??= AccessTools.TypeByName("Unity.Netcode.NetworkManager")?.GetProperty("Singleton", BindingFlags.Public | BindingFlags.Static);
            object nm = singleton?.GetValue(null);
            return nm is UnityEngine.Object o ? o != null : nm != null;   // false = skip Diversity's disk save; the game's save still runs
        }
    }
}
