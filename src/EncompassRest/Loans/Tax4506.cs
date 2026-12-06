using System;
using EncompassRest.Loans.Enums;
using EncompassRest.Schema;

namespace EncompassRest.Loans
{
    /// <summary>
    /// Tax4506
    /// </summary>
    [Entity(PropertiesToAlwaysSerialize = nameof(HistoryIndicator) + "," + nameof(Tax4506TIndicator), SerializeWholeListWhenDirty = true)]
    public sealed partial class Tax4506 : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<bool?>? _accountTranscript;
        private DirtyValue<string?>? _address;
        private DirtyValue<StringEnumValue<Owner>>? _authorizedSignor;
        private DirtyValue<StringEnumValue<Owner>>? _authorizedSignorSpouse;
        private DirtyValue<StringEnumValue<CafOrRetentionRevocationAuthorization>>? _cafOrRetentionRevocationAuthorization;
        private DirtyValue<string?>? _city;
        private DirtyValue<string?>? _clientAddress;
        private DirtyValue<string?>? _clientCity;
        private DirtyValue<string?>? _clientName;
        private DirtyValue<string?>? _clientPhone;
        private DirtyValue<StringEnumValue<State>>? _clientState;
        private DirtyValue<string?>? _clientZip;
        private DirtyValue<decimal?>? _costForEachPeriod;
        private DirtyValue<string?>? _currentFirst;
        private DirtyValue<string?>? _currentLast;
        private DirtyValue<string?>? _customerFileNumber;
        private DirtyValue<string?>? _designeeAddress1;
        private DirtyValue<string?>? _designeeAddress2;
        private DirtyValue<string?>? _designeeAddress3;
        private DirtyValue<string?>? _designeeAddress4;
        private DirtyValue<string?>? _designeeAddress5;
        private DirtyValue<string?>? _designeeCafNumber1;
        private DirtyValue<string?>? _designeeCafNumber2;
        private DirtyValue<string?>? _designeeCafNumber3;
        private DirtyValue<string?>? _designeeCafNumber4;
        private DirtyValue<string?>? _designeeCafNumber5;
        private DirtyValue<string?>? _designeeCity1;
        private DirtyValue<string?>? _designeeCity2;
        private DirtyValue<string?>? _designeeCity3;
        private DirtyValue<string?>? _designeeCity4;
        private DirtyValue<string?>? _designeeCity5;
        private DirtyValue<string?>? _designeeFax1;
        private DirtyValue<string?>? _designeeFax2;
        private DirtyValue<string?>? _designeeFax3;
        private DirtyValue<string?>? _designeeFax4;
        private DirtyValue<string?>? _designeeFax5;
        private DirtyValue<string?>? _designeeName1;
        private DirtyValue<string?>? _designeeName2;
        private DirtyValue<string?>? _designeeName3;
        private DirtyValue<string?>? _designeeName4;
        private DirtyValue<string?>? _designeeName5;
        private DirtyValue<bool?>? _designeeNewAddress1;
        private DirtyValue<bool?>? _designeeNewAddress2;
        private DirtyValue<bool?>? _designeeNewAddress3;
        private DirtyValue<bool?>? _designeeNewAddress4;
        private DirtyValue<bool?>? _designeeNewAddress5;
        private DirtyValue<bool?>? _designeeNewFax1;
        private DirtyValue<bool?>? _designeeNewFax2;
        private DirtyValue<bool?>? _designeeNewFax3;
        private DirtyValue<bool?>? _designeeNewFax4;
        private DirtyValue<bool?>? _designeeNewFax5;
        private DirtyValue<bool?>? _designeeNewPhone1;
        private DirtyValue<bool?>? _designeeNewPhone2;
        private DirtyValue<bool?>? _designeeNewPhone3;
        private DirtyValue<bool?>? _designeeNewPhone4;
        private DirtyValue<bool?>? _designeeNewPhone5;
        private DirtyValue<bool?>? _designeeNoticesCommunicationsSent1;
        private DirtyValue<bool?>? _designeeNoticesCommunicationsSent2;
        private DirtyValue<bool?>? _designeeNoticesCommunicationsSent3;
        private DirtyValue<bool?>? _designeeNoticesCommunicationsSent4;
        private DirtyValue<bool?>? _designeeNoticesCommunicationsSent5;
        private DirtyValue<string?>? _designeePhone1;
        private DirtyValue<string?>? _designeePhone2;
        private DirtyValue<string?>? _designeePhone3;
        private DirtyValue<string?>? _designeePhone4;
        private DirtyValue<string?>? _designeePhone5;
        private DirtyValue<string?>? _designeePtin1;
        private DirtyValue<string?>? _designeePtin2;
        private DirtyValue<string?>? _designeePtin3;
        private DirtyValue<string?>? _designeePtin4;
        private DirtyValue<string?>? _designeePtin5;
        private DirtyValue<StringEnumValue<State>>? _designeeState1;
        private DirtyValue<StringEnumValue<State>>? _designeeState2;
        private DirtyValue<StringEnumValue<State>>? _designeeState3;
        private DirtyValue<StringEnumValue<State>>? _designeeState4;
        private DirtyValue<StringEnumValue<State>>? _designeeState5;
        private DirtyValue<string?>? _designeeZip1;
        private DirtyValue<string?>? _designeeZip2;
        private DirtyValue<string?>? _designeeZip3;
        private DirtyValue<string?>? _designeeZip4;
        private DirtyValue<string?>? _designeeZip5;
        private DirtyValue<string?>? _first;
        private DirtyValue<bool?>? _firstAuthorizedRepSigning;
        private DirtyValue<bool?>? _firstTaxpayer;
        private DirtyValue<string?>? _firstWageOrIncomeForm;
        private DirtyValue<bool?>? _formsSeriesTranscript;
        private DirtyValue<StringEnumValue<FormVersion>>? _formVersion;
        private DirtyValue<string?>? _historyId;
        private DirtyValue<bool?>? _historyIndicator;
        private DirtyValue<string?>? _id;
        private DirtyValue<bool?>? _ifTaxRecordNotFound;
        private DirtyValue<bool?>? _irs4506C;
        private DirtyValue<StringEnumValue<Irs4506CPrintVersion>>? _irs4506CPrintVersion;
        private DirtyValue<string?>? _last;
        private DirtyValue<DateTime?>? _lastUpdatedDate;
        private DirtyValue<int?>? _lastUpdatedHistory;
        private DirtyValue<string?>? _lastUpdatedTime;
        private DirtyValue<string?>? _middleInitial;
        private DirtyValue<bool?>? _notifiedIrsIdentityTheftIndicator;
        private DirtyValue<int?>? _numberOfPeriods;
        private DirtyValue<StringEnumValue<Person>>? _person;
        private DirtyValue<string?>? _planNumber;
        private DirtyValue<string?>? _previousFirstName;
        private DirtyValue<string?>? _previousLastName;
        private DirtyValue<string?>? _previousMiddleInitial;
        private DirtyValue<bool?>? _recordOfAccount;
        private DirtyValue<string?>? _requestorPhoneNumber;
        private DirtyValue<StringEnumValue<RequestorTitle>>? _requestorTitle;
        private DirtyValue<DateTime?>? _requestYear1;
        private DirtyValue<DateTime?>? _requestYear2;
        private DirtyValue<DateTime?>? _requestYear3;
        private DirtyValue<DateTime?>? _requestYear4;
        private DirtyValue<DateTime?>? _requestYear5;
        private DirtyValue<DateTime?>? _requestYear6;
        private DirtyValue<DateTime?>? _requestYear7;
        private DirtyValue<DateTime?>? _requestYear8;
        private DirtyValue<string?>? _returnAddress;
        private DirtyValue<string?>? _returnCity;
        private DirtyValue<StringEnumValue<State>>? _returnState;
        private DirtyValue<bool?>? _returnTranscript;
        private DirtyValue<string?>? _returnZip;
        private DirtyValue<bool?>? _secondAuthorizedRepSigning;
        private DirtyValue<bool?>? _secondTaxpayer;
        private DirtyValue<string?>? _secondWageOrIncomeForm;
        private DirtyValue<string?>? _selectedRecordNumber;
        private DirtyValue<string?>? _sendAddress;
        private DirtyValue<string?>? _sendCity;
        private DirtyValue<string?>? _sendFirst;
        private DirtyValue<string?>? _sendLast;
        private DirtyValue<string?>? _sendPhone;
        private DirtyValue<StringEnumValue<State>>? _sendState;
        private DirtyValue<string?>? _sendZip;
        private DirtyValue<bool?>? _signatoryAttestation;
        private DirtyValue<bool?>? _signatoryAttestationT;
        private DirtyValue<string?>? _sorMailboxId;
        private DirtyValue<string?>? _specificTaxMatters1;
        private DirtyValue<string?>? _specificTaxMatters2;
        private DirtyValue<string?>? _specificTaxMatters3;
        private DirtyValue<string?>? _spouseFirst;
        private DirtyValue<string?>? _spouseLast;
        private DirtyValue<string?>? _spouseMiddleInitial;
        private DirtyValue<string?>? _spousePreviousFirst;
        private DirtyValue<string?>? _spousePreviousLast;
        private DirtyValue<string?>? _spousePreviousMiddleInitial;
        private DirtyValue<string?>? _spouseSSN;
        private DirtyValue<bool?>? _spouseUseEIN;
        private DirtyValue<string?>? _sSN;
        private DirtyValue<StringEnumValue<State>>? _state;
        private DirtyValue<int?>? _tax4506Index;
        private DirtyValue<bool?>? _tax4506TIndicator;
        private DirtyValue<string?>? _taxFormNumber;
        private DirtyValue<StringEnumValue<TaxFormNumber1>>? _taxFormNumber1;
        private DirtyValue<StringEnumValue<TaxFormNumber2>>? _taxFormNumber2;
        private DirtyValue<StringEnumValue<TaxFormNumber3>>? _taxFormNumber3;
        private DirtyValue<bool?>? _theseCopiesMustBeCertified;
        private DirtyValue<string?>? _thirdWageOrIncomeForm;
        private DirtyValue<decimal?>? _totalCost;
        private DirtyValue<StringEnumValue<TypeofTax1>>? _typeofTax1;
        private DirtyValue<StringEnumValue<TypeofTax2>>? _typeofTax2;
        private DirtyValue<StringEnumValue<TypeofTax3>>? _typeofTax3;
        private DirtyValue<string?>? _uniqueIdentifierNumber;
        private DirtyValue<bool?>? _useEIN;
        private DirtyValue<bool?>? _useWellsFargoRules;
        private DirtyValue<bool?>? _verificationOfNonfiling;
        private DirtyValue<string?>? _yearsOrPeriods1;
        private DirtyValue<string?>? _yearsOrPeriods2;
        private DirtyValue<string?>? _yearsOrPeriods3;
        private DirtyValue<string?>? _zip;

