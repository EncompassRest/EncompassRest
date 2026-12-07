using System.ComponentModel;
using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// GsePropertyType
    /// </summary>
    public enum GsePropertyType
    {
        /// <summary>
        /// Attached
        /// </summary>
        Attached = 0,
        /// <summary>
        /// Condominium
        /// </summary>
        Condominium = 1,
        /// <summary>
        /// Cooperative
        /// </summary>
        Cooperative = 2,
        /// <summary>
        /// Detached
        /// </summary>
        Detached = 3,
        /// <summary>
        /// High Rise Condominium
        /// </summary>
        [Description("High Rise Condominium")]
        HighRiseCondominium = 4,
        /// <summary>
        /// Manufactured Housing
        /// </summary>
        [Description("Manufactured Housing")]
        ManufacturedHousing = 5,
        /// <summary>
        /// PUD
        /// </summary>
        PUD = 6,
        /// <summary>
        /// Detached Condo
        /// </summary>
        [Description("Detached Condo")]
        DetachedCondo = 7,
        /// <summary>
        /// Mfd Home/Condo/PUD/Co-Op
        /// </summary>
        [Description("Mfd Home/Condo/PUD/Co-Op")]
        ManufacturedHomeCondoPUDCoOp = 8,
        /// <summary>
        /// MH HomeChoice
        /// </summary>
        [EnumMember(Value = "MH HomeChoice")]
        MHHomeChoice = 9,
        /// <summary>
        /// MH Select
        /// </summary>
        [Description("MH Select")]
        MHSelect = 10,
        /// <summary>
        /// MH Advantage
        /// </summary>
        [Description("MH Advantage")]
        MHAdvantage = 11,
        /// <summary>
        /// Single Family
        /// </summary>
        [Description("Single Family")]
        SingleFamily = 12,
        /// <summary>
        /// Townhouse
        /// </summary>
        Townhouse = 13,
        /// <summary>
        /// 2 to 4 Units
        /// </summary>
        [Description("2 to 4 Units")]
        TwoToFourUnitProperty = 14,
        /// <summary>
        /// Multi-Family+4
        /// </summary>
        [Description("Multi-Family+4")]
        MultifamilyMoreThanFourUnits = 15,
        /// <summary>
        /// Mobile Home
        /// </summary>
        [Description("Mobile Home")]
        ManufacturedMobileHome = 16,
        /// <summary>
        /// Commercial
        /// </summary>
        [Description("Commercial")]
        CommercialNonResidential = 17,
        /// <summary>
        /// Home And Business Combined
        /// </summary>
        [Description("Home And Business Combined")]
        HomeAndBusinessCombined = 18,
        /// <summary>
        /// Mixed Use
        /// </summary>
        [Description("Mixed Use")]
        MixedUseResidential = 19,
        /// <summary>
        /// Farm
        /// </summary>
        Farm = 20,
        /// <summary>
        /// Land
        /// </summary>
        Land = 21
    }
}