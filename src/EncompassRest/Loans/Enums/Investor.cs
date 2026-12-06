using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// Investor
    /// </summary>
    public enum Investor
    {
        /// <summary>
        /// Fannie Mae
        /// </summary>
        [EnumMember(Value = "Fannie Mae")]
        FannieMae = 0,
        /// <summary>
        /// Freddie Mac
        /// </summary>
        [EnumMember(Value = "Freddie Mac")]
        FreddieMac = 1
    }
}