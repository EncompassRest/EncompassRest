using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// TypeofTax1
    /// </summary>
    public enum TypeofTax1
    {
        /// <summary>
        /// Income
        /// </summary>
        Income = 0,
        /// <summary>
        /// Employment
        /// </summary>
        Employment = 1,
        /// <summary>
        /// Payroll
        /// </summary>
        Payroll = 2,
        /// <summary>
        /// Excise
        /// </summary>
        Excise = 3,
        /// <summary>
        /// Estate
        /// </summary>
        Estate = 4,
        /// <summary>
        /// Gift
        /// </summary>
        Gift = 5,
        /// <summary>
        /// Civil Penalty
        /// </summary>
        [EnumMember(Value = "Civil Penalty")]
        CivilPenalty = 6,
        /// <summary>
        /// Sec. 4980H Payments
        /// </summary>
        [EnumMember(Value = "Sec. 4980H Payments")]
        Sec4980HPayments = 7
    }
}