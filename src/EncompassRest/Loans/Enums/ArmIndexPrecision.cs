using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// ArmIndexPrecision
    /// </summary>
    public enum ArmIndexPrecision
    {
        /// <summary>
        /// Three Decimals
        /// </summary>
        [Description("Three Decimals")]
        ThreeDecimals = 0,
        /// <summary>
        /// Five Decimals
        /// </summary>
        [Description("Five Decimals")]
        FiveDecimals = 1
    }
}