        /// <summary>
        /// Tax4506 AccountTranscript [IRS4506.X47]
        /// </summary>
        [LoanFieldProperty(OptionsJson = "{\"Y\":\"b\"}")]
        public bool? AccountTranscript { get => _accountTranscript; set => SetField(ref _accountTranscript, value); }

        /// <summary>
        /// Tax4506 Address [IRS4506.X35]
        /// </summary>
        public string? Address { get => _address; set => SetField(ref _address, value); }

        /// <summary>
        /// Tax4506 AuthorizedSignor [IRS4506.X63]
        /// </summary>
        [LoanFieldProperty(OptionsJson = "{\"CoBorrower\":\"Co-Borrower\"}")]
        public StringEnumValue<Owner> AuthorizedSignor { get => _authorizedSignor; set => SetField(ref _authorizedSignor, value); }

        /// <summary>
        /// Tax4506 AuthorizedSignorSpouse [IRS4506.X64]
        /// </summary>
        [LoanFieldProperty(OptionsJson = "{\"CoBorrower\":\"Co-Borrower\"}")]
        public StringEnumValue<Owner> AuthorizedSignorSpouse { get => _authorizedSignorSpouse; set => SetField(ref _authorizedSignorSpouse, value); }

        /// <summary>
        /// IRS4506 T Record - Specific Use is Not on CAF or Retention/Revocation of Prior Tax Info Authorization [IRNN95]
        /// </summary>
        public StringEnumValue<CafOrRetentionRevocationAuthorization> CafOrRetentionRevocationAuthorization { get => _cafOrRetentionRevocationAuthorization; set => SetField(ref _cafOrRetentionRevocationAuthorization, value); }

