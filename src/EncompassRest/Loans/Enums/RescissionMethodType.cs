using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// RescissionMethodType
    /// </summary>
    public enum RescissionMethodType
    {
        /// <summary>
        /// Executed disclosure
        /// </summary>
        [Description("Executed disclosure")]
        ExecutedDisclosure = 0,
        /// <summary>
        /// Written letter
        /// </summary>
        [Description("Written letter")]
        WrittenLetter = 1
    }
}