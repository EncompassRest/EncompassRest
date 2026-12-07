using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// Integrator
    /// </summary>
    public enum Integrator
    {
        /// <summary>
        /// Candor
        /// </summary>
        Candor = 0,
        /// <summary>
        /// CoreLogic
        /// </summary>
        CoreLogic = 1,
        /// <summary>
        /// Freddie Mac Income Calculator
        /// </summary>
        [Description("Freddie Mac Income Calculator")]
        FreddieMacIncomeCalculator = 2,
        /// <summary>
        /// LoanLogics
        /// </summary>
        LoanLogics = 3,
        /// <summary>
        /// Truv
        /// </summary>
        Truv = 4
    }
}