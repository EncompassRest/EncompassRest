using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// PriceConcessionRequestStatus
    /// </summary>
    public enum PriceConcessionRequestStatus
    {
        /// <summary>
        /// Approved
        /// </summary>
        Approved = 0,
        /// <summary>
        /// Denied
        /// </summary>
        Denied = 1,
        /// <summary>
        /// Pending
        /// </summary>
        Pending = 2,
        /// <summary>
        /// Requested
        /// </summary>
        Requested = 3,
        /// <summary>
        /// Concession Applied
        /// </summary>
        [EnumMember(Value = "Concession Applied")]
        ConcessionApplied = 4,
        /// <summary>
        /// Concession Failed
        /// </summary>
        [EnumMember(Value = "Concession Failed")]
        ConcessionFailed = 5
    }
}