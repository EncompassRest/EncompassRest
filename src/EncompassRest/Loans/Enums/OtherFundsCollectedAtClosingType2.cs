using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// OtherFundsCollectedAtClosingType2
    /// </summary>
    public enum OtherFundsCollectedAtClosingType2
    {
        /// <summary>
        /// Buydown
        /// </summary>
        Buydown = 0,
        /// <summary>
        /// Escrow Funds
        /// </summary>
        [EnumMember(Value = "Escrow Funds")]
        EscrowFunds = 1,
        /// <summary>
        /// Other
        /// </summary>
        Other = 2
    }
}