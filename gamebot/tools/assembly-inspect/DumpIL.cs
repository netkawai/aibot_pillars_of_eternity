using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class DumpIL {
    static void Main(string[] args) {
        var asm = AssemblyDefinition.ReadAssembly(args[0]);
        string mode = args[1];
        if (mode == "type") {
            string name = args[2];
            foreach (var t in asm.MainModule.Types.SelectMany(AllTypes)) {
                if (t.FullName.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0) {
                    Console.WriteLine("=== TYPE " + t.FullName + " ===");
                    if (t.IsEnum) {
                        foreach (var f in t.Fields) Console.WriteLine("  FIELD " + f.Name + " = " + f.Constant);
                    } else {
                        foreach (var f in t.Fields) Console.WriteLine("  FIELD " + f.FieldType.FullName + " " + f.Name);
                        foreach (var p in t.Properties) Console.WriteLine("  PROP " + p.PropertyType.FullName + " " + p.Name);
                    }
                    foreach (var m in t.Methods) {
                        Console.WriteLine("  --- METHOD " + m.FullName);
                        if (m.HasBody) DumpBody(m.Body);
                    }
                }
            }
        } else if (mode == "str") {
            string needle = args[2];
            foreach (var t in asm.MainModule.Types.SelectMany(AllTypes)) {
                foreach (var m in t.Methods) {
                    if (!m.HasBody) continue;
                    foreach (var i in m.Body.Instructions) {
                        if (i.OpCode == OpCodes.Ldstr && i.Operand is string && ((string)i.Operand).IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0) {
                            Console.WriteLine(t.FullName + " :: " + m.Name + " :: " + i.Operand);
                        }
                    }
                }
            }
        } else if (mode == "meth") {
            string needle = args[2];
            foreach (var t in asm.MainModule.Types.SelectMany(AllTypes)) {
                foreach (var m in t.Methods) {
                    if (m.FullName.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0 && m.HasBody) {
                        Console.WriteLine("=== " + m.FullName);
                        DumpBody(m.Body);
                    }
                }
            }
        }
    }
    static IEnumerable<TypeDefinition> AllTypes(TypeDefinition t) {
        yield return t;
        foreach (var n in t.NestedTypes) foreach (var x in AllTypes(n)) yield return x;
    }
    static void DumpBody(MethodBody b) {
        foreach (var v in b.Variables) Console.WriteLine("    LOCAL " + v.Index + " " + v.VariableType.FullName);
        foreach (var i in b.Instructions) {
            string op = i.Operand == null ? "" : (i.Operand is string ? "\"" + i.Operand + "\"" : i.Operand.ToString());
            Console.WriteLine("    IL_" + i.Offset.ToString("X4") + ": " + i.OpCode.Name + " " + op);
        }
    }
}
