using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Verse;
using UnitedFront.Comps;

namespace UnitedFront.Harmony
{
    [HarmonyPatch(typeof(Widgets), nameof(Widgets.DrawTextureFitted), new[] { typeof(Rect), typeof(Texture), typeof(float), typeof(float) })]
    public static class HarmonyPatch_WidgetsDrawTextureFitted
    {
        private static Dictionary<Texture, Material> iconMaterials;

        public static bool Prefix(Rect outerRect, Texture tex, float scale, float alpha)
        {
            if (tex == null) return true;

            iconMaterials ??= BuildIconMaterials();
            if (!iconMaterials.TryGetValue(tex, out Material mat)) return true;

            Widgets.DrawTextureFitted(outerRect, tex, scale, mat, alpha);
            return false;
        }

        private static Dictionary<Texture, Material> BuildIconMaterials()
        {
            Dictionary<Texture, Material> map = new Dictionary<Texture, Material>();
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.uiIcon == null || def.uiIconMaterial == null) continue;
                if (def.GetCompProperties<CompProperties_ColorMarker>() == null) continue;
                map[def.uiIcon] = def.uiIconMaterial;
            }
            return map;
        }
    }
}