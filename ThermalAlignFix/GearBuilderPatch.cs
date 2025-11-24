using GameData;
using Gear;
using HarmonyLib;
using ThermalAlignFix.CustomData;
using UnityEngine;

namespace ThermalAlignFix
{
    [HarmonyPatch(typeof(GearPartSpawner))]
    internal static class GearBuilderPatch
    {
        [HarmonyPatch(nameof(GearPartSpawner.OnPartIsLoaded))]
        [HarmonyPostfix]
        private static void OnPartLoaded(eGearComponent type, GameObject part, GearPartGeneralData general)
        {
            if (type != eGearComponent.SightPart) return;

            if (ThermalShiftManager.TryGetData(general.Model, out var data))
            {
                var thermal = part.transform.FindChild(data.ThermalChild);
                if (thermal == null)
                {
                    DinoLogger.Warning($"Unable to find thermal child {data.ThermalChild} under model {data.Model}");
                    return;
                }

                thermal.localPosition = data.LocalPosition;
            }
        }
    }
}
