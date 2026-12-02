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
        public static IEnumerable<string> TargetDLLs { get; } = new string[0];
        public static void Patch(AssemblyDefinition _) { }

        internal static readonly ManualLogSource Log = Logger.CreateLogSource("Diversity v81 Patch");
        internal static string OriginalFolder;   // where the original Diversity Remastered.dll lives
        [ThreadStatic] static bool busy;

        public static void Initialize()
        {
            var h = new Harmony("nine78.diversityv81patch");
            var loadFile = typeof(Assembly).GetMethod(nameof(Assembly.LoadFile), new[] { typeof(string) });
            var loadFrom = typeof(Assembly).GetMethod(nameof(Assembly.LoadFrom), new[] { typeof(string) });
            h.Patch(loadFile, prefix: new HarmonyMethod(typeof(Patcher), nameof(Redirect)) { priority = Priority.First });
            h.Patch(loadFrom, prefix: new HarmonyMethod(typeof(Patcher), nameof(Redirect)) { priority = Priority.First });
            Log.LogInfo("Ready: will fix Diversity 3.1.0 for v81 when it loads.");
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
                    OriginalFolder = Path.GetDirectoryName(Path.GetFullPath(__0));
                    __0 = PatchedCopy(__0);
                }
                else if (name.Equals("DiversityDungeonGen.dll", StringComparison.OrdinalIgnoreCase) && !File.Exists(__0) && OriginalFolder != null)
                {
                    foreach (var dir in new[] { OriginalFolder, Path.GetDirectoryName(OriginalFolder) })
                    {
                        string p = Path.Combine(dir, "DiversityDungeonGen.dll");
                        if (File.Exists(p)) { __0 = p; Log.LogInfo("Found DiversityDungeonGen.dll for Diversity: " + Path.GetFileName(dir)); break; }
                    }
                }
            }
            catch (Exception e) { Log.LogError("Couldn't fix Diversity, loading it as it is: " + e); }
            finally { busy = false; }
        }

        static string CacheDir => Path.Combine(Paths.CachePath, "DiversityV81Patch");

        static string PatchedCopy(string original)
        {
            byte[] bytes = File.ReadAllBytes(original);
            string hash;
            using (var sha = SHA256.Create()) hash = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").Substring(0, 16);
            Directory.CreateDirectory(CacheDir);
            string outPath = Path.Combine(CacheDir, hash, "Diversity Remastered.dll");
            if (File.Exists(outPath)) { Log.LogInfo("Loading the fixed copy from cache."); return outPath; }
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            var resolver = new DefaultAssemblyResolver();
            resolver.AddSearchDirectory(Paths.ManagedPath);
            resolver.AddSearchDirectory(Paths.BepInExAssemblyDirectory);
            resolver.AddSearchDirectory(Path.GetDirectoryName(original));
            resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetDirectoryName(original)));
            foreach (var d in Directory.GetDirectories(Paths.PluginPath, "*", SearchOption.AllDirectories)) resolver.AddSearchDirectory(d);
            using (var ms = new MemoryStream(bytes))
            using (var asm = AssemblyDefinition.ReadAssembly(ms, new ReaderParameters { AssemblyResolver = resolver }))
            {
                int n = Fixes.Apply(asm.MainModule, resolver, Log);
                asm.Write(outPath);
                Log.LogInfo($"Fixed Diversity for v81 ({n} changes); cached as {hash}.");
            }
            return outPath;
        }
    }

    /// <summary>The v81 fixes. Each one swaps a call v81 removed for its v81 replacement, with the same effect.</summary>
    public static class Fixes
    {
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
