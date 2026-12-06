using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// DecisionCreditScoreModel
    /// </summary>
    public enum DecisionCreditScoreModel
    {
        /// <summary>
        /// FICO Classic
        /// </summary>
        [EnumMember(Value = "FICO Classic")]
        FICOClassic = 0,
        /// <summary>
        /// FICO Score 10T
        /// </summary>
        [EnumMember(Value = "FICO Score 10T")]
        FICOScore10T = 1,
        /// <summary>
        /// VantageScore 4.0
        /// </summary>
        [EnumMember(Value = "VantageScore 4.0")]
        VantageScore40 = 2
    }
}