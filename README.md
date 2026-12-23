# Paulov's BepInEx Framework

A small library that can be used to quickly create BepInEx 6 IL2CPP plugins for Unity games.

[![Nuget][nuget-shield]][nuget-url]
[![Contributors][contributors-shield]][contributors-url]

## About The Project

This project is designed to allow developers to quickly create BepInEx 6 IL2CPP plugins for Unity games. It provides a simple way to collect the patches in your plugin and apply them through Harmony.

It targets `net10.0` and references `BepInEx.Unity.IL2CPP` 6.0.0-be.94, the BepInEx 6 build used by the SPT 5.x client.

## Installation

- Use the NuGet package manager to install the [NuGet Package](https://www.nuget.org/packages/Paulov.Bepinex.Framework) into your project `dotnet add package Paulov.Bepinex.Framework`

## Usage

- Ensure that `Paulov.Bepinex.Framework.dll` is in the game's `BepInEx/plugins` folder (or your plugin's own folder)
- Create a new class that inherits from `IPaulovHarmonyPatch` or `NullPaulovHarmonyPatch`
- Patch your desired method using the correct method (i.e. Prefix, Postfix, etc.)
- Create a `PatchProvider` class that inherits `IPatchProvider` like so:

```csharp
public class LocalPatchProvider : IPatchProvider
{
    public IEnumerable<IPaulovHarmonyPatch> GetPatches()
    {
        IOrderedEnumerable<Type> assemblyTypes = GetType().Assembly.GetTypes().OrderBy(x => x.Name);
        foreach (Type type in assemblyTypes)
        {
            if (type.GetInterface(nameof(IPaulovHarmonyPatch)) is null) continue;
            yield return (IPaulovHarmonyPatch)Activator.CreateInstance(type);
        }
    }
}
```

- In your plugin class, override `Load()`, instantiate the `HarmonyPatchManager` class and call the `EnableAll` method:

```csharp
using BepInEx;
using BepInEx.Unity.IL2CPP;

[BepInPlugin("com.example.myplugin", "My Plugin", "1.0.0")]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        var harmonyPatchManager = new Paulov.Bepinex.Framework.HarmonyPatchManager("Paulov's Main Harmony Manager");
        harmonyPatchManager.EnableAll();
    }
}
```

`DisableAll()` unpatches everything the manager applied.

## IL2CPP notes

- Game types come from the interop assemblies that BepInEx generates at startup (`BepInEx/interop`), so patch targets must be methods that exist there.
- Methods that were inlined, stripped, or share a native body with other methods cannot be patched reliably. Check the BepInEx log - Il2CppInterop reports how many methods fall into each group.
- Prefix/postfix/transpiler signatures follow normal Harmony rules, but parameters and return values of Il2Cpp types are interop proxies.

## Learn about Harmony Patching

To learn more about patching using Harmony, visit the [Harmony Wiki](https://harmony.pardeike.net/articles/patching.html)

## License

Distributed under the Creative Commons Attribution-NonCommercial-NoDerivatives 4.0 International Public License. See [LICENSE](LICENSE.md) for more information.


<!-- MARKDOWN LINKS & IMAGES -->
[nuget-shield]: https://img.shields.io/nuget/v/Paulov.Bepinex.Framework?style=for-the-badge

[nuget-url]: https://www.nuget.org/packages/Paulov.Bepinex.Framework

[contributors-shield]: https://img.shields.io/github/contributors/paulov-t/Paulov.Bepinex.Framework.svg?style=for-the-badge

[contributors-url]: https://github.com/paulov-t/Paulov.Bepinex.Framework/graphs/contributors