        /// <summary>
        /// Tax4506 City [IRS4506.X36]
        /// </summary>
        public string? City { get => _city; set => SetField(ref _city, value); }

        /// <summary>
        /// Tax4506 ClientAddress [IRS4506.X81]
        /// </summary>
        public string? ClientAddress { get => _clientAddress; set => SetField(ref _clientAddress, value); }

        /// <summary>
        /// Tax4506 ClientCity [IRS4506.X82]
        /// </summary>
        public string? ClientCity { get => _clientCity; set => SetField(ref _clientCity, value); }

        /// <summary>
        /// Tax4506 ClientName [IRS4506.X79]
        /// </summary>
        public string? ClientName { get => _clientName; set => SetField(ref _clientName, value); }

        /// <summary>
        /// Tax4506 ClientPhone [IRS4506.X80]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? ClientPhone { get => _clientPhone; set => SetField(ref _clientPhone, value); }

        /// <summary>
        /// Tax4506 ClientState [IRS4506.X83]
        /// </summary>
        public StringEnumValue<State> ClientState { get => _clientState; set => SetField(ref _clientState, value); }

        /// <summary>
        /// Tax4506 ClientZip [IRS4506.X84]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? ClientZip { get => _clientZip; set => SetField(ref _clientZip, value); }

        /// <summary>
        /// Tax4506 CostForEachPeriod [IRS4506.X52]
        /// </summary>
        public decimal? CostForEachPeriod { get => _costForEachPeriod; set => SetField(ref _costForEachPeriod, value); }

        /// <summary>
        /// Tax4506 CurrentFirst [IRS4506.X39]
        /// </summary>
        public string? CurrentFirst { get => _currentFirst; set => SetField(ref _currentFirst, value); }

        /// <summary>
        /// Tax4506 CurrentLast [IRS4506.X40]
        /// </summary>
        public string? CurrentLast { get => _currentLast; set => SetField(ref _currentLast, value); }

