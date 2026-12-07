using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// EntitlementRestoration
    /// </summary>
    public enum EntitlementRestoration
    {
        /// <summary>
        /// No, Entitlement Inquiry Only
        /// </summary>
        [Description("No, Entitlement Inquiry Only")]
        NoEntitlementInquiryOnly = 0,
        /// <summary>
        /// Cash-Out Refinance Restoration
        /// </summary>
        [Description("Cash-Out Refinance Restoration")]
        CashOutRefinanceRestoration = 1,
        /// <summary>
        /// Interest Rate Reduction Refinance
        /// </summary>
        [Description("Interest Rate Reduction Refinance")]
        InterestRateReductionRefinance = 2,
        /// <summary>
        /// One-Time Restoration
        /// </summary>
        [Description("One-Time Restoration")]
        OneTimeRestoration = 3
    }
}