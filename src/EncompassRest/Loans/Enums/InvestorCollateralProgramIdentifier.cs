using System.ComponentModel;
using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// InvestorCollateralProgramIdentifier
    /// </summary>
    public enum InvestorCollateralProgramIdentifier
    {
        /// <summary>
        /// DU Refi Plus Property Fieldwork Waiver - Retired
        /// </summary>
        [Description("DU Refi Plus Property Fieldwork Waiver - Retired")]
        DURefiPlusPropertyFieldworkWaiver = 0,
        /// <summary>
        /// DU Property Inspection Report Form 2075
        /// </summary>
        [Description("DU Property Inspection Report Form 2075")]
        DUPropertyInspectionReportForm2075 = 1,
        /// <summary>
        /// Level 1 Property Inspection Waiver - Retired
        /// </summary>
        [Description("Level 1 Property Inspection Waiver - Retired")]
        Level1PropertyInspectionWaiver = 2,
        /// <summary>
        /// Property Inspection Waiver - Retired
        /// </summary>
        [Description("Property Inspection Waiver - Retired")]
        PropertyInspectionWaiver = 3,
        /// <summary>
        /// Value Acceptance
        /// </summary>
        [EnumMember(Value = "Value Acceptance")]
        ValueAcceptance = 4
    }
}