        /// <summary>
        /// Tax4506 CustomerFileNumber [IRS4506.X77]
        /// </summary>
        public string? CustomerFileNumber { get => _customerFileNumber; set => SetField(ref _customerFileNumber, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Address 1 [IRNNA002]
        /// </summary>
        public string? DesigneeAddress1 { get => _designeeAddress1; set => SetField(ref _designeeAddress1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Address 2 [IRNNA015]
        /// </summary>
        public string? DesigneeAddress2 { get => _designeeAddress2; set => SetField(ref _designeeAddress2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Address 3 [IRNNA028]
        /// </summary>
        public string? DesigneeAddress3 { get => _designeeAddress3; set => SetField(ref _designeeAddress3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Address 4 [IRNNA041]
        /// </summary>
        public string? DesigneeAddress4 { get => _designeeAddress4; set => SetField(ref _designeeAddress4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Address 5 [IRNNA054]
        /// </summary>
        public string? DesigneeAddress5 { get => _designeeAddress5; set => SetField(ref _designeeAddress5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee CAF Number 1 [IRNNA007]
        /// </summary>
        public string? DesigneeCafNumber1 { get => _designeeCafNumber1; set => SetField(ref _designeeCafNumber1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee CAF Number 2 [IRNNA020]
        /// </summary>
        public string? DesigneeCafNumber2 { get => _designeeCafNumber2; set => SetField(ref _designeeCafNumber2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee CAF Number 3 [IRNNA033]
        /// </summary>
        public string? DesigneeCafNumber3 { get => _designeeCafNumber3; set => SetField(ref _designeeCafNumber3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee CAF Number 4 [IRNNA046]
        /// </summary>
        public string? DesigneeCafNumber4 { get => _designeeCafNumber4; set => SetField(ref _designeeCafNumber4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee CAF Number 5 [IRNNA059]
        /// </summary>
        public string? DesigneeCafNumber5 { get => _designeeCafNumber5; set => SetField(ref _designeeCafNumber5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee City 1 [IRNNA003]
        /// </summary>
        public string? DesigneeCity1 { get => _designeeCity1; set => SetField(ref _designeeCity1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee City 2 [IRNNA016]
        /// </summary>
        public string? DesigneeCity2 { get => _designeeCity2; set => SetField(ref _designeeCity2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee City 3 [IRNNA029]
        /// </summary>
        public string? DesigneeCity3 { get => _designeeCity3; set => SetField(ref _designeeCity3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee City 4 [IRNNA042]
        /// </summary>
        public string? DesigneeCity4 { get => _designeeCity4; set => SetField(ref _designeeCity4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee City 5 [IRNNA055]
        /// </summary>
        public string? DesigneeCity5 { get => _designeeCity5; set => SetField(ref _designeeCity5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Fax Number 1 [IRNNA010]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneeFax1 { get => _designeeFax1; set => SetField(ref _designeeFax1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Fax Number 2 [IRNNA023]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneeFax2 { get => _designeeFax2; set => SetField(ref _designeeFax2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Fax Number 3 [IRNNA036]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneeFax3 { get => _designeeFax3; set => SetField(ref _designeeFax3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Fax Number 4 [IRNNA049]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneeFax4 { get => _designeeFax4; set => SetField(ref _designeeFax4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Fax Number 5 [IRNNA062]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneeFax5 { get => _designeeFax5; set => SetField(ref _designeeFax5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Name 1 [IRNNA001]
        /// </summary>
        public string? DesigneeName1 { get => _designeeName1; set => SetField(ref _designeeName1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Name 2 [IRNNA014]
        /// </summary>
        public string? DesigneeName2 { get => _designeeName2; set => SetField(ref _designeeName2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Name 3 [IRNNA027]
        /// </summary>
        public string? DesigneeName3 { get => _designeeName3; set => SetField(ref _designeeName3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Name 4 [IRNNA040]
        /// </summary>
        public string? DesigneeName4 { get => _designeeName4; set => SetField(ref _designeeName4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Name 5 [IRNNA053]
        /// </summary>
        public string? DesigneeName5 { get => _designeeName5; set => SetField(ref _designeeName5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Address 1 [IRNNA011]
        /// </summary>
        public bool? DesigneeNewAddress1 { get => _designeeNewAddress1; set => SetField(ref _designeeNewAddress1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Address 2 [IRNNA024]
        /// </summary>
        public bool? DesigneeNewAddress2 { get => _designeeNewAddress2; set => SetField(ref _designeeNewAddress2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Address 3 [IRNNA037]
        /// </summary>
        public bool? DesigneeNewAddress3 { get => _designeeNewAddress3; set => SetField(ref _designeeNewAddress3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Address 4 [IRNNA050]
        /// </summary>
        public bool? DesigneeNewAddress4 { get => _designeeNewAddress4; set => SetField(ref _designeeNewAddress4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Address 5 [IRNNA063]
        /// </summary>
        public bool? DesigneeNewAddress5 { get => _designeeNewAddress5; set => SetField(ref _designeeNewAddress5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Fax 1 [IRNNA013]
        /// </summary>
        public bool? DesigneeNewFax1 { get => _designeeNewFax1; set => SetField(ref _designeeNewFax1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Fax 2 [IRNNA026]
        /// </summary>
        public bool? DesigneeNewFax2 { get => _designeeNewFax2; set => SetField(ref _designeeNewFax2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Fax 3 [IRNNA039]
        /// </summary>
        public bool? DesigneeNewFax3 { get => _designeeNewFax3; set => SetField(ref _designeeNewFax3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Fax 4 [IRNNA052]
        /// </summary>
        public bool? DesigneeNewFax4 { get => _designeeNewFax4; set => SetField(ref _designeeNewFax4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Fax 5 [IRNNA065]
        /// </summary>
        public bool? DesigneeNewFax5 { get => _designeeNewFax5; set => SetField(ref _designeeNewFax5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Phone 1 [IRNNA012]
        /// </summary>
        public bool? DesigneeNewPhone1 { get => _designeeNewPhone1; set => SetField(ref _designeeNewPhone1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Phone 2 [IRNNA025]
        /// </summary>
        public bool? DesigneeNewPhone2 { get => _designeeNewPhone2; set => SetField(ref _designeeNewPhone2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Phone 3 [IRNNA038]
        /// </summary>
        public bool? DesigneeNewPhone3 { get => _designeeNewPhone3; set => SetField(ref _designeeNewPhone3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Phone 4 [IRNNA051]
        /// </summary>
        public bool? DesigneeNewPhone4 { get => _designeeNewPhone4; set => SetField(ref _designeeNewPhone4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee has new Phone 5 [IRNNA064]
        /// </summary>
        public bool? DesigneeNewPhone5 { get => _designeeNewPhone5; set => SetField(ref _designeeNewPhone5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Notices and Communications are Sent 1 [IRNNA006]
        /// </summary>
        public bool? DesigneeNoticesCommunicationsSent1 { get => _designeeNoticesCommunicationsSent1; set => SetField(ref _designeeNoticesCommunicationsSent1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Notices and Communications are Sent 2 [IRNNA019]
        /// </summary>
        public bool? DesigneeNoticesCommunicationsSent2 { get => _designeeNoticesCommunicationsSent2; set => SetField(ref _designeeNoticesCommunicationsSent2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Notices and Communications are Sent 3 [IRNNA032]
        /// </summary>
        public bool? DesigneeNoticesCommunicationsSent3 { get => _designeeNoticesCommunicationsSent3; set => SetField(ref _designeeNoticesCommunicationsSent3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Notices and Communications are Sent 4 [IRNNA045]
        /// </summary>
        public bool? DesigneeNoticesCommunicationsSent4 { get => _designeeNoticesCommunicationsSent4; set => SetField(ref _designeeNoticesCommunicationsSent4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Notices and Communications are Sent 5 [IRNNA058]
        /// </summary>
        public bool? DesigneeNoticesCommunicationsSent5 { get => _designeeNoticesCommunicationsSent5; set => SetField(ref _designeeNoticesCommunicationsSent5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Phone Number 1 [IRNNA009]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneePhone1 { get => _designeePhone1; set => SetField(ref _designeePhone1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Phone Number 2 [IRNNA022]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneePhone2 { get => _designeePhone2; set => SetField(ref _designeePhone2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Phone Number 3 [IRNNA035]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneePhone3 { get => _designeePhone3; set => SetField(ref _designeePhone3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Phone Number 4 [IRNNA048]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneePhone4 { get => _designeePhone4; set => SetField(ref _designeePhone4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Phone Number 5 [IRNNA061]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? DesigneePhone5 { get => _designeePhone5; set => SetField(ref _designeePhone5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee PTIN 1 [IRNNA008]
        /// </summary>
        public string? DesigneePtin1 { get => _designeePtin1; set => SetField(ref _designeePtin1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee PTIN 2 [IRNNA021]
        /// </summary>
        public string? DesigneePtin2 { get => _designeePtin2; set => SetField(ref _designeePtin2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee PTIN 3 [IRNNA034]
        /// </summary>
        public string? DesigneePtin3 { get => _designeePtin3; set => SetField(ref _designeePtin3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee PTIN 4 [IRNNA047]
        /// </summary>
        public string? DesigneePtin4 { get => _designeePtin4; set => SetField(ref _designeePtin4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee PTIN 5 [IRNNA060]
        /// </summary>
        public string? DesigneePtin5 { get => _designeePtin5; set => SetField(ref _designeePtin5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee State 1 [IRNNA004]
        /// </summary>
        public StringEnumValue<State> DesigneeState1 { get => _designeeState1; set => SetField(ref _designeeState1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee State 2 [IRNNA017]
        /// </summary>
        public StringEnumValue<State> DesigneeState2 { get => _designeeState2; set => SetField(ref _designeeState2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee State 3 [IRNNA030]
        /// </summary>
        public StringEnumValue<State> DesigneeState3 { get => _designeeState3; set => SetField(ref _designeeState3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee State 4 [IRNNA043]
        /// </summary>
        public StringEnumValue<State> DesigneeState4 { get => _designeeState4; set => SetField(ref _designeeState4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee State 5 [IRNNA056]
        /// </summary>
        public StringEnumValue<State> DesigneeState5 { get => _designeeState5; set => SetField(ref _designeeState5, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Zip 1 [IRNNA005]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? DesigneeZip1 { get => _designeeZip1; set => SetField(ref _designeeZip1, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Zip 2 [IRNNA018]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? DesigneeZip2 { get => _designeeZip2; set => SetField(ref _designeeZip2, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Zip 3 [IRNNA031]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? DesigneeZip3 { get => _designeeZip3; set => SetField(ref _designeeZip3, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Zip 4 [IRNNA044]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? DesigneeZip4 { get => _designeeZip4; set => SetField(ref _designeeZip4, value); }

        /// <summary>
        /// IRS4506 T Record - Designee Zip 5 [IRNNA057]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? DesigneeZip5 { get => _designeeZip5; set => SetField(ref _designeeZip5, value); }

        /// <summary>
        /// Tax4506 First [IRS4506.X2]
        /// </summary>
        public string? First { get => _first; set => SetField(ref _first, value); }

        /// <summary>
        /// Tax4506 FirstAuthorizedRepSigning [IRS4506.X90]
        /// </summary>
        public bool? FirstAuthorizedRepSigning { get => _firstAuthorizedRepSigning; set => SetField(ref _firstAuthorizedRepSigning, value); }

        /// <summary>
        /// Tax4506 FirstTaxpayer [IRS4506.X88]
        /// </summary>
        public bool? FirstTaxpayer { get => _firstTaxpayer; set => SetField(ref _firstTaxpayer, value); }

        /// <summary>
        /// Tax4506 FirstWageOrIncomeForm [IRS4506.X85]
        /// </summary>
        public string? FirstWageOrIncomeForm { get => _firstWageOrIncomeForm; set => SetField(ref _firstWageOrIncomeForm, value); }

        /// <summary>
        /// Tax4506 FormsSeriesTranscript [IRS4506.X50]
        /// </summary>
        public bool? FormsSeriesTranscript { get => _formsSeriesTranscript; set => SetField(ref _formsSeriesTranscript, value); }

        /// <summary>
        /// Tax4506 FormVersion [IRS4506.X93]
        /// </summary>
        public StringEnumValue<FormVersion> FormVersion { get => _formVersion; set => SetField(ref _formVersion, value); }

        /// <summary>
        /// Tax4506 HistoryId [IRNN63], [ARNN63]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? HistoryId { get => _historyId; set => SetField(ref _historyId, value); }

        /// <summary>
        /// Tax4506 HistoryIndicator
        /// </summary>
        public bool? HistoryIndicator { get => _historyIndicator; set => SetField(ref _historyIndicator, value); }

        /// <summary>
        /// Tax4506 Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Tax4506 IfTaxRecordNotFound [IRS4506.X14]
        /// </summary>
        [LoanFieldProperty(OptionsJson = "{\"Y\":\"If we cannot find the tax return, we will refund the fee. If the refund should go to the third party listed on line 5, check here.\"}")]
        public bool? IfTaxRecordNotFound { get => _ifTaxRecordNotFound; set => SetField(ref _ifTaxRecordNotFound, value); }

        /// <summary>
        /// Use IRS 4506-C [IRS4506.X67]
        /// </summary>
        public bool? Irs4506C { get => _irs4506C; set => SetField(ref _irs4506C, value); }

        /// <summary>
        /// IRS 4506-C Print Version [IRS4506.X92]
        /// </summary>
        public StringEnumValue<Irs4506CPrintVersion> Irs4506CPrintVersion { get => _irs4506CPrintVersion; set => SetField(ref _irs4506CPrintVersion, value); }

        /// <summary>
        /// Tax4506 Last [IRS4506.X3]
        /// </summary>
        public string? Last { get => _last; set => SetField(ref _last, value); }

        /// <summary>
        /// Tax4506 LastUpdatedDate [IRNN61], [ARNN61]
        /// </summary>
        public DateTime? LastUpdatedDate { get => _lastUpdatedDate; set => SetField(ref _lastUpdatedDate, value); }

        /// <summary>
        /// Tax4506 LastUpdatedHistory [IR0099], [AR0099]
        /// </summary>
        public int? LastUpdatedHistory { get => _lastUpdatedHistory; set => SetField(ref _lastUpdatedHistory, value); }

        /// <summary>
        /// Tax4506 LastUpdatedTime [IRNN62], [ARNN62]
        /// </summary>
        public string? LastUpdatedTime { get => _lastUpdatedTime; set => SetField(ref _lastUpdatedTime, value); }

        /// <summary>
        /// Tax4506 MiddleInitial [IRS4506.X68]
        /// </summary>
        public string? MiddleInitial { get => _middleInitial; set => SetField(ref _middleInitial, value); }

        /// <summary>
        /// Tax4506 NotifiedIrsIdentityTheftIndicator [IRS4506.X60]
        /// </summary>
        [LoanFieldProperty(OptionsJson = "{\"Y\":\"Y\",\"N\":\"N\"}")]
        public bool? NotifiedIrsIdentityTheftIndicator { get => _notifiedIrsIdentityTheftIndicator; set => SetField(ref _notifiedIrsIdentityTheftIndicator, value); }

        /// <summary>
        /// Tax4506 NumberOfPeriods [IRS4506.X31]
        /// </summary>
        public int? NumberOfPeriods { get => _numberOfPeriods; set => SetField(ref _numberOfPeriods, value); }

        /// <summary>
        /// Tax4506 Person [IRS4506.X1]
        /// </summary>
        public StringEnumValue<Person> Person { get => _person; set => SetField(ref _person, value); }

        /// <summary>
        /// IRS4506 T Record - Plan Number [IRNN94]
        /// </summary>
        public string? PlanNumber { get => _planNumber; set => SetField(ref _planNumber, value); }

        /// <summary>
        /// Tax4506 PreviousFirstName [IRS4506.X70]
        /// </summary>
        public string? PreviousFirstName { get => _previousFirstName; set => SetField(ref _previousFirstName, value); }

        /// <summary>
        /// Tax4506 PreviousLastName [IRS4506.X72]
        /// </summary>
        public string? PreviousLastName { get => _previousLastName; set => SetField(ref _previousLastName, value); }

        /// <summary>
        /// Tax4506 PreviousMiddleInitial [IRS4506.X71]
        /// </summary>
        public string? PreviousMiddleInitial { get => _previousMiddleInitial; set => SetField(ref _previousMiddleInitial, value); }

        /// <summary>
        /// Tax4506 RecordOfAccount [IRS4506.X48]
        /// </summary>
        [LoanFieldProperty(OptionsJson = "{\"Y\":\"c\"}")]
        public bool? RecordOfAccount { get => _recordOfAccount; set => SetField(ref _recordOfAccount, value); }

        /// <summary>
        /// Tax4506 RequestorPhoneNumber [IRS4506.X27]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? RequestorPhoneNumber { get => _requestorPhoneNumber; set => SetField(ref _requestorPhoneNumber, value); }

        /// <summary>
        /// Tax4506 RequestorTitle [IRS4506.X28]
        /// </summary>
        public StringEnumValue<RequestorTitle> RequestorTitle { get => _requestorTitle; set => SetField(ref _requestorTitle, value); }

        /// <summary>
        /// Tax4506 RequestYear1 [IRS4506.X25]
        /// </summary>
        public DateTime? RequestYear1 { get => _requestYear1; set => SetField(ref _requestYear1, value); }

        /// <summary>
        /// Tax4506 RequestYear2 [IRS4506.X26]
        /// </summary>
        public DateTime? RequestYear2 { get => _requestYear2; set => SetField(ref _requestYear2, value); }

        /// <summary>
        /// Tax4506 RequestYear3 [IRS4506.X29]
        /// </summary>
        public DateTime? RequestYear3 { get => _requestYear3; set => SetField(ref _requestYear3, value); }

        /// <summary>
        /// Tax4506 RequestYear4 [IRS4506.X30]
        /// </summary>
        public DateTime? RequestYear4 { get => _requestYear4; set => SetField(ref _requestYear4, value); }

        /// <summary>
        /// Tax4506 RequestYear5 [IRS4506.X53]
        /// </summary>
        public DateTime? RequestYear5 { get => _requestYear5; set => SetField(ref _requestYear5, value); }

        /// <summary>
        /// Tax4506 RequestYear6 [IRS4506.X54]
        /// </summary>
        public DateTime? RequestYear6 { get => _requestYear6; set => SetField(ref _requestYear6, value); }

        /// <summary>
        /// Tax4506 RequestYear7 [IRS4506.X55]
        /// </summary>
        public DateTime? RequestYear7 { get => _requestYear7; set => SetField(ref _requestYear7, value); }

        /// <summary>
        /// Tax4506 RequestYear8 [IRS4506.X56]
        /// </summary>
        public DateTime? RequestYear8 { get => _requestYear8; set => SetField(ref _requestYear8, value); }

        /// <summary>
        /// Tax4506 ReturnAddress [IRS4506.X41]
        /// </summary>
        public string? ReturnAddress { get => _returnAddress; set => SetField(ref _returnAddress, value); }

        /// <summary>
        /// Tax4506 ReturnCity [IRS4506.X42]
        /// </summary>
        public string? ReturnCity { get => _returnCity; set => SetField(ref _returnCity, value); }

        /// <summary>
        /// Tax4506 ReturnState [IRS4506.X43]
        /// </summary>
        public StringEnumValue<State> ReturnState { get => _returnState; set => SetField(ref _returnState, value); }

        /// <summary>
        /// Tax4506 ReturnTranscript [IRS4506.X46]
        /// </summary>
        [LoanFieldProperty(OptionsJson = "{\"Y\":\"a\"}")]
        public bool? ReturnTranscript { get => _returnTranscript; set => SetField(ref _returnTranscript, value); }

        /// <summary>
        /// Tax4506 ReturnZip [IRS4506.X44]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? ReturnZip { get => _returnZip; set => SetField(ref _returnZip, value); }

        /// <summary>
        /// Tax4506 SecondAuthorizedRepSigning [IRS4506.X91]
        /// </summary>
        public bool? SecondAuthorizedRepSigning { get => _secondAuthorizedRepSigning; set => SetField(ref _secondAuthorizedRepSigning, value); }

        /// <summary>
        /// Tax4506 SecondTaxpayer [IRS4506.X89]
        /// </summary>
        public bool? SecondTaxpayer { get => _secondTaxpayer; set => SetField(ref _secondTaxpayer, value); }

        /// <summary>
        /// Tax4506 SecondWageOrIncomeForm [IRS4506.X86]
        /// </summary>
        public string? SecondWageOrIncomeForm { get => _secondWageOrIncomeForm; set => SetField(ref _secondWageOrIncomeForm, value); }

        /// <summary>
        /// IRS - Selected Record Number [IRS4506.X98]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? SelectedRecordNumber { get => _selectedRecordNumber; set => SetField(ref _selectedRecordNumber, value); }

        /// <summary>
        /// Tax4506 SendAddress [IRS4506.X10]
        /// </summary>
        public string? SendAddress { get => _sendAddress; set => SetField(ref _sendAddress, value); }

        /// <summary>
        /// Tax4506 SendCity [IRS4506.X11]
        /// </summary>
        public string? SendCity { get => _sendCity; set => SetField(ref _sendCity, value); }

        /// <summary>
        /// Tax4506 SendFirst [IRS4506.X8]
        /// </summary>
        public string? SendFirst { get => _sendFirst; set => SetField(ref _sendFirst, value); }

        /// <summary>
        /// Tax4506 SendLast [IRS4506.X9]
        /// </summary>
        public string? SendLast { get => _sendLast; set => SetField(ref _sendLast, value); }

        /// <summary>
        /// Tax4506 SendPhone [IRS4506.X45]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE)]
        public string? SendPhone { get => _sendPhone; set => SetField(ref _sendPhone, value); }

        /// <summary>
        /// Tax4506 SendState [IRS4506.X12]
        /// </summary>
        public StringEnumValue<State> SendState { get => _sendState; set => SetField(ref _sendState, value); }

        /// <summary>
        /// Tax4506 SendZip [IRS4506.X13]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? SendZip { get => _sendZip; set => SetField(ref _sendZip, value); }

        /// <summary>
        /// Tax4506 SignatoryAttestation [IRS4506.X61]
        /// </summary>
        public bool? SignatoryAttestation { get => _signatoryAttestation; set => SetField(ref _signatoryAttestation, value); }

        /// <summary>
        /// IRS 4506T - Signatory Attestation [IRS4506.X62]
        /// </summary>
        public bool? SignatoryAttestationT { get => _signatoryAttestationT; set => SetField(ref _signatoryAttestationT, value); }

        /// <summary>
        /// Tax4506 SorMailboxId [IRS4506.X76]
        /// </summary>
        public string? SorMailboxId { get => _sorMailboxId; set => SetField(ref _sorMailboxId, value); }

        /// <summary>
        /// IRS4506 T Record - Specific Tax Matters 1 [IRNNA069]
        /// </summary>
        public string? SpecificTaxMatters1 { get => _specificTaxMatters1; set => SetField(ref _specificTaxMatters1, value); }

        /// <summary>
        /// IRS4506 T Record - Specific Tax Matters 2 [IRNNA073]
        /// </summary>
        public string? SpecificTaxMatters2 { get => _specificTaxMatters2; set => SetField(ref _specificTaxMatters2, value); }

        /// <summary>
        /// IRS4506 T Record - Specific Tax Matters 3 [IRNNA077]
        /// </summary>
        public string? SpecificTaxMatters3 { get => _specificTaxMatters3; set => SetField(ref _specificTaxMatters3, value); }

        /// <summary>
        /// Tax4506 SpouseFirst [IRS4506.X6]
        /// </summary>
        public string? SpouseFirst { get => _spouseFirst; set => SetField(ref _spouseFirst, value); }

        /// <summary>
        /// Tax4506 SpouseLast [IRS4506.X7]
        /// </summary>
        public string? SpouseLast { get => _spouseLast; set => SetField(ref _spouseLast, value); }

        /// <summary>
        /// Tax4506 SpouseMiddleInitial [IRS4506.X69]
        /// </summary>
        public string? SpouseMiddleInitial { get => _spouseMiddleInitial; set => SetField(ref _spouseMiddleInitial, value); }

        /// <summary>
        /// Tax4506 SpousePreviousFirst [IRS4506.X73]
        /// </summary>
        public string? SpousePreviousFirst { get => _spousePreviousFirst; set => SetField(ref _spousePreviousFirst, value); }

        /// <summary>
        /// Tax4506 SpousePreviousLast [IRS4506.X75]
        /// </summary>
        public string? SpousePreviousLast { get => _spousePreviousLast; set => SetField(ref _spousePreviousLast, value); }

        /// <summary>
        /// Tax4506 SpousePreviousMiddleInitial [IRS4506.X74]
        /// </summary>
        public string? SpousePreviousMiddleInitial { get => _spousePreviousMiddleInitial; set => SetField(ref _spousePreviousMiddleInitial, value); }

        /// <summary>
        /// Tax4506 SpouseSSN [IRS4506.X5]
        /// </summary>
        public string? SpouseSSN { get => _spouseSSN; set => SetField(ref _spouseSSN, value); }

        /// <summary>
        /// Tax4506 SpouseUseEIN [IRS4506.X58]
        /// </summary>
        public bool? SpouseUseEIN { get => _spouseUseEIN; set => SetField(ref _spouseUseEIN, value); }

        /// <summary>
        /// Tax4506 SSN [IRS4506.X4]
        /// </summary>
        public string? SSN { get => _sSN; set => SetField(ref _sSN, value); }

        /// <summary>
        /// Tax4506 State [IRS4506.X37]
        /// </summary>
        public StringEnumValue<State> State { get => _state; set => SetField(ref _state, value); }

        /// <summary>
        /// Tax4506 Tax4506Index
        /// </summary>
        public int? Tax4506Index { get => _tax4506Index; set => SetField(ref _tax4506Index, value); }

        /// <summary>
        /// Tax4506 Tax4506TIndicator
        /// </summary>
        public bool? Tax4506TIndicator { get => _tax4506TIndicator; set => SetField(ref _tax4506TIndicator, value); }

        /// <summary>
        /// Tax4506 TaxFormNumber [IRS4506.X24]
        /// </summary>
        public string? TaxFormNumber { get => _taxFormNumber; set => SetField(ref _taxFormNumber, value); }

        /// <summary>
        /// IRS4506 T Record - Tax Form Number 1 [IRNNA067]
        /// </summary>
        public StringEnumValue<TaxFormNumber1> TaxFormNumber1 { get => _taxFormNumber1; set => SetField(ref _taxFormNumber1, value); }

        /// <summary>
        /// IRS4506 T Record - Tax Form Number 2 [IRNNA071]
        /// </summary>
        public StringEnumValue<TaxFormNumber2> TaxFormNumber2 { get => _taxFormNumber2; set => SetField(ref _taxFormNumber2, value); }

        /// <summary>
        /// IRS4506 T Record - Tax Form Number 3 [IRNNA075]
        /// </summary>
        public StringEnumValue<TaxFormNumber3> TaxFormNumber3 { get => _taxFormNumber3; set => SetField(ref _taxFormNumber3, value); }

        /// <summary>
        /// Tax4506 TheseCopiesMustBeCertified [IRS4506.X18]
        /// </summary>
        [LoanFieldProperty(OptionsJson = "{\"Y\":\"Copies must be certified for court or administrative proceedings\"}")]
        public bool? TheseCopiesMustBeCertified { get => _theseCopiesMustBeCertified; set => SetField(ref _theseCopiesMustBeCertified, value); }

        /// <summary>
        /// Tax4506 ThirdWageOrIncomeForm [IRS4506.X87]
        /// </summary>
        public string? ThirdWageOrIncomeForm { get => _thirdWageOrIncomeForm; set => SetField(ref _thirdWageOrIncomeForm, value); }

        /// <summary>
        /// Tax4506 TotalCost [IRS4506.X32]
        /// </summary>
        public decimal? TotalCost { get => _totalCost; set => SetField(ref _totalCost, value); }

        /// <summary>
        /// IRS4506 T Record - Type of Tax Information 1 [IRNNA066]
        /// </summary>
        public StringEnumValue<TypeofTax1> TypeofTax1 { get => _typeofTax1; set => SetField(ref _typeofTax1, value); }

        /// <summary>
        /// IRS4506 T Record - Type of Tax Information 2 [IRNNA070]
        /// </summary>
        public StringEnumValue<TypeofTax2> TypeofTax2 { get => _typeofTax2; set => SetField(ref _typeofTax2, value); }

        /// <summary>
        /// IRS4506 T Record - Type of Tax Information 3 [IRNNA074]
        /// </summary>
        public StringEnumValue<TypeofTax3> TypeofTax3 { get => _typeofTax3; set => SetField(ref _typeofTax3, value); }

        /// <summary>
        /// Tax4506 UniqueIdentifierNumber [IRS4506.X78]
        /// </summary>
        public string? UniqueIdentifierNumber { get => _uniqueIdentifierNumber; set => SetField(ref _uniqueIdentifierNumber, value); }

        /// <summary>
        /// Tax4506 UseEIN [IRS4506.X57]
        /// </summary>
        public bool? UseEIN { get => _useEIN; set => SetField(ref _useEIN, value); }

        /// <summary>
        /// Tax4506 UseWellsFargoRules [IRS4506.X59]
        /// </summary>
        public bool? UseWellsFargoRules { get => _useWellsFargoRules; set => SetField(ref _useWellsFargoRules, value); }

        /// <summary>
        /// Tax4506 VerificationOfNonfiling [IRS4506.X49]
        /// </summary>
        public bool? VerificationOfNonfiling { get => _verificationOfNonfiling; set => SetField(ref _verificationOfNonfiling, value); }

        /// <summary>
        /// IRS4506 T Record - Years or Periods 1 [IRNNA068]
        /// </summary>
        public string? YearsOrPeriods1 { get => _yearsOrPeriods1; set => SetField(ref _yearsOrPeriods1, value); }

        /// <summary>
        /// IRS4506 T Record - Years or Periods 2 [IRNNA072]
        /// </summary>
        public string? YearsOrPeriods2 { get => _yearsOrPeriods2; set => SetField(ref _yearsOrPeriods2, value); }

        /// <summary>
        /// IRS4506 T Record - Years or Periods 3 [IRNNA076]
        /// </summary>
        public string? YearsOrPeriods3 { get => _yearsOrPeriods3; set => SetField(ref _yearsOrPeriods3, value); }

        /// <summary>
        /// Tax4506 Zip [IRS4506.X38]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? Zip { get => _zip; set => SetField(ref _zip, value); }
    }
}