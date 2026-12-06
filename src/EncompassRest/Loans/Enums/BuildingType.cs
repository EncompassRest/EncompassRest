using System.ComponentModel;
using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// BuildingType
    /// </summary>
    public enum BuildingType
    {
        /// <summary>
        /// Detached (Retired)
        /// </summary>
        [Description("Detached (Retired)")]
        Detached = 0,
        /// <summary>
        /// Semi-Detached (Retired)
        /// </summary>
        [Description("Semi-Detached (Retired)")]
        [EnumMember(Value = "Semi-Detached")]
        SemiDetached = 1,
        /// <summary>
        /// Row (Retired)
        /// </summary>
        [Description("Row (Retired)")]
        Row = 2,
        /// <summary>
        /// Apt Unit (Retired)
        /// </summary>
        [Description("Apt Unit (Retired)")]
        [EnumMember(Value = "Apt Unit")]
        AptUnit = 3,
        /// <summary>
        /// Single Family Residence
        /// </summary>
        [EnumMember(Value = "Single Family Residence")]
        SingleFamilyResidence = 4,
        /// <summary>
        /// Manufactured Home
        /// </summary>
        [EnumMember(Value = "Manufactured Home")]
        ManufacturedHome = 5,
        /// <summary>
        /// Condo
        /// </summary>
        Condo = 6,
        /// <summary>
        /// Multi-Family Residence
        /// </summary>
        [EnumMember(Value = "Multi-Family Residence")]
        MultiFamilyResidence = 7
    }
}