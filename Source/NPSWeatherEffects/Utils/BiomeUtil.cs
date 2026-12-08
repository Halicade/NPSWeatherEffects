using System.Collections.Generic;
using RimWorld;
using Verse;

namespace NPSWeather;

public class BiomeUtil
{
    public static readonly Dictionary<BiomeDef, List<WeatherCommonalityRecord>> OriginalBiomeWeather = [];

    public static void InitializeDefaults() {
        List<BiomeDef> biomes = DefDatabase<BiomeDef>.AllDefsListForReading;

        foreach (var biome in biomes) {
            if (!biome.baseWeatherCommonalities.NullOrEmpty()) {
                List<WeatherCommonalityRecord> records = [];
                biome.baseWeatherCommonalities.CopyToList(records);
                OriginalBiomeWeather.Add(biome, records);
            }
            
        }
    }
}