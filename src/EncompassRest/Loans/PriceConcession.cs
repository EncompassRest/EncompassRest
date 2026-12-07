using System;
using EncompassRest.Schema;

namespace EncompassRest.Loans
{
    /// <summary>
    /// PriceConcession
    /// </summary>
    [Entity(SerializeWholeListWhenDirty = true)]
    public sealed partial class PriceConcession : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<decimal?>? _amount;
        private DirtyValue<bool?>? _entityDeleted;
        private DirtyValue<string?>? _id;
        private DirtyValue<string?>? _reason;
        private DirtyValue<string?>? _requestBy;
        private DirtyValue<DateTime?>? _requestDatetime;
        private DirtyValue<string?>? _requestType;
        private DirtyValue<string?>? _reviewBy;
        private DirtyValue<DateTime?>? _reviewDatetime;
        private DirtyValue<string?>? _reviewStatus;
        private DirtyValue<string?>? _snapshotGuid;

        /// <summary>
        /// Price Concession Amount [PCRNN02]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.DECIMAL_10)]
        public decimal? Amount { get => _amount; set => SetField(ref _amount, value); }

        /// <summary>
        /// PriceConcession EntityDeleted
        /// </summary>
        public bool? EntityDeleted { get => _entityDeleted; set => SetField(ref _entityDeleted, value); }

        /// <summary>
        /// PriceConcession Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Price Concession Reason [PCRNN05]
        /// </summary>
        public string? Reason { get => _reason; set => SetField(ref _reason, value); }

        /// <summary>
        /// Price Concession Request By [PCRNN04]
        /// </summary>
        public string? RequestBy { get => _requestBy; set => SetField(ref _requestBy, value); }

        /// <summary>
        /// Price Concession Request Date [PCRNN03]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.DATETIME)]
        public DateTime? RequestDatetime { get => _requestDatetime; set => SetField(ref _requestDatetime, value); }

        /// <summary>
        /// Price Concession Request Type [PCRNN06]
        /// </summary>
        public string? RequestType { get => _requestType; set => SetField(ref _requestType, value); }

        /// <summary>
        /// Price Concession Review By [PCRNN09]
        /// </summary>
        public string? ReviewBy { get => _reviewBy; set => SetField(ref _reviewBy, value); }

        /// <summary>
        /// Price Concession Review Date [PCRNN08]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.DATETIME)]
        public DateTime? ReviewDatetime { get => _reviewDatetime; set => SetField(ref _reviewDatetime, value); }

        /// <summary>
        /// Price Concession Review Status [PCRNN07]
        /// </summary>
        public string? ReviewStatus { get => _reviewStatus; set => SetField(ref _reviewStatus, value); }

        /// <summary>
        /// Price Concession Lock Snapshot GUID [PCRNN01]
        /// </summary>
        public string? SnapshotGuid { get => _snapshotGuid; set => SetField(ref _snapshotGuid, value); }
    }
}