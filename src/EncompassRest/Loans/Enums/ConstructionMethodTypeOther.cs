using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// ConstructionMethodTypeOther
    /// </summary>
    public enum ConstructionMethodTypeOther
    {
        /// <summary>
        /// Container
        /// </summary>
        Container = 0,
        /// <summary>
        /// Three-Dimensional Printing Technology
        /// </summary>
        [EnumMember(Value = "Three-Dimensional Printing Technology")]
        ThreeDimensionalPrintingTechnology = 1
    }
}