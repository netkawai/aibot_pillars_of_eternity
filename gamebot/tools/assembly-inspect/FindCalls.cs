using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class FindCalls {
    static void Main(string[] args) {
        var asm = AssemblyDefinition.ReadAssembly(args[0]);
        string needle = args[1];
        foreach (var t in asm.MainModule.Types.SelectMany(AllTypes)) {
            foreach (var m in t.Methods) {
                if (!m.HasBody) continue;
                foreach (var i in m.Body.Instructions) {
                    if ((i.OpCode == OpCodes.Call || i.OpCode == OpCodes.Callvirt) && i.Operand is MethodReference) {
                        var mr = (MethodReference)i.Operand;
                        if (mr.FullName.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0) {
                            Console.WriteLine(t.FullName + " :: " + m.FullName + " :: " + mr.FullName);
                        }
                    }
                }
            }
        }
    }
    static IEnumerable<TypeDefinition> AllTypes(TypeDefinition t) {
        yield return t;
        foreach (var n in t.NestedTypes) foreach (var x in AllTypes(n)) yield return x;
    }
}
