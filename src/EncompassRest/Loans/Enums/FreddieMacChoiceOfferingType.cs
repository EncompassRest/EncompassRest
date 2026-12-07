using System.ComponentModel;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// FreddieMacChoiceOfferingType
    /// </summary>
    public enum FreddieMacChoiceOfferingType
    {
        /// <summary>
        /// CHOICERenovation
        /// </summary>
        CHOICERenovation = 0,
        /// <summary>
        /// CHOICERenoEXpress
        /// </summary>
        CHOICERenoEXpress = 1,
        /// <summary>
        /// CHOICERenovationMortgageWithRecourse (Retired)
        /// </summary>
        [Description("CHOICERenovationMortgageWithRecourse (Retired)")]
        CHOICERenovationMortgageWithRecourse = 2,
        /// <summary>
        /// CHOICERenoEXpressDTSArea
        /// </summary>
        CHOICERenoEXpressDTSArea = 3,
        /// <summary>
        /// CHOICEHome
        /// </summary>
        CHOICEHome = 4,
        /// <summary>
        /// GreenCHOICE
        /// </summary>
        GreenCHOICE = 5,
        /// <summary>
        /// GreenCHOICEToPayOffOutstandingEnergyDebt
        /// </summary>
        GreenCHOICEToPayOffOutstandingEnergyDebt = 6
    }
}