using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// WillUseCertificateFor
    /// </summary>
    public enum WillUseCertificateFor
    {
        /// <summary>
        /// Entitlement Inquiry Only
        /// </summary>
        [Description("Entitlement Inquiry Only")]
        EntitlementInquiryOnly = 0,
        /// <summary>
        /// Purchase a Home
        /// </summary>
        [Description("Purchase a Home")]
        PurchaseAHome = 1,
        /// <summary>
        /// Cash-Out Refinance
        /// </summary>
        [Description("Cash-Out Refinance")]
        CashOutRefinance = 2,
        /// <summary>
        /// Interest Rate Reduction Refinance Loan
        /// </summary>
        [Description("Interest Rate Reduction Refinance Loan")]
        InterestRateReductionRefinanceLoan = 3
    }
}