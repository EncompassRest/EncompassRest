using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// LoanUse
    /// </summary>
    public enum LoanUse
    {
        /// <summary>
        /// Renovation
        /// </summary>
        Renovation = 0,
        /// <summary>
        /// Construction
        /// </summary>
        Construction = 1,
        /// <summary>
        /// Energy Efficient Mortgage (EEM)
        /// </summary>
        [EnumMember(Value = "Energy Efficient Mortgage (EEM)")]
        EnergyEfficientMortgageEEM = 2,
        /// <summary>
        /// Other
        /// </summary>
        Other = 3
    }
}