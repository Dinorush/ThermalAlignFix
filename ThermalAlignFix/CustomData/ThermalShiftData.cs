using System.Collections.Generic;
using UnityEngine;

namespace ThermalAlignFix.CustomData
{
    public sealed class ThermalShiftData
    {
        public static readonly List<ThermalShiftData> VanillaData = new()
        {
            new()
            {
                Model = "Assets/AssetPrefabs/Items/Gear/Parts/Sights/Sight_10_t.prefab",
                ThermalChild = "Sight_10_Thermal",
                LocalPosition = new Vector3(0, 0.0397f, -0.03585f)
            },
            new()
            {
                Model = "Assets/AssetPrefabs/Items/Gear/Parts/Sights/Sight_19_t.prefab",
                ThermalChild = "Sight_19_Thermal",
                LocalPosition = new Vector3(0, -0.001f, -0.01387f)
            }
        };

        public string Model { get; set; } = string.Empty;
        public string ThermalChild { get; set; } = string.Empty;
        public Vector3 LocalPosition { get; set; } = Vector3.zero;
    }
}
