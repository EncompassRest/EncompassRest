using System;
using EncompassRest.Loans.Enums;

namespace EncompassRest.Loans
{
    /// <summary>
    /// RepWarrantTracker
    /// </summary>
    [Entity(SerializeWholeListWhenDirty = true)]
    public sealed partial class RepWarrantTracker : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<string?>? _altId;
        private DirtyValue<decimal?>? _amount;
        private DirtyValue<StringEnumValue<BorrowerOrCoBorrower>>? _borrowerType;
        private DirtyValue<DateTime?>? _closeByDate;
        private DirtyValue<string?>? _comments;
        private DirtyValue<string?>? _employerName;
        private DirtyValue<bool?>? _entityDeleted;
        private DirtyValue<string?>? _id;
        private DirtyValue<StringEnumValue<IncomeType>>? _incomeType;
        private DirtyValue<StringEnumValue<Investor>>? _investor;
        private DirtyValue<string?>? _reportId;
        private DirtyValue<string?>? _reportType;
        private DirtyValue<bool?>? _status;
        private DirtyValue<string?>? _vendorMatch;
        private DirtyValue<string?>? _vendorName;
        private DirtyValue<StringEnumValue<VerificationType>>? _verificationType;

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income AltId [RWTNN99]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? AltId { get => _altId; set => SetField(ref _altId, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Amount [RWTNN13]
        /// </summary>
        public decimal? Amount { get => _amount; set => SetField(ref _amount, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Borrower Type [RWTNN03]
        /// </summary>
        public StringEnumValue<BorrowerOrCoBorrower> BorrowerType { get => _borrowerType; set => SetField(ref _borrowerType, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Close By Date [RWTNN09]
        /// </summary>
        public DateTime? CloseByDate { get => _closeByDate; set => SetField(ref _closeByDate, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Comments [RWTNN11]
        /// </summary>
        public string? Comments { get => _comments; set => SetField(ref _comments, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Employer Name [RWTNN05]
        /// </summary>
        public string? EmployerName { get => _employerName; set => SetField(ref _employerName, value); }

        /// <summary>
        /// RepWarrantTracker EntityDeleted
        /// </summary>
        public bool? EntityDeleted { get => _entityDeleted; set => SetField(ref _entityDeleted, value); }

        /// <summary>
        /// RepWarrantTracker Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Income Type [RWTNN04]
        /// </summary>
        public StringEnumValue<IncomeType> IncomeType { get => _incomeType; set => SetField(ref _incomeType, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Investor [RWTNN02]
        /// </summary>
        public StringEnumValue<Investor> Investor { get => _investor; set => SetField(ref _investor, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Report ID [RWTNN08]
        /// </summary>
        public string? ReportId { get => _reportId; set => SetField(ref _reportId, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Report Type [RWTNN07]
        /// </summary>
        public string? ReportType { get => _reportType; set => SetField(ref _reportType, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Status [RWTNN10]
        /// </summary>
        public bool? Status { get => _status; set => SetField(ref _status, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Vendor Match [RWTNN12]
        /// </summary>
        public string? VendorMatch { get => _vendorMatch; set => SetField(ref _vendorMatch, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Vendor Name [RWTNN06]
        /// </summary>
        public string? VendorName { get => _vendorName; set => SetField(ref _vendorName, value); }

        /// <summary>
        /// Rep and Warrant Tracker Employment and Income Verification Type [RWTNN01]
        /// </summary>
        public StringEnumValue<VerificationType> VerificationType { get => _verificationType; set => SetField(ref _verificationType, value); }
    }
}