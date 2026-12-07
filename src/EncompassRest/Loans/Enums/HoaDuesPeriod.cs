using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// HoaDuesPeriod
    /// </summary>
    public enum HoaDuesPeriod
    {
        /// <summary>
        /// Per Year
        /// </summary>
        [EnumMember(Value = "Per Year")]
        PerYear = 0,
        /// <summary>
        /// Per Month
        /// </summary>
        [EnumMember(Value = "Per Month")]
        PerMonth = 1
    }
}