using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace Paulov.Bepinex.Framework;

/// <summary>
/// Finds every concrete <see cref="IPaulovHarmonyPatch"/> in the assembly that constructed the provider.
/// </summary>
public class ReflectionPatchProvider : IPatchProvider
{
    public IEnumerable<IPaulovHarmonyPatch> GetPatches()
    {
        Assembly callingAssembly = FindCallingAssembly();
        if (callingAssembly == null)
            throw new InvalidOperationException("Could not find calling assembly.");

        return GetLoadableTypes(callingAssembly)
            .Where(type => type is { IsClass: true, IsAbstract: false }
                           && typeof(IPaulovHarmonyPatch).IsAssignableFrom(type)
                           && type.GetConstructor(Type.EmptyTypes) != null)
            .OrderBy(type => type.Name)
            .Select(type => Activator.CreateInstance(type) as IPaulovHarmonyPatch)
            .Where(patch => patch != null);
    }

    private Assembly FindCallingAssembly()
    {
        Assembly thisAssembly = GetType().Assembly;
        StackTrace stackTrace = new();

        for (int i = 0; i < stackTrace.FrameCount; i++)
        {
            Assembly frameAssembly = stackTrace.GetFrame(i)?.GetMethod()?.DeclaringType?.Assembly;
            if (frameAssembly == null || frameAssembly == thisAssembly)
                continue;

            return frameAssembly;
        }

        return null;
    }

    /// <summary>
    /// IL2CPP interop assemblies can fail to load individual types; keep the ones that did load.
    /// </summary>
    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            return e.Types.Where(type => type != null);
        }
    }
}
