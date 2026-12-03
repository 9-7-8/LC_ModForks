// Diversity v81 Patch: the fixed copy of Diversity in BepInEx/cache.
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; Diversity is
// IntegrityChaos's, under CC BY-NC-SA 4.0, and isn't included).
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using BepInEx;
using Mono.Cecil;

namespace DiversityV81Patch
{
    /// <summary>Builds (once per Diversity / patch / game version) and finds the fixed copy of Diversity's DLL.</summary>
    public static partial class Patcher
    {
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
}
