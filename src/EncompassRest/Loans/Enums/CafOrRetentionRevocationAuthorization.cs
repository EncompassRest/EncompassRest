using System.Runtime.Serialization;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// CafOrRetentionRevocationAuthorization
    /// </summary>
    public enum CafOrRetentionRevocationAuthorization
    {
        /// <summary>
        /// 4. Specific Use Not CAF
        /// </summary>
        [EnumMember(Value = "4. Specific Use Not CAF")]
        n4SpecificUseNotCAF = 0,
        /// <summary>
        /// 5. Retention/Revocation Auth
        /// </summary>
        [EnumMember(Value = "5. Retention/Revocation Auth")]
        n5RetentionRevocationAuth = 1
    }
}