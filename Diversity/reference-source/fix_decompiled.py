"""python -I tools/fix_decompiled.py <source dir>
Turns ILSpy's output for Diversity into C# that compiles again. Only mechanical, meaning-preserving rewrites of
decompiler artefacts; real fixes for v81 are made by hand in the source and listed in CHANGELOG.md.
Safe to run more than once."""
import os, re, sys

root = sys.argv[1]
rules = [
    # ((T)(ref x)).Member  ->  x.Member
    (re.compile(r"\(\([A-Za-z0-9_.<>]+\)\(ref ([A-Za-z0-9_]+)\)\)"), r"\1"),
    # T.op_Implicit(expr)  ->  (expr): every one of these is an implicit conversion C# applies by itself
    (re.compile(r"\b[A-Z][A-Za-z0-9_]*\.op_Implicit\("), "("),
    # v._002Ector(args);  ->  v = new(args);   (struct constructor call on a local)
    (re.compile(r"\b([A-Za-z_][A-Za-z0-9_]*)\._002Ector\("), r"\1 = new("),
    # Netcode's marker structs are nested in FastBufferWriter
    (re.compile(r"(?<![.\w])(ForPrimitives|ForNetworkSerializable|ForEnums|ForStructs|ForFixedStrings|ForGeneric)\b"), r"FastBufferWriter.\1"),
    (re.compile(r"(?<![.\w])MovementActions\b"), "PlayerActions.MovementActions"),
    # the class DiversityDungeonGen lives in a namespace of the same name
    (re.compile(r"(?<![.\w])DiversityDungeonGen\.(Instance|WaitCoroutine|generating)\b"), r"global::DiversityDungeonGen.DiversityDungeonGen.\1"),
    # out-parameters the decompiler printed as ref
    (re.compile(r"\b(TryGetComponent<[^>]+>|ReadValueSafe(?:<[^>]+>)?|ReadValueBitPacked|ReadValue(?:<[^>]+>)?)\(([^;]*?)\bref "), r"\1(\2out "),
    # ((BaseUnityPlugin)this).Logger  ->  Logger
    (re.compile(r"\(\(BaseUnityPlugin\)this\)\.Logger"), "Logger"),
]
ALIASES = ["using Object = UnityEngine.Object;", "using Random = UnityEngine.Random;"]
changed = 0
for r, _, fs in os.walk(root):
    for f in fs:
        if not f.endswith(".cs"):
            continue
        p = os.path.join(r, f)
        s0 = s = open(p, encoding="utf-8-sig").read()
        for pat, rep in rules:
            s = pat.sub(rep, s)
        s = s.replace("FastBufferWriter.FastBufferWriter.", "FastBufferWriter.")
        if "using UnityEngine;" in s:
            for a in ALIASES:
                name = a.split()[1]
                if a not in s and re.search(rf"(?<![.\w]){name}\b", s):
                    s = s.replace("using UnityEngine;", "using UnityEngine;\n" + a, 1)
        if f == "ContentLoader.cs" and "using Resources =" not in s:
            s = s.replace("using UnityEngine;", "using UnityEngine;\nusing Resources = DiversityRemastered.Properties.Resources;", 1)
        if s != s0:
            open(p, "w", encoding="utf-8", newline="").write(s)
            changed += 1
print(changed, "files changed")
