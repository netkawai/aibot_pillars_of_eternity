using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class DumpAch {
    static void Main(string[] args) {
        var asm = AssemblyDefinition.ReadAssembly(args[0]);
        string filter = args.Length > 1 ? args[1] : "Achievement";
        foreach (var t in asm.MainModule.Types.SelectMany(AllTypes)) {
            bool nameHit = t.FullName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
            bool anyMethod = t.Methods.Any(m => m.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);
            if (nameHit || anyMethod) {
                Console.WriteLine("TYPE " + t.FullName);
                foreach (var m in t.Methods) {
                    if (nameHit || m.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0) {
                        Console.WriteLine("  METHOD " + m.FullName);
                    }
                }
            }
        }
    }
    static System.Collections.Generic.IEnumerable<TypeDefinition> AllTypes(TypeDefinition t) {
        yield return t;
        foreach (var n in t.NestedTypes) foreach (var x in AllTypes(n)) yield return x;
    }
}
