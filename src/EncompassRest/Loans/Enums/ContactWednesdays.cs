using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// ContactWednesdays
    /// </summary>
    public enum ContactWednesdays
    {
        /// <summary>
        /// Anytime (9 am - 9 pm)
        /// </summary>
        [Description("Anytime (9 am - 9 pm)")]
        Anytime = 0,
        /// <summary>
        /// Morning (9-12 pm)
        /// </summary>
        [Description("Morning (9-12 pm)")]
        Morning = 1,
        /// <summary>
        /// Afternoon (12-6 pm)
        /// </summary>
        [Description("Afternoon (12-6 pm)")]
        Afternoon = 2,
        /// <summary>
        /// Evening (6-9 pm)
        /// </summary>
        [Description("Evening (6-9 pm)")]
        Evening = 3
    }
}