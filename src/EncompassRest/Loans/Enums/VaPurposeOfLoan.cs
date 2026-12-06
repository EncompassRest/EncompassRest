using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// VaPurposeOfLoan
    /// </summary>
    public enum VaPurposeOfLoan
    {
        /// <summary>
        /// Interest Rate Reduction Refinance
        /// </summary>
        [Description("Interest Rate Reduction Refinance")]
        InterestRateReductionRefinance = 0,
        /// <summary>
        /// Cash Out Refinance
        /// </summary>
        [Description("Cash Out Refinance")]
        CashOutRefinance = 1,
        /// <summary>
        /// Construction - Two-Time Closing
        /// </summary>
        [Description("Construction - Two-Time Closing")]
        ConstructionTwoTimeClosing = 2,
        /// <summary>
        /// Construction - One-Time Closing
        /// </summary>
        [Description("Construction - One-Time Closing")]
        ConstructionOneTimeClosing = 3,
        /// <summary>
        /// Alteration &amp; Repair
        /// </summary>
        [Description("Alteration & Repair")]
        AlterationRepair = 4,
        /// <summary>
        /// Purchase Manufactured Home (Not Permanently Affixed)
        /// </summary>
        [Description("Purchase Manufactured Home (Not Permanently Affixed)")]
        PurchaseManufacturedHomeNotPermanentlyAffixed = 5,
        /// <summary>
        /// Purchase a Condominium
        /// </summary>
        [Description("Purchase a Condominium")]
        PurchaseACondominium = 6,
        /// <summary>
        /// Purchase a 2-4 Unit Home
        /// </summary>
        [Description("Purchase a 2-4 Unit Home")]
        PurchaseA2To4UnitHome = 7,
        /// <summary>
        /// Purchase an Existing Home (Includes Manufactured Homes Permanently Affixed)
        /// </summary>
        [Description("Purchase an Existing Home (Includes Manufactured Homes Permanently Affixed)")]
        PurchaseAnExistingHomeIncludesManufacturedHomesPermanentlyAffixed = 8
    }
}