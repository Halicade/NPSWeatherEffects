using System.Collections.Generic;
using Verse;

namespace NPSWeather;

public static class TerrainTagUtil
{

    public static void InitializeTerrainTags() {
        RimWorld.TerrainDefOf.Soil.NpsCanBePacked = true;
        RimWorld.TerrainDefOf.Sand.NpsCanBePacked = true;
        List<TerrainDef> allTerrains = DefDatabase<TerrainDef>.AllDefsListForReading;

        foreach (var terrain in allTerrains) {
            if (terrain.HasTag("NPS_Water") || terrain.IsWater) {
                terrain.NpsWater = true;
            }

            if (terrain.HasTag("NPS_DeepWater")) {
                terrain.NpsDeepWater = true;
            }


            if (terrain.HasTag("Lava") || terrain.HasTag("TKKN_Lava")) {
                terrain.NpsIsLava = true;
            }

            if (terrain.smoothedTerrain != null) {
                terrain.NpsCanBePacked = true;
            }

            if (terrain.temporary) {

                if (terrain.HasTag("NPS_River")) {
                    terrain.NpsRiver = true;
                }
            }

            TerrainWeatherReactions weatherExtension = reverseGetModExtension(terrain);
            if (weatherExtension != null) {
                if (weatherExtension.temperatureAdjust != 0) {
                    terrain.NpsAmbientTempReaction =  weatherExtension.temperatureAdjust;
                }

                if (weatherExtension.freezeTerrain?.temporary == false) {
                    Log.Error(
                        $"NPSWeatherEffects: Terrain {terrain} has an extension indicating {weatherExtension.freezeTerrain} is a freeze terrain. But it is not temporary.");
                }

                if (weatherExtension.tideTerrain is { } tideTerrain) {
                    if (!tideTerrain.HasTag("NPS_Tide")) {
                        Log.Error(
                            $"NPSWeatherEffects: Terrain {terrain} has an extension indicating {weatherExtension.tideTerrain} is a tide terrain. But it does not have the \"NPS_Tide\" tag.");
                    }

                    if (!tideTerrain.temporary) {
                        Log.Error(
                            $"NPSWeatherEffects: Terrain {terrain} has an extension indicating {weatherExtension.tideTerrain} is a tide terrain. But it is not temporary.");
                    }
                }

                if (weatherExtension.riverTerrain is { } riverTerrain) {
                    if (!riverTerrain.HasTag("NPS_River")) {
                        Log.Error(
                            $"NPSWeatherEffects: Terrain {terrain} has an extension indicating {weatherExtension.riverTerrain} is a river terrain. But it does not have the \"NPS_River\" tag.");
                    }

                    if (!riverTerrain.temporary) {
                        Log.Error(
                            $"NPSWeatherEffects: Terrain {terrain} has an extension indicating {weatherExtension.riverTerrain} is a river terrain. But it is not temporary.");
                    }
                }
            }
        }
    }

    /// <summary>
    /// Due to inheritance, if a def inherits mod extensions from a parent, the inherited one takes priority.
    /// (Looking at you sand)
    /// Going through the list backwards to get the last extension.
    /// Ironically, this won't apply to sand because I have that mod extension added post inheritance.
    /// Will probably still be useful when I least expect it
    /// Thanks to Saf/Combat extended for the idea!
    /// </summary>
    private static TerrainWeatherReactions reverseGetModExtension(TerrainDef def) {
        if (def.modExtensions == null)
            return null;
        for (int index = def.modExtensions.Count - 1; index >= 0; --index) {
            if (def.modExtensions[index] is TerrainWeatherReactions)
                return def.modExtensions[index] as TerrainWeatherReactions;
        }

        return null;
    }
}