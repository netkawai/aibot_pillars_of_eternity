using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class FindField {
    static void Main(string[] args) {
        var asm = AssemblyDefinition.ReadAssembly(args[0]);
        string needle = args[1];
        foreach (var t in asm.MainModule.Types.SelectMany(AllTypes)) {
            foreach (var m in t.Methods) {
                if (!m.HasBody) continue;
                bool hit = false;
                foreach (var i in m.Body.Instructions) {
                    if ((i.OpCode == OpCodes.Ldfld || i.OpCode == OpCodes.Stfld || i.OpCode == OpCodes.Ldsfld || i.OpCode == OpCodes.Stsfld) && i.Operand is FieldReference) {
                        var fr = (FieldReference)i.Operand;
                        if (fr.Name.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0) { hit = true; break; }
                    }
                }
                if (hit) Console.WriteLine(t.FullName + " :: " + m.FullName);
            }
        }
    }
    static IEnumerable<TypeDefinition> AllTypes(TypeDefinition t) {
        yield return t;
        foreach (var n in t.NestedTypes) foreach (var x in AllTypes(n)) yield return x;
    }
}
