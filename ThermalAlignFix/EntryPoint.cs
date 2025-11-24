using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using ThermalAlignFix.CustomData;
using ThermalAlignFix.Dependencies;

namespace ThermalAlignFix
{
    [BepInPlugin("Dinorush." + MODNAME, MODNAME, "1.0.0")]
    [BepInDependency("dev.gtfomodding.gtfo-api", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(MTFOWrapper.PLUGIN_GUID, BepInDependency.DependencyFlags.SoftDependency)]
    internal sealed class EntryPoint : BasePlugin
    {
        public const string MODNAME = "ThermalAlignFix";

        public override void Load()
        {
            ThermalShiftManager.Init();
            new Harmony(MODNAME).PatchAll();
            Log.LogMessage("Loaded " + MODNAME);
        }
    }
}