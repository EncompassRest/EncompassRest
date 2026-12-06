using System;

namespace EncompassRest.Loans.Enums
{
    /// <summary>
    /// LoanAssociateType
    /// </summary>
    public enum LoanAssociateType
    {
        /// <summary>
        /// User
        /// </summary>
        User = 0,
        /// <summary>
        /// Group. Developer Connect names this associate type Group.
        /// </summary>
        Group = 1,
        /// <summary>
        /// UserGroup
        /// </summary>
        [Obsolete("Use Group. Encompass Developer Connect names this associate type Group.")]
        UserGroup = Group
    }
}