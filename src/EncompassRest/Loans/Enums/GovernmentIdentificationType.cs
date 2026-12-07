using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// GovernmentIdentificationType
    /// </summary>
    public enum GovernmentIdentificationType
    {
        /// <summary>
        /// SSN - Social Security Number
        /// </summary>
        [Description("SSN - Social Security Number")]
        SSN = 0,
        /// <summary>
        /// TIN - Tax Identification Number
        /// </summary>
        [Description("TIN - Tax Identification Number")]
        TIN = 1,
        /// <summary>
        /// DL - US State Issued Driver's License ID
        /// </summary>
        [Description("DL - US State Issued Driver's License ID")]
        DL = 2,
        /// <summary>
        /// ML - Military ID
        /// </summary>
        [Description("ML - Military ID")]
        ML = 3,
        /// <summary>
        /// PPT- Valid Passport
        /// </summary>
        [Description("PPT- Valid Passport")]
        PPT = 4,
        /// <summary>
        /// AID - Alien Identification Card
        /// </summary>
        [Description("AID - Alien Identification Card")]
        AID = 5,
        /// <summary>
        /// OTH - Describe Other
        /// </summary>
        [Description("OTH - Describe Other")]
        OTH = 6
    }
}