using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// CounselingFormat
    /// </summary>
    public enum CounselingFormat
    {
        /// <summary>
        /// Borrower Education Not Required
        /// </summary>
        [EnumMember(Value = "Borrower Education Not Required")]
        BorrowerEducationNotRequired = 0,
        /// <summary>
        /// Classroom
        /// </summary>
        Classroom = 1,
        /// <summary>
        /// Home Study
        /// </summary>
        [EnumMember(Value = "Home Study")]
        HomeStudy = 2,
        /// <summary>
        /// Individual
        /// </summary>
        Individual = 3,
        /// <summary>
        /// Other
        /// </summary>
        Other = 4
    }
}