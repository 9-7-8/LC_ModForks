// VoodooEnemy v81 Patch: the v81 fixes made to VoodooEnemy's code (in the cached copy).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; VoodooEnemy is
// its creator's, has no licence, and isn't included).
using System.IO;
using System.Linq;
using BepInEx.Logging;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace VoodooEnemyV81Patch
{
    /// <summary>The v81 fixes. Each swaps a call v81 removed for its v81 replacement with the same effect: v81 gave four
    /// game methods extra optional parameters (C# fills those in when a mod is compiled, so an old DLL asks for the old
    /// signature, which no longer exists), and renamed one.</summary>
    public static class Fixes
    {
        public static int Apply(ModuleDefinition mod, IAssemblyResolver resolver, string originalFolder, ManualLogSource log)
        {
            var gameRef = mod.AssemblyReferences.First(a => a.Name == "Assembly-CSharp");
            var game = resolver.Resolve(gameRef).MainModule;
            var enemyAI = game.GetType("EnemyAI");
            var pcb = game.GetType("GameNetcodeStuff.PlayerControllerB");
            var rm = game.GetType("RoundManager");
            // TargetClosestPlayer(bufferDistance, requireLineOfSight, viewWidth, doGroundCast = false, requirePath = false, checkForMineshaftStartTile = true)
            var target6 = mod.ImportReference(enemyAI.Methods.First(m => m.Name == "TargetClosestPlayer" && m.Parameters.Count == 6));
            // HasLineOfSightToPosition(pos, width, range, proximityAwareness, layerMask = -1)
            var los5 = mod.ImportReference(pcb.Methods.First(m => m.Name == "HasLineOfSightToPosition" && m.Parameters.Count == 5));
            // PlayRandomClip(audioSource, clipsArray, randomize, oneShotVolume, audibleNoiseID, maxIndex = 1000)
            var clip6 = mod.ImportReference(rm.Methods.First(m => m.Name == "PlayRandomClip" && m.Parameters.Count == 6));
            // DropAllHeldItemsAndSync() is gone; v81's DropAllHeldItemsAndSyncNonexact() does what it did: drop everything
            // here, then tell the other players to drop it too (on their side, from where they see the player).
            var drop = mod.ImportReference(pcb.Methods.First(m => m.Name == "DropAllHeldItemsAndSyncNonexact" && m.Parameters.Count == 0));
            string location = Path.Combine(originalFolder, Patcher.DllName);

            int n = 0;
            foreach (var t in mod.GetTypes())
            foreach (var m in t.Methods.Where(x => x.HasBody))
            {
                var il = m.Body.GetILProcessor();
                foreach (var ins in m.Body.Instructions.ToList())
                {
                    if ((ins.OpCode != OpCodes.Call && ins.OpCode != OpCodes.Callvirt) || !(ins.Operand is MethodReference r)) continue;
                    string owner = r.DeclaringType.FullName;
                    if (owner == "EnemyAI" && r.Name == "TargetClosestPlayer" && r.Parameters.Count == 3)
                    {
                        il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_0));
                        il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_0));
                        il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_1));
                        ins.Operand = target6; n++;
                    }
                    else if (owner == "GameNetcodeStuff.PlayerControllerB" && r.Name == "HasLineOfSightToPosition" && r.Parameters.Count == 4)
                    {
                        il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_M1));
                        ins.Operand = los5; n++;
                    }
                    else if (owner == "RoundManager" && r.Name == "PlayRandomClip" && r.Parameters.Count == 5)
                    {
                        il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4, 1000));
                        ins.Operand = clip6; n++;
                    }
                    else if (owner == "GameNetcodeStuff.PlayerControllerB" && r.Name == "DropAllHeldItemsAndSync" && r.Parameters.Count == 0)
                    {
                        ins.Operand = drop; n++;
                    }
                    else if (t.FullName == "VoodooEnemy.Assets" && owner == "System.Reflection.Assembly" && r.Name == "get_Location")
                    {
                        // The copy runs from BepInEx/cache, but its asset bundle ("modassets") is next to the original DLL:
                        // Assembly.GetExecutingAssembly().Location becomes the original DLL's path.
                        il.InsertBefore(ins, il.Create(OpCodes.Pop));
                        ins.OpCode = OpCodes.Ldstr;
                        ins.Operand = location;
                        // not counted: only needed when the copy is made for one of the fixes above
                    }
                }
            }
            if (n > 0) log.LogDebug($"{n} v81 call fixes in VoodooEnemy.");
            return n;
        }
    }
}
