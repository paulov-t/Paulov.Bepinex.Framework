using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace Paulov.Bepinex.Framework;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class Plugin : BasePlugin
{
    public const string PluginGuid = "Paulov.Bepinex.Framework";
    public const string PluginName = "Paulov.Bepinex.Framework";
    public const string PluginVersion = "2027.0.0.1";

    internal static ManualLogSource Logger;

    public override void Load()
    {
        Logger = Log;
        Logger.LogInfo($"{PluginName} {PluginVersion} loaded on IL2CPP");
    }
}
