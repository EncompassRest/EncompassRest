using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// TaxFormNumber3
    /// </summary>
    public enum TaxFormNumber3
    {
        /// <summary>
        /// 1040
        /// </summary>
        [EnumMember(Value = "1040")]
        n1040 = 0,
        /// <summary>
        /// 941
        /// </summary>
        [EnumMember(Value = "941")]
        n941 = 1,
        /// <summary>
        /// 720
        /// </summary>
        [EnumMember(Value = "720")]
        n720 = 2
    }
}