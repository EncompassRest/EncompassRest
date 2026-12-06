using System.ComponentModel;
using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// CounselType
    /// </summary>
    public enum CounselType
    {
        /// <summary>
        /// A: Not Counseled
        /// </summary>
        [Description("A: Not Counseled")]
        [EnumMember(Value = "Not Counseled")]
        NotCounseled = 0,
        /// <summary>
        /// B: Lender
        /// </summary>
        [Description("B: Lender")]
        Lender = 1,
        /// <summary>
        /// C: Third Party
        /// </summary>
        [Description("C: Third Party")]
        [EnumMember(Value = "Third Party")]
        ThirdParty = 2,
        /// <summary>
        /// D: HUD Approved Agency
        /// </summary>
        [Description("D: HUD Approved Agency")]
        [EnumMember(Value = "HUD Approved Agency")]
        HUDApprovedAgency = 3,
        /// <summary>
        /// E: Smart Credit Tutorial/Government Agency
        /// </summary>
        [Description("E: Smart Credit Tutorial/Government Agency")]
        [EnumMember(Value = "Smart Credit Tutorial/Government Agency")]
        SmartCreditTutorialGovernmentAgency = 4
    }
}