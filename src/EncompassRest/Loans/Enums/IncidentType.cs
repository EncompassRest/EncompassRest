using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// IncidentType
    /// </summary>
    public enum IncidentType
    {
        /// <summary>
        /// Biological
        /// </summary>
        Biological = 0,
        /// <summary>
        /// Chemical
        /// </summary>
        Chemical = 1,
        /// <summary>
        /// Coastal Storm
        /// </summary>
        [EnumMember(Value = "Coastal Storm")]
        CoastalStorm = 2,
        /// <summary>
        /// Dam/Levee Break
        /// </summary>
        [EnumMember(Value = "Dam/Levee Break")]
        DamLeveeBreak = 3,
        /// <summary>
        /// Drought
        /// </summary>
        Drought = 4,
        /// <summary>
        /// Earthquake
        /// </summary>
        Earthquake = 5,
        /// <summary>
        /// Fire
        /// </summary>
        Fire = 6,
        /// <summary>
        /// Fishing Losses
        /// </summary>
        [EnumMember(Value = "Fishing Losses")]
        FishingLosses = 7,
        /// <summary>
        /// Flood
        /// </summary>
        Flood = 8,
        /// <summary>
        /// Freezing
        /// </summary>
        Freezing = 9,
        /// <summary>
        /// Human Cause
        /// </summary>
        [EnumMember(Value = "Human Cause")]
        HumanCause = 10,
        /// <summary>
        /// Hurricane
        /// </summary>
        Hurricane = 11,
        /// <summary>
        /// Mud/Landslide
        /// </summary>
        [EnumMember(Value = "Mud/Landslide")]
        MudLandslide = 12,
        /// <summary>
        /// Other
        /// </summary>
        Other = 13,
        /// <summary>
        /// Severe Ice Storm
        /// </summary>
        [EnumMember(Value = "Severe Ice Storm")]
        SevereIceStorm = 14,
        /// <summary>
        /// Severe Storm
        /// </summary>
        [EnumMember(Value = "Severe Storm")]
        SevereStorm = 15,
        /// <summary>
        /// Snowstorm
        /// </summary>
        Snowstorm = 16,
        /// <summary>
        /// Terrorist
        /// </summary>
        Terrorist = 17,
        /// <summary>
        /// Tornado
        /// </summary>
        Tornado = 18,
        /// <summary>
        /// Toxic Substances
        /// </summary>
        [EnumMember(Value = "Toxic Substances")]
        ToxicSubstances = 19,
        /// <summary>
        /// Tropical Storm
        /// </summary>
        [EnumMember(Value = "Tropical Storm")]
        TropicalStorm = 20,
        /// <summary>
        /// Tsunami
        /// </summary>
        Tsunami = 21,
        /// <summary>
        /// Typhoon
        /// </summary>
        Typhoon = 22,
        /// <summary>
        /// Volcanic Eruption
        /// </summary>
        [EnumMember(Value = "Volcanic Eruption")]
        VolcanicEruption = 23,
        /// <summary>
        /// Winter Storm
        /// </summary>
        [EnumMember(Value = "Winter Storm")]
        WinterStorm = 24
    }
}