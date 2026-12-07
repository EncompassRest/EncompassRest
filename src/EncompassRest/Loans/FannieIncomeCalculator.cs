using EncompassRest.Loans.Enums;

namespace EncompassRest.Loans
{
    /// <summary>
    /// FannieIncomeCalculator
    /// </summary>
    [Entity(SerializeWholeListWhenDirty = true)]
    public sealed partial class FannieIncomeCalculator : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<StringEnumValue<Owner>>? _belongsTo;
        private DirtyValue<bool?>? _entityDeleted;
        private DirtyValue<string?>? _id;
        private DirtyValue<string?>? _verificationReportId;

        /// <summary>
        /// Fannie Income Calculator Belongs To - Obsolete [FANNIEICNN01]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public StringEnumValue<Owner> BelongsTo { get => _belongsTo; set => SetField(ref _belongsTo, value); }

        /// <summary>
        /// FannieIncomeCalculator EntityDeleted
        /// </summary>
        public bool? EntityDeleted { get => _entityDeleted; set => SetField(ref _entityDeleted, value); }

        /// <summary>
        /// FannieIncomeCalculator Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Fannie Verification Report Identifier - Obsolete [FANNIEICNN02]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? VerificationReportId { get => _verificationReportId; set => SetField(ref _verificationReportId, value); }
    }
}