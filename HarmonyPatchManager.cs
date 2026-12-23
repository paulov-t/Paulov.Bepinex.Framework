using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Linq;
using System.Reflection;

namespace Paulov.Bepinex.Framework;

/// <summary>
/// Applies <see cref="IPaulovHarmonyPatch"/> patches found by an <see cref="IPatchProvider"/>.
/// Works the same under BepInEx 6 IL2CPP: HarmonyX detours the interop method that backs the
/// Il2Cpp proxy, so patch targets must be methods that actually exist in the generated interop
/// assemblies (stripped, inlined or shared bodies cannot be patched reliably).
/// </summary>
public class HarmonyPatchManager
{
    private readonly ManualLogSource _logger;
    private readonly IPatchProvider _patchProvider;
    private readonly Harmony _harmony;

    public HarmonyPatchManager(string managerName, IPatchProvider patchProvider = null)
    {
        _logger = Logger.CreateLogSource(managerName ?? GetType().Name);
        _patchProvider = patchProvider ?? new ReflectionPatchProvider();
        _harmony = new Harmony(Plugin.PluginGuid);
    }

    public int EnableAll()
    {
        if (_patchProvider == null)
        {
            _logger.LogError($"{nameof(HarmonyPatchManager)}: No patch provider set. Patches will not be applied.");
            return 0;
        }

        return _patchProvider.GetPatches().Sum(ApplyPatches);
    }

    public int DisableAll()
    {
        int patchesRemoved = 0;
        foreach (MethodBase patch in _harmony.GetPatchedMethods().ToArray())
        {
            try
            {
                _harmony.Unpatch(patch, HarmonyPatchType.All, _harmony.Id);
                patchesRemoved++;
            }
            catch (Exception e)
            {
                _logger.LogError($"Failed to unpatch {patch.Name}: {e}");
            }
        }

        return patchesRemoved;
    }

    private int ApplyPatches(IPaulovHarmonyPatch patch)
    {
        int patchesApplied = 0;

        foreach (MethodBase method in patch.GetMethodsToPatch())
        {
            if (method == null)
            {
                _logger.LogWarning($"{patch.GetType().Name}: a patch target resolved to null, skipping it.");
                continue;
            }

            try
            {
                _ = _harmony.Patch(method, patch.GetPrefixMethod(), patch.GetPostfixMethod(),
                    patch.GetTranspilerMethod(), patch.GetFinalizerMethod(), patch.GetILManipulatorMethod());
                patchesApplied++;
            }
            catch (Exception e)
            {
                _logger.LogError($"{patch.GetType().Name}: failed to patch {method.Name}: {e}");
            }
        }

        return patchesApplied;
    }
}
