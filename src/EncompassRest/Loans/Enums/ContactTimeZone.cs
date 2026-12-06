using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// ContactTimeZone
    /// </summary>
    public enum ContactTimeZone
    {
        /// <summary>
        /// Eastern Daylight Time (EDT)
        /// </summary>
        [Description("Eastern Daylight Time (EDT)")]
        EDT = 0,
        /// <summary>
        /// Central Daylight Time (CDT)
        /// </summary>
        [Description("Central Daylight Time (CDT)")]
        CDT = 1,
        /// <summary>
        /// Mountain Daylight Time (MDT)
        /// </summary>
        [Description("Mountain Daylight Time (MDT)")]
        MDT = 2,
        /// <summary>
        /// Mountain Standard Time (MST)
        /// </summary>
        [Description("Mountain Standard Time (MST)")]
        MST = 3,
        /// <summary>
        /// Pacific Daylight Time (PDT)
        /// </summary>
        [Description("Pacific Daylight Time (PDT)")]
        PDT = 4,
        /// <summary>
        /// Alaska Daylight Time (ADT)
        /// </summary>
        [Description("Alaska Daylight Time (ADT)")]
        ADT = 5,
        /// <summary>
        /// Hawaii-Aleutian Standard Time (HST)
        /// </summary>
        [Description("Hawaii-Aleutian Standard Time (HST)")]
        HST = 6
    }
}