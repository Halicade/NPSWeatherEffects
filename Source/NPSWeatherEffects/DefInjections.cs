using System;
using Verse;
using Waylith.Injection;

namespace NPSWeather;

public static class DefInjections
{
    extension(TerrainDef t)
    {
        [InjectedField]
        public ref bool NpsIsLava => throw new InvalidOperationException("NPSWeatherEffects: NpsIsLava not injected");
        
        [InjectedField]
        public ref bool NpsCanBePacked => throw new InvalidOperationException("NPSWeatherEffects: NpsCanBePacked not injected");
        
        [InjectedField]
        public ref bool NpsRiver => throw new InvalidOperationException("NPSWeatherEffects: NpsRiver not injected");

        [InjectedField]
        public ref float NpsAmbientTempReaction => throw new InvalidOperationException("NPSWeatherEffects: NpsAmbientTempReaction not injected");
        
        [InjectedField]
        public ref bool NpsWater => throw new InvalidOperationException("NPSWeatherEffects: NpsWater not injected");
        
        [InjectedField]
        public ref bool NpsDeepWater => throw new InvalidOperationException("NPSWeatherEffects: NpsDeepWater not injected");

    }

    extension(ThingDef t)
    {
        [InjectedField]
        public ref PlantEffectHolder NpsPlantReactionEffects=> throw new InvalidOperationException("NPSWeatherEffects: NpsPlantReactionEffects not injected");
    }
}