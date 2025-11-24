using AssetShards;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace ThermalAlignFix
{
    [BepInPlugin("Dinorush." + MODNAME, MODNAME, "1.0.0")]
    internal sealed class EntryPoint : BasePlugin
    {
        public const string MODNAME = "ThermalAlignFix";

        public override void Load()
        {
            new Harmony(MODNAME).PatchAll();
            Log.LogMessage("Loaded " + MODNAME);
        }
    }
}