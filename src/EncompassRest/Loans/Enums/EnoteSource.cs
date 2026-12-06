using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// EnoteSource
    /// </summary>
    public enum EnoteSource
    {
        /// <summary>
        /// eVault
        /// </summary>
        [EnumMember(Value = "eVault")]
        EVault = 0,
        /// <summary>
        /// Other
        /// </summary>
        Other = 1
    }
}