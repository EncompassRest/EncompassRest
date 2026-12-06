using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// NfipFloodDataRevisionType
    /// </summary>
    public enum NfipFloodDataRevisionType
    {
        /// <summary>
        /// LOMA
        /// </summary>
        LOMA = 0,
        /// <summary>
        /// LOMR
        /// </summary>
        LOMR = 1,
        /// <summary>
        /// none
        /// </summary>
        [EnumMember(Value = "none")]
        None = 2
    }
}