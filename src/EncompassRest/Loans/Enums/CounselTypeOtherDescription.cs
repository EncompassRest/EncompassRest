using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// CounselTypeOtherDescription
    /// </summary>
    public enum CounselTypeOtherDescription
    {
        /// <summary>
        /// Borrower did not Participate
        /// </summary>
        [EnumMember(Value = "Borrower did not Participate")]
        BorrowerDidNotParticipate = 0,
        /// <summary>
        /// Mortgage Insurance Company
        /// </summary>
        [EnumMember(Value = "Mortgage Insurance Company")]
        MortgageInsuranceCompany = 1,
        /// <summary>
        /// Nonprofit Organization
        /// </summary>
        [EnumMember(Value = "Nonprofit Organization")]
        NonprofitOrganization = 2
    }
}