// HoarderBugUseItems v81 Patch: the v81 fixes made to HoarderBugUseItems' code (in the cached copy).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; HoarderBugUseItems is
// its creator's, has no licence, and isn't included).
using System.Linq;
using BepInEx.Logging;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace HoarderBugUseItemsV81Patch
{
    /// <summary>The v81 fix. v81 gave RoundManager.PlayRandomClip an extra optional parameter (C# fills those in when a mod
    /// is compiled, so an old DLL asks for the old signature, which no longer exists): the call is pointed at the v81
    /// method with the default every caller compiled against v81 gets. `ilpatch check` finds no other member
    /// HoarderBugUseItems 1.0.3 uses missing from v81.</summary>
    public static class Fixes
    {
        public static int Apply(ModuleDefinition mod, IAssemblyResolver resolver, string originalFolder, ManualLogSource log)
        {
            var gameRef = mod.AssemblyReferences.First(a => a.Name == "Assembly-CSharp");
            var game = resolver.Resolve(gameRef).MainModule;
            var rm = game.GetType("RoundManager");
            // PlayRandomClip(audioSource, clipsArray, randomize, oneShotVolume, audibleNoiseID, maxIndex = 1000)
            var clip6 = mod.ImportReference(rm.Methods.First(m => m.Name == "PlayRandomClip" && m.Parameters.Count == 6));

            int n = 0;
            foreach (var t in mod.GetTypes())
            foreach (var m in t.Methods.Where(x => x.HasBody))
            {
                var il = m.Body.GetILProcessor();
                foreach (var ins in m.Body.Instructions.ToList())
                {
                    if ((ins.OpCode != OpCodes.Call && ins.OpCode != OpCodes.Callvirt) || !(ins.Operand is MethodReference r)) continue;
                    if (r.DeclaringType.FullName == "RoundManager" && r.Name == "PlayRandomClip" && r.Parameters.Count == 5)
                    {
                        // the old method picked from the whole array; maxIndex = 1000 does the same for any array under 1000 clips
                        il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4, 1000));
                        ins.Operand = clip6; n++;
                    }
                }
            }
            if (n > 0) log.LogDebug($"{n} v81 call fixes in HoarderBugUseItems.");
            return n;
        }
    }
}
