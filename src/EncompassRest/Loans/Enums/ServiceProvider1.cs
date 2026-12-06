using System.ComponentModel;
using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// ServiceProvider1
    /// </summary>
    public enum ServiceProvider1
    {
        /// <summary>
        /// Argyle (Freddie Mac AIM Check)
        /// </summary>
        [EnumMember(Value = "Argyle (Freddie Mac AIM Check)")]
        ArgyleFreddieMacAIMCheck = 0,
        /// <summary>
        /// Blueprint (Fannie Mae Income Calculator)
        /// </summary>
        [EnumMember(Value = "Blueprint (Fannie Mae Income Calculator)")]
        BlueprintFannieMaeIncomeCalculator = 1,
        /// <summary>
        /// Blueprint (Freddie Mac AIM Check)
        /// </summary>
        [EnumMember(Value = "Blueprint (Freddie Mac AIM Check)")]
        BlueprintFreddieMacAIMCheck = 2,
        /// <summary>
        /// Candor (Freddie Mac AIM Check)
        /// </summary>
        [EnumMember(Value = "Candor (Freddie Mac AIM Check)")]
        CandorFreddieMacAIMCheck = 3,
        /// <summary>
        /// Cotality (Fannie Mae Income Calculator)
        /// </summary>
        [EnumMember(Value = "Cotality (Fannie Mae Income Calculator)")]
        CotalityFannieMaeIncomeCalculator = 4,
        /// <summary>
        /// Cotality (Freddie Mac AIM Check)
        /// </summary>
        [Description("Cotality (Freddie Mac AIM Check)")]
        [EnumMember(Value = "CoreLogic (Freddie Mac AIM Check)")]
        CoreLogicFreddieMacAIMCheck = 5,
        /// <summary>
        /// Fannie Mae Income Calculator
        /// </summary>
        [EnumMember(Value = "Fannie Mae Income Calculator")]
        FannieMaeIncomeCalculator = 6,
        /// <summary>
        /// Freddie Mac Income Calculator
        /// </summary>
        [EnumMember(Value = "Freddie Mac Income Calculator")]
        FreddieMacIncomeCalculator = 7,
        /// <summary>
        /// Gateless (Fannie Mae Income Calculator)
        /// </summary>
        [EnumMember(Value = "Gateless (Fannie Mae Income Calculator)")]
        GatelessFannieMaeIncomeCalculator = 8,
        /// <summary>
        /// Gateless (Freddie Mac AIM Check)
        /// </summary>
        [EnumMember(Value = "Gateless (Freddie Mac AIM Check)")]
        GatelessFreddieMacAIMCheck = 9,
        /// <summary>
        /// ICE Income Analyzer (Fannie Mae Income Calculator)
        /// </summary>
        [EnumMember(Value = "ICE Income Analyzer (Fannie Mae Income Calculator)")]
        ICEIncomeAnalyzerFannieMaeIncomeCalculator = 10,
        /// <summary>
        /// ICE Income Analyzer (Freddie Mac AIM Check)
        /// </summary>
        [EnumMember(Value = "ICE Income Analyzer (Freddie Mac AIM Check)")]
        ICEIncomeAnalyzerFreddieMacAIMCheck = 11,
        /// <summary>
        /// LoanCraft (Fannie Mae Income Calculator)
        /// </summary>
        [EnumMember(Value = "LoanCraft (Fannie Mae Income Calculator)")]
        LoanCraftFannieMaeIncomeCalculator = 12,
        /// <summary>
        /// LoanLogics (Freddie Mac AIM Check)
        /// </summary>
        [EnumMember(Value = "LoanLogics (Freddie Mac AIM Check)")]
        LoanLogicsFreddieMacAIMCheck = 13,
        /// <summary>
        /// Truv (Freddie Mac AIM Check)
        /// </summary>
        [EnumMember(Value = "Truv (Freddie Mac AIM Check)")]
        TruvFreddieMacAIMCheck = 14
    }
}