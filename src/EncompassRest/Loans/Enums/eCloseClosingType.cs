using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// eCloseClosingType
    /// </summary>
    public enum eCloseClosingType
    {
        /// <summary>
        /// Ink Only
        /// </summary>
        [Description("Ink Only")]
        InkOnly = 0,
        /// <summary>
        /// Hybrid
        /// </summary>
        Hybrid = 1,
        /// <summary>
        /// Hybrid With eNote
        /// </summary>
        [Description("Hybrid With eNote")]
        HybridWithENote = 2,
        /// <summary>
        /// eSign Only - Retired
        /// </summary>
        [Description("eSign Only - Retired")]
        ESignOnly = 3,
        /// <summary>
        /// Remote Online Notary (RON)
        /// </summary>
        [Description("Remote Online Notary (RON)")]
        RON = 4,
        /// <summary>
        /// Electronic Notary (IPEN) with Paper Note
        /// </summary>
        [Description("Electronic Notary (IPEN) with Paper Note")]
        IPEN = 5,
        /// <summary>
        /// Electronic Notary (IPEN) with eNote
        /// </summary>
        [Description("Electronic Notary (IPEN) with eNote")]
        IPENWithENote = 6
    }
}