using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// TitleVestedIn
    /// </summary>
    public enum TitleVestedIn
    {
        /// <summary>
        /// Veteran
        /// </summary>
        Veteran = 0,
        /// <summary>
        /// Veteran and Spouse
        /// </summary>
        [Description("Veteran and Spouse")]
        VeteranAndSpouse = 1,
        /// <summary>
        /// Other
        /// </summary>
        Other = 2,
        /// <summary>
        /// Veteran and Veteran
        /// </summary>
        [Description("Veteran and Veteran")]
        VeteranAndVeteran = 3,
        /// <summary>
        /// Veteran and Non-Veteran
        /// </summary>
        [Description("Veteran and Non-Veteran")]
        VeteranAndNonVeteran = 4
    }
}