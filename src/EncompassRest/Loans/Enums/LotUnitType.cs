using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// LotUnitType
    /// </summary>
    public enum LotUnitType
    {
        /// <summary>
        /// Acreage
        /// </summary>
        Acreage = 0,
        /// <summary>
        /// Square Feet
        /// </summary>
        [EnumMember(Value = "Square Feet")]
        SquareFeet = 1
    }
}