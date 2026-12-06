using System.ComponentModel;
using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// FreddieInvestorCollateralProgramIdentifier
    /// </summary>
    public enum FreddieInvestorCollateralProgramIdentifier
    {
        /// <summary>
        /// Property Inspection Alternative - Retired
        /// </summary>
        [Description("Property Inspection Alternative - Retired")]
        [EnumMember(Value = "Property Inspection Alternative")]
        PropertyInspectionAlternative = 0,
        /// <summary>
        /// Property Inspection Waiver
        /// </summary>
        [EnumMember(Value = "Property Inspection Waiver")]
        PropertyInspectionWaiver = 1,
        /// <summary>
        /// Form2070 - Retired
        /// </summary>
        [Description("Form2070 - Retired")]
        Form2070 = 2,
        /// <summary>
        /// Form2075 - Retired
        /// </summary>
        [Description("Form2075 - Retired")]
        Form2075 = 3,
        /// <summary>
        /// Automated Collateral Evaluation
        /// </summary>
        [EnumMember(Value = "Automated Collateral Evaluation")]
        AutomatedCollateralEvaluation = 4,
        /// <summary>
        /// Property Data Collection
        /// </summary>
        [EnumMember(Value = "Property Data Collection")]
        PropertyDataCollection = 5,
        /// <summary>
        /// Value Acceptance
        /// </summary>
        [EnumMember(Value = "Value Acceptance")]
        ValueAcceptance = 6
    }
}