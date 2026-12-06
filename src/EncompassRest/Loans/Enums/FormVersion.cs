using System.ComponentModel;
using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// FormVersion
    /// </summary>
    public enum FormVersion
    {
        /// <summary>
        /// 4506-C Oct 2022
        /// </summary>
        [Description("4506-C Oct 2022")]
        [EnumMember(Value = "4506-COct2022")]
        n4506COct2022 = 0,
        /// <summary>
        /// 4506-C Sept 2020
        /// </summary>
        [Description("4506-C Sept 2020")]
        [EnumMember(Value = "4506-CSept2020")]
        n4506CSept2020 = 1,
        /// <summary>
        /// 4506-T
        /// </summary>
        [EnumMember(Value = "4506-T")]
        n4506T = 2
    }
}