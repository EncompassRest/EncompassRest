using System;

namespace EncompassRest.Loans
{
    /// <summary>
    /// CpaTrackingLog
    /// </summary>
    public sealed partial class CpaTrackingLog : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<DateTime?>? _anticipatedPurchaseDate;
        private DirtyValue<string?>? _createdByUserId;
        private DirtyValue<string?>? _createdByUserName;
        private DirtyValue<decimal?>? _currentPrincipal;
        private DirtyValue<DateTime?>? _dateUtc;
        private DirtyValue<decimal?>? _finalBuyPrice;
        private DirtyValue<DateTime?>? _firstPaymentDate;
        private DirtyValue<decimal?>? _firstScheduledPaymentAmount;
        private DirtyValue<string?>? _id;
        private DirtyValue<decimal?>? _loanAmount;
        private DirtyValue<decimal?>? _paymentHistoryCalculatedPurchasedPrincipal;
        private DirtyValue<DateTime?>? _purchaseDate;
        private DirtyValue<decimal?>? _purchaseDetailsInterest;
        private DirtyValue<int?>? _purchaseDetailsInterestDays;
        private DirtyValue<decimal?>? _purchaseDetailsPurchasedPrincipal;
        private DirtyValue<string?>? _snapshotComments;
        private DirtyValue<string?>? _status;
        private DirtyValue<decimal?>? _wireAmount;

        /// <summary>
        /// CpaTrackingLog AnticipatedPurchaseDate
        /// </summary>
        public DateTime? AnticipatedPurchaseDate { get => _anticipatedPurchaseDate; set => SetField(ref _anticipatedPurchaseDate, value); }

        /// <summary>
        /// CpaTrackingLog CreatedByUserId
        /// </summary>
        public string? CreatedByUserId { get => _createdByUserId; set => SetField(ref _createdByUserId, value); }

        /// <summary>
        /// CpaTrackingLog CreatedByUserName
        /// </summary>
        public string? CreatedByUserName { get => _createdByUserName; set => SetField(ref _createdByUserName, value); }

        /// <summary>
        /// CpaTrackingLog CurrentPrincipal
        /// </summary>
        public decimal? CurrentPrincipal { get => _currentPrincipal; set => SetField(ref _currentPrincipal, value); }

        /// <summary>
        /// CpaTrackingLog DateUtc
        /// </summary>
        public DateTime? DateUtc { get => _dateUtc; set => SetField(ref _dateUtc, value); }

        /// <summary>
        /// CpaTrackingLog FinalBuyPrice
        /// </summary>
        public decimal? FinalBuyPrice { get => _finalBuyPrice; set => SetField(ref _finalBuyPrice, value); }

        /// <summary>
        /// CpaTrackingLog FirstPaymentDate
        /// </summary>
        public DateTime? FirstPaymentDate { get => _firstPaymentDate; set => SetField(ref _firstPaymentDate, value); }

        /// <summary>
        /// CpaTrackingLog FirstScheduledPaymentAmount
        /// </summary>
        public decimal? FirstScheduledPaymentAmount { get => _firstScheduledPaymentAmount; set => SetField(ref _firstScheduledPaymentAmount, value); }

        /// <summary>
        /// CpaTrackingLog Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// CpaTrackingLog LoanAmount
        /// </summary>
        public decimal? LoanAmount { get => _loanAmount; set => SetField(ref _loanAmount, value); }

        /// <summary>
        /// CpaTrackingLog PaymentHistoryCalculatedPurchasedPrincipal
        /// </summary>
        public decimal? PaymentHistoryCalculatedPurchasedPrincipal { get => _paymentHistoryCalculatedPurchasedPrincipal; set => SetField(ref _paymentHistoryCalculatedPurchasedPrincipal, value); }

        /// <summary>
        /// CpaTrackingLog PurchaseDate
        /// </summary>
        public DateTime? PurchaseDate { get => _purchaseDate; set => SetField(ref _purchaseDate, value); }

        /// <summary>
        /// CpaTrackingLog PurchaseDetailsInterest
        /// </summary>
        public decimal? PurchaseDetailsInterest { get => _purchaseDetailsInterest; set => SetField(ref _purchaseDetailsInterest, value); }

        /// <summary>
        /// CpaTrackingLog PurchaseDetailsInterestDays
        /// </summary>
        public int? PurchaseDetailsInterestDays { get => _purchaseDetailsInterestDays; set => SetField(ref _purchaseDetailsInterestDays, value); }

        /// <summary>
        /// CpaTrackingLog PurchaseDetailsPurchasedPrincipal
        /// </summary>
        public decimal? PurchaseDetailsPurchasedPrincipal { get => _purchaseDetailsPurchasedPrincipal; set => SetField(ref _purchaseDetailsPurchasedPrincipal, value); }

        /// <summary>
        /// CpaTrackingLog SnapshotComments
        /// </summary>
        public string? SnapshotComments { get => _snapshotComments; set => SetField(ref _snapshotComments, value); }

        /// <summary>
        /// CpaTrackingLog Status
        /// </summary>
        public string? Status { get => _status; set => SetField(ref _status, value); }

        /// <summary>
        /// CpaTrackingLog WireAmount
        /// </summary>
        public decimal? WireAmount { get => _wireAmount; set => SetField(ref _wireAmount, value); }
    }
}