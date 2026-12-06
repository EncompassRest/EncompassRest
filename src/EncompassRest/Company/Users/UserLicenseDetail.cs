using System;

namespace EncompassRest.Company.Users
{
    /// <summary>
    /// UserLicenseDetail
    /// </summary>
    public sealed class UserLicenseDetail : DirtyExtensibleObject
    {
        private DirtyValue<StringEnumValue<State>>? _state;
        private DirtyValue<bool>? _enabled;
        private DirtyValue<string?>? _license;
        private DirtyValue<DateTime?>? _expirationDate;
        private DirtyValue<DateTime?>? _issueDate;
        private DirtyValue<DateTime?>? _startDate;
        private DirtyValue<string?>? _licenseStatus;
        private DirtyValue<DateTime?>? _statusDate;
        private DirtyValue<DateTime?>? _lastCheckedDate;

        /// <summary>
        /// UserLicenseDetail State
        /// </summary>
        public StringEnumValue<State> State { get => _state; set => SetField(ref _state, value); }

        /// <summary>
        /// UserLicenseDetail Enabled
        /// </summary>
        public bool Enabled { get => _enabled; set => SetField(ref _enabled, value); }

        /// <summary>
        /// UserLicenseDetail License
        /// </summary>
        public string? License { get => _license; set => SetField(ref _license, value); }

        /// <summary>
        /// UserLicenseDetail ExpirationDate
        /// </summary>
        public DateTime? ExpirationDate { get => _expirationDate; set => SetField(ref _expirationDate, value); }

        /// <summary>
        /// UserLicenseDetail IssueDate
        /// </summary>
        public DateTime? IssueDate { get => _issueDate; set => SetField(ref _issueDate, value); }

        /// <summary>
        /// Date the license became effective.
        /// </summary>
        public DateTime? StartDate { get => _startDate; set => SetField(ref _startDate, value); }

        /// <summary>
        /// License status returned by Encompass, for example Active or Inactive.
        /// </summary>
        public string? LicenseStatus { get => _licenseStatus; set => SetField(ref _licenseStatus, value); }

        /// <summary>
        /// Date the current <see cref="LicenseStatus"/> was applied.
        /// </summary>
        public DateTime? StatusDate { get => _statusDate; set => SetField(ref _statusDate, value); }

        /// <summary>
        /// Date Encompass last checked the license.
        /// </summary>
        public DateTime? LastCheckedDate { get => _lastCheckedDate; set => SetField(ref _lastCheckedDate, value); }
    }
}