// Diversity v81 Patch: the v81 fixes made to Diversity's code (in the cached copy).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; Diversity is
// IntegrityChaos's, under CC BY-NC-SA 4.0, and isn't included).
using System.Linq;
using BepInEx.Logging;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace DiversityV81Patch
{
    /// <summary>The v81 fixes. Each one swaps a call v81 removed for its v81 replacement, with the same effect.</summary>
    public static partial class Fixes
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
