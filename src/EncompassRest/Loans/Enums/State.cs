using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// State
    /// </summary>
    public enum State
    {
        /// <summary>
        /// Not Set
        /// </summary>
        [EnumMember(Value = "Not Set")]
        NotSet = 0,
        /// <summary>
        /// Not Eligible
        /// </summary>
        [EnumMember(Value = "Not Eligible")]
        NotEligible = 1,
        /// <summary>
        /// Eligible
        /// </summary>
        Eligible = 2,
        /// <summary>
        /// Locked
        /// </summary>
        Locked = 3,
        /// <summary>
        /// Opted-Out
        /// </summary>
        [EnumMember(Value = "Opted-Out")]
        OptedOut = 4,
        /// <summary>
        /// Opt-Out
        /// </summary>
        [EnumMember(Value = "Opt-Out")]
        OptOut = 5
    }
}