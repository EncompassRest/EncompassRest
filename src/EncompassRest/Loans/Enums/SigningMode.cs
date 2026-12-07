using System.ComponentModel;
using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// SigningMode
    /// </summary>
    public enum SigningMode
    {
        /// <summary>
        /// eSign + Ink Sign
        /// </summary>
        [Description("eSign + Ink Sign")]
        [EnumMember(Value = "eSignPlusInkSign")]
        ESignPlusInkSign = 0,
        /// <summary>
        /// Ink Sign Only
        /// </summary>
        [Description("Ink Sign Only")]
        [EnumMember(Value = "inkSignOnly")]
        InkSignOnly = 1
    }
}