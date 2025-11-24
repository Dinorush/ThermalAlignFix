using GameData;
using Gear;
using HarmonyLib;
using UnityEngine;

namespace ThermalAlignFix
{
    [HarmonyPatch(typeof(GearPartSpawner))]
    internal static class GearBuilderPatch
    {
        private const string PrecisionName = "Assets/AssetPrefabs/Items/Gear/Parts/Sights/Sight_10_t.prefab";
        private const string PrecisionThermal = "Sight_10_Thermal";
        private const string PDWName = "Assets/AssetPrefabs/Items/Gear/Parts/Sights/Sight_19_t.prefab";
        private const string PDWThermal = "Sight_19_Thermal";

        [HarmonyPatch(nameof(GearPartSpawner.OnPartIsLoaded))]
        [HarmonyPostfix]
        private static void OnPartLoaded(eGearComponent type, GameObject part, GearPartGeneralData general)
        {
            if (type != eGearComponent.SightPart) return;

            if (general.Model == PrecisionName)
            {
                var thermal = part.transform.FindChild(PrecisionThermal);
                if (thermal == null) return;

                var pos = thermal.localPosition;
                pos.x = 0;
                pos.y = 0.0397f;
                thermal.localPosition = pos;
            }
            else if (general.Model == PDWName)
            {
                var thermal = part.transform.FindChild(PDWThermal);
                if (thermal == null) return;

                var pos = thermal.localPosition;
                pos.y = -0.001f;
                thermal.localPosition = pos;
            }
        }
    }
}
