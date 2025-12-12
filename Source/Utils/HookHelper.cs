using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using System.Reflection;

namespace Celeste.Mod.LozenTestMod.Utils;

internal static class DetourContextHelper {
    public static IDisposable Use(string ID = "LozenTestMod", int? priority = null, IEnumerable<string>? Before = null, IEnumerable<string>? After = null) {
        return new DetourConfigContext(new DetourConfig(ID, priority, Before, After)).Use();
    }

    public static DetourConfig Create(string ID = "LozenTestMod", int? priority = null, IEnumerable<string>? Before = null, IEnumerable<string>? After = null) {
        return new DetourConfig(ID, priority, Before, After);
    }

}
internal static class HookHelper {

    private static readonly List<ILHook> ILHooks = new();

    public static void Unload() {
        foreach (ILHook il in ILHooks) {
            il.Dispose();
        }

        ILHooks.Clear();
    }

    public static void ILHook(this MethodBase from, ILContext.Manipulator manipulator) {
        ILHooks.Add(new ILHook(from, manipulator));
    }

    public static void ILHook(this MethodBase from, Action<ILCursor, ILContext> manipulator) {
        from.ILHook(il => {
            ILCursor ilCursor = new(il);
            manipulator(ilCursor, il);
        });
    }

    public static void HookBefore<T>(this MethodBase methodInfo, Action<T> action) {
        methodInfo.ILHook((cursor, _) => {
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(action);
        });
    }

    public static void HookBefore(this MethodBase methodInfo, Action action) {
        methodInfo.ILHook((cursor, _) => {
            cursor.EmitDelegate(action);
        });
    }

    public static void HookAfter<T>(this MethodBase methodInfo, Action<T> action) {
        methodInfo.ILHook((cursor, _) => {
            while (cursor.TryGotoNext(MoveType.AfterLabel, i => i.OpCode == OpCodes.Ret)) {
                cursor.Emit(OpCodes.Ldarg_0);
                cursor.EmitDelegate(action);
                cursor.Index++;
            }
        });
    }

    public static void HookAfter(this MethodBase methodInfo, Action action) {
        methodInfo.ILHook((cursor, _) => {
            while (cursor.TryGotoNext(MoveType.AfterLabel, i => i.OpCode == OpCodes.Ret)) {
                cursor.EmitDelegate(action);
                cursor.Index++;
            }
        });
    }

    public static void SkipMethod(Type conditionType, string conditionMethodName, string methodName, params Type[] types) {
        foreach (Type type in types) {
            if (type?.GetMethodInfo(methodName) is { } method) {
                SkipMethod(conditionType, conditionMethodName, method);
            }
        }
    }

    public static void SkipMethod(Type conditionType, string conditionMethodName, params MethodInfo[] methodInfos) {
        foreach (MethodInfo methodInfo in methodInfos) {
            methodInfo.ILHook(il => {
                ILCursor ilCursor = new(il);
                Instruction start = ilCursor.Next;
                ilCursor.Emit(OpCodes.Call, conditionType.GetMethodInfo(conditionMethodName));
                ilCursor.Emit(OpCodes.Brfalse, start).Emit(OpCodes.Ret);
            });
        }
    }
    public static ILHook ManualAppliedILHook(this MethodBase from, ILContext.Manipulator manipulator) {
        return new ILHook(from, manipulator, applyByDefault: false);
    }
    public static ILHook ManualAppliedILHook(this MethodBase from, ILContext.Manipulator manipulator, DetourConfig config) {
        return new ILHook(from, manipulator, config, applyByDefault: false);
    }
}