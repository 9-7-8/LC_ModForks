// Diversity v81 Fork patcher. Takes Diversity 3.1.0's own compiled DLL and makes only the v81 fixes, so everything else
// is byte-for-byte their code.
//   ilpatch check <dll> <managed dir> [<more dirs>...]        list every game/Netcode member it uses that v81 doesn't have
//   ilpatch patch <in dll> <out dll> <managed dir> [<more dirs>...]
using Mono.Cecil;
using Mono.Cecil.Cil;

var mode = args[0];
var resolver = new DefaultAssemblyResolver();
foreach (var d in args.Skip(mode == "check" ? 2 : 3)) resolver.AddSearchDirectory(d);
var input = args[1];
var asm = AssemblyDefinition.ReadAssembly(input, new ReaderParameters { AssemblyResolver = resolver, ReadWrite = false, InMemory = true });
var mod = asm.MainModule;

if (mode == "check")
{
    var missing = new SortedSet<string>();
    foreach (var t in mod.GetTypes())
    foreach (var m in t.Methods.Where(m => m.HasBody))
    foreach (var ins in m.Body.Instructions)
    {
        if (ins.Operand is MemberReference mr && mr is not TypeDefinition && mr is not MethodDefinition && mr is not FieldDefinition)
        {
            string scope = mr.DeclaringType?.Scope?.Name ?? "";
            if (!(scope.StartsWith("Assembly-CSharp") || scope.StartsWith("Unity.Netcode") || scope.StartsWith("UnityEngine") || scope.StartsWith("Unity.")))
                continue;
            object? r = null;
            try { r = mr switch { MethodReference x => x.Resolve(), FieldReference x => x.Resolve(), TypeReference x => x.Resolve(), _ => (object?)"" }; }
            catch { }
            if (r == null) missing.Add($"{mr.FullName}   (used in {t.Name}.{m.Name})");
        }
    }
    Console.WriteLine(missing.Count + " missing in this game version");
    foreach (var s in missing) Console.WriteLine("  " + s);
    return;
}

var output = args[2];
var game = mod.AssemblyReferences.First(a => a.Name == "Assembly-CSharp");
var gameAsm = resolver.Resolve(game).MainModule;
int fixes = 0;

// 1. SpawnableEnemyWithRarity has no parameterless constructor in v81. `new X()` + field stores becomes
//    `new X(null, 0)` + the same field stores, so the result is identical.
var sewr = gameAsm.GetType("SpawnableEnemyWithRarity");
var ctor2 = mod.ImportReference(sewr.Methods.First(m => m.IsConstructor && m.Parameters.Count == 2));
// 2. PlayerControllerB.DropAllHeldItemsServerRpc is gone; the owner now calls DropAllHeldItemsAndSyncNonexact.
var pcb = gameAsm.GetType("GameNetcodeStuff.PlayerControllerB");
var dropNew = mod.ImportReference(pcb.Methods.First(m => m.Name == "DropAllHeldItemsAndSyncNonexact"));

// 3. v81 added a last optional parameter to KillPlayer (bool setOverrideDropItems = false) and to
//    HasLineOfSightToPosition (int layerMask = -1). Old calls get that default pushed and point at the new method.
var kill6 = mod.ImportReference(pcb.Methods.First(m => m.Name == "KillPlayer" && m.Parameters.Count == 6));
var los5 = mod.ImportReference(pcb.Methods.First(m => m.Name == "HasLineOfSightToPosition" && m.Parameters.Count == 5));

foreach (var t in mod.GetTypes())
foreach (var m in t.Methods.Where(m => m.HasBody))
{
    var il = m.Body.GetILProcessor();
    foreach (var ins in m.Body.Instructions.ToList())
    {
        if ((ins.OpCode == OpCodes.Call || ins.OpCode == OpCodes.Callvirt) && ins.Operand is MethodReference r && r.DeclaringType.Name == "PlayerControllerB")
        {
            if (r.Name == "KillPlayer" && r.Parameters.Count == 5)
            {
                il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_0));
                ins.Operand = kill6;
                fixes++; Console.WriteLine($"fixed KillPlayer in {t.Name}.{m.Name}");
            }
            else if (r.Name == "HasLineOfSightToPosition" && r.Parameters.Count == 4)
            {
                il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_M1));
                ins.Operand = los5;
                fixes++; Console.WriteLine($"fixed HasLineOfSightToPosition in {t.Name}.{m.Name}");
            }
        }
    }
}

foreach (var t in mod.GetTypes())
foreach (var m in t.Methods.Where(m => m.HasBody))
{
    var il = m.Body.GetILProcessor();
    foreach (var ins in m.Body.Instructions.ToList())
    {
        if (ins.OpCode == OpCodes.Newobj && ins.Operand is MethodReference c && c.DeclaringType.FullName == "SpawnableEnemyWithRarity" && c.Parameters.Count == 0)
        {
            il.InsertBefore(ins, il.Create(OpCodes.Ldnull));
            il.InsertBefore(ins, il.Create(OpCodes.Ldc_I4_0));
            ins.Operand = ctor2;
            fixes++; Console.WriteLine($"fixed new SpawnableEnemyWithRarity() in {t.Name}.{m.Name}");
        }
        if ((ins.OpCode == OpCodes.Call || ins.OpCode == OpCodes.Callvirt) && ins.Operand is MethodReference d && d.Name == "DropAllHeldItemsServerRpc" && d.DeclaringType.Name == "PlayerControllerB")
        {
            ins.Operand = dropNew;
            fixes++; Console.WriteLine($"fixed DropAllHeldItemsServerRpc in {t.Name}.{m.Name}");
        }
    }
}

// 4. Same plugin GUID, higher version and its own name, so BepInEx loads this and skips the original if both are installed.
var plugin = mod.GetType("DiversityRemastered.Diversity");
var attr = plugin.CustomAttributes.First(a => a.AttributeType.Name == "BepInPlugin");
var strType = mod.TypeSystem.String;
attr.ConstructorArguments[1] = new CustomAttributeArgument(strType, "Diversity v81 Fork");
attr.ConstructorArguments[2] = new CustomAttributeArgument(strType, "81.0.0");
fixes++;

asm.Write(output);
Console.WriteLine($"{fixes} fixes written to {output}");
