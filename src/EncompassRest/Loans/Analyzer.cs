using System;
using EncompassRest.Loans.Enums;

namespace EncompassRest.Loans
{
    /// <summary>
    /// Analyzer
    /// </summary>
    [Entity(PropertiesToAlwaysSerialize = nameof(AnalyzerType))]
    public sealed partial class Analyzer : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<string?>? _analyzerExclusionReason;
        private DirtyValue<StringEnumValue<AnalyzerType>>? _analyzerType;
        private DirtyValue<bool?>? _automate;
        private DirtyValue<string?>? _docProcessingStatus;
        private DirtyValue<bool?>? _eligible;
        private DirtyValue<bool?>? _exceptionIndicator;
        private DirtyValue<int?>? _exceptionsCount;
        private DirtyValue<bool?>? _exclusionIndicator;
        private DirtyValue<string?>? _exclusionReason;
        private DirtyValue<DateTime?>? _expirationDate;
        private DirtyValue<string?>? _id;
        private DirtyValue<StringEnumValue<State>>? _state;
        private DirtyValue<string?>? _status;

        /// <summary>
        /// Analyzer AnalyzerExclusionReason
        /// </summary>
        public string? AnalyzerExclusionReason { get => _analyzerExclusionReason; set => SetField(ref _analyzerExclusionReason, value); }

        /// <summary>
        /// Analyzer AnalyzerType
        /// </summary>
        public StringEnumValue<AnalyzerType> AnalyzerType { get => _analyzerType; set => SetField(ref _analyzerType, value); }

        /// <summary>
        /// Analyzer Automate
        /// </summary>
        public bool? Automate { get => _automate; set => SetField(ref _automate, value); }

        /// <summary>
        /// Analyzer DocProcessingStatus
        /// </summary>
        public string? DocProcessingStatus { get => _docProcessingStatus; set => SetField(ref _docProcessingStatus, value); }

        /// <summary>
        /// Analyzer Eligible
        /// </summary>
        public bool? Eligible { get => _eligible; set => SetField(ref _eligible, value); }

        /// <summary>
        /// Doc Validation Exception Exists [ANALYZER.X43]
        /// </summary>
        public bool? ExceptionIndicator { get => _exceptionIndicator; set => SetField(ref _exceptionIndicator, value); }

        /// <summary>
        /// Analyzer ExceptionsCount
        /// </summary>
        public int? ExceptionsCount { get => _exceptionsCount; set => SetField(ref _exceptionsCount, value); }

        /// <summary>
        /// Analyzer ExclusionIndicator
        /// </summary>
        public bool? ExclusionIndicator { get => _exclusionIndicator; set => SetField(ref _exclusionIndicator, value); }

        /// <summary>
        /// Analyzer ExclusionReason
        /// </summary>
        public string? ExclusionReason { get => _exclusionReason; set => SetField(ref _exclusionReason, value); }

        /// <summary>
        /// Analyzer ExpirationDate
        /// </summary>
        public DateTime? ExpirationDate { get => _expirationDate; set => SetField(ref _expirationDate, value); }

        /// <summary>
        /// Analyzer Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Analyzer State
        /// </summary>
        public StringEnumValue<State> State { get => _state; set => SetField(ref _state, value); }

        /// <summary>
        /// Analyzer Status
        /// </summary>
        public string? Status { get => _status; set => SetField(ref _status, value); }
    }
}