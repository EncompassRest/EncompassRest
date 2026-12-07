using System;
using EncompassRest.Loans.Enums;

namespace EncompassRest.Loans
{
    /// <summary>
    /// Disaster
    /// </summary>
    [Entity(SerializeWholeListWhenDirty = true)]
    public sealed partial class Disaster : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<string?>? _altId;
        private DirtyValue<DateTime?>? _declarationDate;
        private DirtyValue<string?>? _declarationRequestNumber;
        private DirtyValue<string?>? _declarationTitle;
        private DirtyValue<StringEnumValue<DeclarationType>>? _declarationType;
        private DirtyValue<DateTime?>? _disasterCloseoutDate;
        private DirtyValue<string?>? _disasterNumber;
        private DirtyValue<bool?>? _entityDeleted;
        private DirtyValue<string?>? _femaDeclarationString;
        private DirtyValue<string?>? _fiscalYearDeclared;
        private DirtyValue<bool?>? _hmProgramDeclared;
        private DirtyValue<bool?>? _iaProgramDeclared;
        private DirtyValue<string?>? _id;
        private DirtyValue<bool?>? _ihProgramDeclared;
        private DirtyValue<DateTime?>? _incidentBeginDate;
        private DirtyValue<DateTime?>? _incidentEndDate;
        private DirtyValue<StringEnumValue<IncidentType>>? _incidentType;
        private DirtyValue<DateTime?>? _lastIaFilingDate;
        private DirtyValue<DateTime?>? _lastRefreshDate;
        private DirtyValue<bool?>? _paProgramDeclared;

        /// <summary>
        /// Disaster Declaration - ID [FEMANN99]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? AltId { get => _altId; set => SetField(ref _altId, value); }

        /// <summary>
        /// Disaster Declaration - Declaration Date [FEMANN04]
        /// </summary>
        public DateTime? DeclarationDate { get => _declarationDate; set => SetField(ref _declarationDate, value); }

        /// <summary>
        /// Disaster Declaration - Declaration Request Number [FEMANN15]
        /// </summary>
        public string? DeclarationRequestNumber { get => _declarationRequestNumber; set => SetField(ref _declarationRequestNumber, value); }

        /// <summary>
        /// Disaster Declaration - Declaration Title [FEMANN07]
        /// </summary>
        public string? DeclarationTitle { get => _declarationTitle; set => SetField(ref _declarationTitle, value); }

        /// <summary>
        /// Disaster Declaration - Declaration Type [FEMANN03]
        /// </summary>
        public StringEnumValue<DeclarationType> DeclarationType { get => _declarationType; set => SetField(ref _declarationType, value); }

        /// <summary>
        /// Disaster Declaration - Disaster Closeout Date [FEMANN14]
        /// </summary>
        public DateTime? DisasterCloseoutDate { get => _disasterCloseoutDate; set => SetField(ref _disasterCloseoutDate, value); }

        /// <summary>
        /// Disaster Declaration - Disaster Number [FEMANN02]
        /// </summary>
        public string? DisasterNumber { get => _disasterNumber; set => SetField(ref _disasterNumber, value); }

        /// <summary>
        /// Disaster EntityDeleted
        /// </summary>
        public bool? EntityDeleted { get => _entityDeleted; set => SetField(ref _entityDeleted, value); }

        /// <summary>
        /// Disaster Declaration - FEMA Declaration String [FEMANN01]
        /// </summary>
        public string? FemaDeclarationString { get => _femaDeclarationString; set => SetField(ref _femaDeclarationString, value); }

        /// <summary>
        /// Disaster Declaration - Fiscal Year Declared [FEMANN05]
        /// </summary>
        public string? FiscalYearDeclared { get => _fiscalYearDeclared; set => SetField(ref _fiscalYearDeclared, value); }

        /// <summary>
        /// Disaster Declaration - Hazard Mitigation Program Declared (HM) [FEMANN11]
        /// </summary>
        public bool? HmProgramDeclared { get => _hmProgramDeclared; set => SetField(ref _hmProgramDeclared, value); }

        /// <summary>
        /// Disaster Declaration - Individual Assistance Program Declared (IA) [FEMANN09]
        /// </summary>
        public bool? IaProgramDeclared { get => _iaProgramDeclared; set => SetField(ref _iaProgramDeclared, value); }

        /// <summary>
        /// Disaster Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Disaster Declaration - Individual Housing Program Declared (IH) [FEMANN08]
        /// </summary>
        public bool? IhProgramDeclared { get => _ihProgramDeclared; set => SetField(ref _ihProgramDeclared, value); }

        /// <summary>
        /// Disaster Declaration - Incident Begin Date [FEMANN12]
        /// </summary>
        public DateTime? IncidentBeginDate { get => _incidentBeginDate; set => SetField(ref _incidentBeginDate, value); }

        /// <summary>
        /// Disaster Declaration - Incident End Date [FEMANN13]
        /// </summary>
        public DateTime? IncidentEndDate { get => _incidentEndDate; set => SetField(ref _incidentEndDate, value); }

        /// <summary>
        /// Disaster Declaration - Incident Type [FEMANN06]
        /// </summary>
        public StringEnumValue<IncidentType> IncidentType { get => _incidentType; set => SetField(ref _incidentType, value); }

        /// <summary>
        /// Disaster Declaration - Last IA Filing Date [FEMANN16]
        /// </summary>
        public DateTime? LastIaFilingDate { get => _lastIaFilingDate; set => SetField(ref _lastIaFilingDate, value); }

        /// <summary>
        /// Disaster Declaration - Last Refresh Date [FEMANN17]
        /// </summary>
        public DateTime? LastRefreshDate { get => _lastRefreshDate; set => SetField(ref _lastRefreshDate, value); }

        /// <summary>
        /// Disaster Declaration - Public Assistance Program Declared (PA) [FEMANN10]
        /// </summary>
        public bool? PaProgramDeclared { get => _paProgramDeclared; set => SetField(ref _paProgramDeclared, value); }
    }
}