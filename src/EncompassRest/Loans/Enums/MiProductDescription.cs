using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// MiProductDescription
    /// </summary>
    public enum MiProductDescription
    {
        /// <summary>
        /// BPMI Monthly
        /// </summary>
        [EnumMember(Value = "BPMI Monthly")]
        BPMIMonthly = 0,
        /// <summary>
        /// BPMI Single
        /// </summary>
        [EnumMember(Value = "BPMI Single")]
        BPMISingle = 1,
        /// <summary>
        /// LPMI Single
        /// </summary>
        [EnumMember(Value = "LPMI Single")]
        LPMISingle = 2,
        /// <summary>
        /// SplitPremium
        /// </summary>
        SplitPremium = 3,
        /// <summary>
        /// BPMI Monthly Buydown
        /// </summary>
        [EnumMember(Value = "BPMI Monthly Buydown")]
        BPMIMonthlyBuydown = 4
    }
}