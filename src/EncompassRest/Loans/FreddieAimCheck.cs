using EncompassRest.Loans.Enums;

namespace EncompassRest.Loans
{
    /// <summary>
    /// FreddieAimCheck
    /// </summary>
    [Entity(SerializeWholeListWhenDirty = true)]
    public sealed partial class FreddieAimCheck : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<bool?>? _entityDeleted;
        private DirtyValue<string?>? _id;
        private DirtyValue<StringEnumValue<Integrator>>? _integrator;
        private DirtyValue<string?>? _verificationReportId;

        /// <summary>
        /// FreddieAimCheck EntityDeleted
        /// </summary>
        public bool? EntityDeleted { get => _entityDeleted; set => SetField(ref _entityDeleted, value); }

        /// <summary>
        /// FreddieAimCheck Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Freddie AIM Check Integrator - Obsolete [FACNN01]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public StringEnumValue<Integrator> Integrator { get => _integrator; set => SetField(ref _integrator, value); }

        /// <summary>
        /// Freddie Verification Report Identifier - Obsolete [FACNN02]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? VerificationReportId { get => _verificationReportId; set => SetField(ref _verificationReportId, value); }
    }
}