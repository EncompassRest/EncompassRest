using System;
using EncompassRest.Loans.Enums;
using EncompassRest.Schema;

namespace EncompassRest.Loans
{
    /// <summary>
    /// Valuation
    /// </summary>
    [Entity(SerializeWholeListWhenDirty = true)]
    public sealed partial class Valuation : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<string?>? _acreageAreaDescription;
        private DirtyValue<decimal?>? _acreageValue;
        private DirtyValue<int?>? _aduCount;
        private DirtyValue<string?>? _altId;
        private DirtyValue<decimal?>? _annualMaintenanceAssessment;
        private DirtyValue<string?>? _appraisalAddressCounty;
        private DirtyValue<DateTime?>? _appraisalApptDate;
        private DirtyValue<string?>? _appraisalCountyName;
        private DirtyValue<DateTime?>? _appraisalEffectiveDate;
        private DirtyValue<DateTime?>? _appraisalExpirationDate;
        private DirtyValue<DateTime?>? _appraisalFinalInspectionDate;
        private DirtyValue<bool?>? _appraisalFinalInspectionFlag;
        private DirtyValue<StringEnumValue<FloodZone>>? _appraisalFloodZone;
        private DirtyValue<bool?>? _appraisalIsMade;
        private DirtyValue<string?>? _appraisalLegalDescription1;
        private DirtyValue<string?>? _appraisalLegalDescription2;
        private DirtyValue<StringEnumValue<AppraisalPropertyType>>? _appraisalPropertyType;
        private DirtyValue<string?>? _appraisalReviewStatus;
        private DirtyValue<string?>? _appraisalUsage;
        private DirtyValue<string?>? _appraisedCondition;
        private DirtyValue<decimal?>? _appraisedValue;
        private DirtyValue<string?>? _appraiserCompanyName;
        private DirtyValue<DateTime?>? _appraiserLicenseExpirationDate;
        private DirtyValue<string?>? _appraiserName;
        private DirtyValue<string?>? _appraisersLicenseNumber;
        private DirtyValue<string?>? _appraisersPropertyAddress1;
        private DirtyValue<string?>? _appraisersPropertyAddress2;
        private DirtyValue<string?>? _appraisersStateLicenseNumber;
        private DirtyValue<string?>? _appraiserSupervisorsName;
        private DirtyValue<decimal?>? _avmAppraisedValue;
        private DirtyValue<string?>? _avmConfidenceScore;
        private DirtyValue<DateTime?>? _avmOrderDate;
        private DirtyValue<string?>? _avmOrderNumber;
        private DirtyValue<string?>? _avmType;
        private DirtyValue<StringEnumValue<BuildingStatusType>>? _buildingStatus;
        private DirtyValue<string?>? _censusTrack;
        private DirtyValue<string?>? _certificationLicenseType;
        private DirtyValue<int?>? _cmsGaarScore;
        private DirtyValue<string?>? _condoProjectStatusType;
        private DirtyValue<int?>? _coopMonthlyMaintenanceFee;
        private DirtyValue<int?>? _coopNumberOfShares;
        private DirtyValue<int?>? _coopProRataShareFinancing;
        private DirtyValue<int?>? _coopProRataShareOfEachLien;
        private DirtyValue<int?>? _coopSharesIssuedAndOutstanding;
        private DirtyValue<decimal?>? _cuScore;
        private DirtyValue<string?>? _customerPrice;
        private DirtyValue<DateTime?>? _dateOfSale;
        private DirtyValue<string?>? _digitalAppraisalId;
        private DirtyValue<string?>? _digitalAppraisalViewed;
        private DirtyValue<int?>? _effectiveAge;
        private DirtyValue<bool?>? _energyEfficientIndicator;
        private DirtyValue<bool?>? _entityDeleted;
        private DirtyValue<string?>? _estimatedCostAmount;
        private DirtyValue<decimal?>? _estValueOfRepairs;
        private DirtyValue<bool?>? _finalAppraisalIndicator;
        private DirtyValue<bool?>? _finalInspectionReqIndicator;
        private DirtyValue<string?>? _grossBuildingAreaSquareFeetCount;
        private DirtyValue<decimal?>? _hoaBudgetedAssessmentIncome;
        private DirtyValue<decimal?>? _hoaBudgetedReplacementReserves;
        private DirtyValue<decimal?>? _hoaDuesAmount;
        private DirtyValue<StringEnumValue<HoaDuesPeriod>>? _hoaDuesPeriod;
        private DirtyValue<string?>? _hoaLitigationStatus;
        private DirtyValue<StringEnumValue<AttachmentType>>? _housingType;
        private DirtyValue<string?>? _id;
        private DirtyValue<string?>? _improvementOrGeneralDescription;
        private DirtyValue<string?>? _inspectorCompany;
        private DirtyValue<string?>? _inspectorLicense;
        private DirtyValue<DateTime?>? _inspectorLicenseExpirationDate;
        private DirtyValue<StringEnumValue<State>>? _inspectorLicenseState;
        private DirtyValue<string?>? _inspectorLicenseType;
        private DirtyValue<string?>? _inspectorName;
        private DirtyValue<bool?>? _isSubjectPropertyImproved;
        private DirtyValue<decimal?>? _lcaScore;
        private DirtyValue<bool?>? _leaseholdIndicator;
        private DirtyValue<string?>? _lenderClientName;
        private DirtyValue<string?>? _licenseState;
        private DirtyValue<decimal?>? _livingArea;
        private DirtyValue<decimal?>? _monthlyRentAmountUnit3;
        private DirtyValue<decimal?>? _monthlyRentAmountUnit4;
        private DirtyValue<DateTime?>? _nfipPaneldate;
        private DirtyValue<string?>? _nfipPanelNumber;
        private DirtyValue<int?>? _numberofBedrooms;
        private DirtyValue<int?>? _numberofBedroomsUnit1;
        private DirtyValue<int?>? _numberofBedroomsUnit2;
        private DirtyValue<int?>? _numberOfBedroomUnit3;
        private DirtyValue<int?>? _numberOfBedroomUnit4;
        private DirtyValue<decimal?>? _numberOfStories;
        private DirtyValue<int?>? _numberOfUnits;
        private DirtyValue<StringEnumValue<OccupancyData>>? _occupancyData;
        private DirtyValue<string?>? _orderId;
        private DirtyValue<string?>? _orderType;
        private DirtyValue<string?>? _panelNumber;
        private DirtyValue<string?>? _postalCode;
        private DirtyValue<string?>? _projectAttachmentType;
        private DirtyValue<string?>? _projectDesignType;
        private DirtyValue<string?>? _propertyAppraisalType;
        private DirtyValue<string?>? _propertyAppraisalUnitNumber;
        private DirtyValue<StringEnumValue<AttachmentType>>? _propertyAttachmentType;
        private DirtyValue<StringEnumValue<PropertyUsageType>>? _propertyUsageCode;
        private DirtyValue<StringEnumValue<PropertyValuationMethodType>>? _propertyValuationMethodType;
        private DirtyValue<decimal?>? _propertyValue;
        private DirtyValue<StringEnumValue<PropertyValueTrendType>>? _propertyValueTrendType;
        private DirtyValue<bool?>? _pudIndicator;
        private DirtyValue<decimal?>? _purchaseContractSalesPrice;
        private DirtyValue<decimal?>? _rentAmountUnit1;
        private DirtyValue<decimal?>? _rentAmountUnit2;
        private DirtyValue<bool?>? _rentSchedule;
        private DirtyValue<string?>? _reviewContact;
        private DirtyValue<DateTime?>? _reviewDate;
        private DirtyValue<bool?>? _ruralPropertyNeighborhoodLocationType;
        private DirtyValue<string?>? _servicePartnerOrTpocSource;
        private DirtyValue<bool?>? _siteOwnedInCommonIndicator;
        private DirtyValue<decimal?>? _siteValue;
        private DirtyValue<string?>? _standardDeviation;
        private DirtyValue<decimal?>? _statedGrossRent;
        private DirtyValue<string?>? _statedPropertyCondition;
        private DirtyValue<StringEnumValue<PropertyType>>? _statedPropertyType;
        private DirtyValue<StringEnumValue<StructuralDesignType>>? _structuralDesignType;
        private DirtyValue<string?>? _subjectAddressCity;
        private DirtyValue<StringEnumValue<State>>? _subjectPropertyState;
        private DirtyValue<string?>? _subjectPropertyUnitNumber;
        private DirtyValue<string?>? _supervisorLicenseType;
        private DirtyValue<string?>? _supervisoryAppraisalLicenseNumber;
        private DirtyValue<DateTime?>? _supervisoryAppraiserExpirationDate;
        private DirtyValue<int?>? _taxAmounts;
        private DirtyValue<bool?>? _uad2025;
        private DirtyValue<StringEnumValue<UadConstructionMethodType>>? _uadConstructionMethodType;
        private DirtyValue<StringEnumValue<UadProjectLegalStructureType>>? _uadProjectLegalStructureType;
        private DirtyValue<StringEnumValue<ValuationAssignmentType>>? _valuationAssignmentType;
        private DirtyValue<string?>? _valuationMethod;
        private DirtyValue<string?>? _valuationReceivedByCustomer;
        private DirtyValue<DateTime?>? _valuationReceivedByLos;
        private DirtyValue<DateTime?>? _valuationSentToCustomer;
        private DirtyValue<DateTime?>? _vendorDeliveryDate;
        private DirtyValue<string?>? _vendorFee;
        private DirtyValue<string?>? _yearBuilt;
        private DirtyValue<string?>? _zoningCompliance;

        /// <summary>
        /// Correspondent Acreage Area Description [VALNNA002]
        /// </summary>
        public string? AcreageAreaDescription { get => _acreageAreaDescription; set => SetField(ref _acreageAreaDescription, value); }

        /// <summary>
        /// Correspondent Acreage Value [VALNNA003]
        /// </summary>
        public decimal? AcreageValue { get => _acreageValue; set => SetField(ref _acreageValue, value); }

        /// <summary>
        /// ADU Count [VALNNA043]
        /// </summary>
        public int? AduCount { get => _aduCount; set => SetField(ref _aduCount, value); }

        /// <summary>
        /// Correspondent Alt ID [VALNN99]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? AltId { get => _altId; set => SetField(ref _altId, value); }

        /// <summary>
        /// Correspondent Special Assessments [VALNNA034]
        /// </summary>
        public decimal? AnnualMaintenanceAssessment { get => _annualMaintenanceAssessment; set => SetField(ref _annualMaintenanceAssessment, value); }

        /// <summary>
        /// Correspondent Appraisal Address County [VALNN03]
        /// </summary>
        public string? AppraisalAddressCounty { get => _appraisalAddressCounty; set => SetField(ref _appraisalAddressCounty, value); }

        /// <summary>
        /// Correspondent Appraisal Appt Date [VALNN04]
        /// </summary>
        public DateTime? AppraisalApptDate { get => _appraisalApptDate; set => SetField(ref _appraisalApptDate, value); }

        /// <summary>
        /// Correspondent Appraisal County Name [VALNN05]
        /// </summary>
        public string? AppraisalCountyName { get => _appraisalCountyName; set => SetField(ref _appraisalCountyName, value); }

        /// <summary>
        /// Correspondent Appraisal Effective Date [VALNN70]
        /// </summary>
        public DateTime? AppraisalEffectiveDate { get => _appraisalEffectiveDate; set => SetField(ref _appraisalEffectiveDate, value); }

        /// <summary>
        /// Correspondent Appraisal Expiration Date [VALNN71]
        /// </summary>
        public DateTime? AppraisalExpirationDate { get => _appraisalExpirationDate; set => SetField(ref _appraisalExpirationDate, value); }

        /// <summary>
        /// Correspondent Appraisal Final Inspection Date [VALNN06]
        /// </summary>
        public DateTime? AppraisalFinalInspectionDate { get => _appraisalFinalInspectionDate; set => SetField(ref _appraisalFinalInspectionDate, value); }

        /// <summary>
        /// Correspondent Appraisal Final Inspection Flag [VALNN07]
        /// </summary>
        public bool? AppraisalFinalInspectionFlag { get => _appraisalFinalInspectionFlag; set => SetField(ref _appraisalFinalInspectionFlag, value); }

        /// <summary>
        /// Correspondent Flood Zone [VALNN08]
        /// </summary>
        public StringEnumValue<FloodZone> AppraisalFloodZone { get => _appraisalFloodZone; set => SetField(ref _appraisalFloodZone, value); }

        /// <summary>
        /// Correspondent Appraisal Is Made [VALNNA027]
        /// </summary>
        public bool? AppraisalIsMade { get => _appraisalIsMade; set => SetField(ref _appraisalIsMade, value); }

        /// <summary>
        /// Correspondent Appraisal Legal Description 1 [VALNN34]
        /// </summary>
        public string? AppraisalLegalDescription1 { get => _appraisalLegalDescription1; set => SetField(ref _appraisalLegalDescription1, value); }

        /// <summary>
        /// Correspondent Appraisal Legal Description 2 [VALNN35]
        /// </summary>
        public string? AppraisalLegalDescription2 { get => _appraisalLegalDescription2; set => SetField(ref _appraisalLegalDescription2, value); }

        /// <summary>
        /// Correspondent Property Appraisal Type [VALNN09]
        /// </summary>
        public StringEnumValue<AppraisalPropertyType> AppraisalPropertyType { get => _appraisalPropertyType; set => SetField(ref _appraisalPropertyType, value); }

        /// <summary>
        /// Correspondent Appraisal Review Status [VALNNA035]
        /// </summary>
        public string? AppraisalReviewStatus { get => _appraisalReviewStatus; set => SetField(ref _appraisalReviewStatus, value); }

        /// <summary>
        /// Correspondent Property Appraisal Usage [VALNN63]
        /// </summary>
        public string? AppraisalUsage { get => _appraisalUsage; set => SetField(ref _appraisalUsage, value); }

        /// <summary>
        /// Correspondent Appraised Condition [VALNN10]
        /// </summary>
        public string? AppraisedCondition { get => _appraisedCondition; set => SetField(ref _appraisedCondition, value); }

        /// <summary>
        /// Correspondent Appraised Value [VALNN11]
        /// </summary>
        public decimal? AppraisedValue { get => _appraisedValue; set => SetField(ref _appraisedValue, value); }

        /// <summary>
        /// Correspondent Appraiser Company Name [VALNN74]
        /// </summary>
        public string? AppraiserCompanyName { get => _appraiserCompanyName; set => SetField(ref _appraiserCompanyName, value); }

        /// <summary>
        /// Correspondent Appraiser License Expiration Date [VALNN75]
        /// </summary>
        public DateTime? AppraiserLicenseExpirationDate { get => _appraiserLicenseExpirationDate; set => SetField(ref _appraiserLicenseExpirationDate, value); }

        /// <summary>
        /// Correspondent Appraiser Name [VALNN12]
        /// </summary>
        public string? AppraiserName { get => _appraiserName; set => SetField(ref _appraiserName, value); }

        /// <summary>
        /// Correspondent Appraisers License Number [VALNN14]
        /// </summary>
        public string? AppraisersLicenseNumber { get => _appraisersLicenseNumber; set => SetField(ref _appraisersLicenseNumber, value); }

        /// <summary>
        /// Correspondent Appraisers Property Address 1 [VALNN16]
        /// </summary>
        public string? AppraisersPropertyAddress1 { get => _appraisersPropertyAddress1; set => SetField(ref _appraisersPropertyAddress1, value); }

        /// <summary>
        /// Correspondent Appraisers Property Address 2 [VALNN17]
        /// </summary>
        public string? AppraisersPropertyAddress2 { get => _appraisersPropertyAddress2; set => SetField(ref _appraisersPropertyAddress2, value); }

        /// <summary>
        /// Correspondent Appraisers State License Number [VALNN15]
        /// </summary>
        public string? AppraisersStateLicenseNumber { get => _appraisersStateLicenseNumber; set => SetField(ref _appraisersStateLicenseNumber, value); }

        /// <summary>
        /// Correspondent Appraiser Supervisors Name [VALNN13]
        /// </summary>
        public string? AppraiserSupervisorsName { get => _appraiserSupervisorsName; set => SetField(ref _appraiserSupervisorsName, value); }

        /// <summary>
        /// Correspondent AVM Appraised Value [VALNN19]
        /// </summary>
        public decimal? AvmAppraisedValue { get => _avmAppraisedValue; set => SetField(ref _avmAppraisedValue, value); }

        /// <summary>
        /// Correspondent AVM Confidence Score [VALNN20]
        /// </summary>
        public string? AvmConfidenceScore { get => _avmConfidenceScore; set => SetField(ref _avmConfidenceScore, value); }

        /// <summary>
        /// Correspondent AVM Order Date [VALNN22]
        /// </summary>
        public DateTime? AvmOrderDate { get => _avmOrderDate; set => SetField(ref _avmOrderDate, value); }

        /// <summary>
        /// Correspondent AVM Order Number [VALNN21]
        /// </summary>
        public string? AvmOrderNumber { get => _avmOrderNumber; set => SetField(ref _avmOrderNumber, value); }

        /// <summary>
        /// Correspondent AVM Type [VALNN23]
        /// </summary>
        public string? AvmType { get => _avmType; set => SetField(ref _avmType, value); }

        /// <summary>
        /// Correspondent Building Status [VALNN24]
        /// </summary>
        public StringEnumValue<BuildingStatusType> BuildingStatus { get => _buildingStatus; set => SetField(ref _buildingStatus, value); }

        /// <summary>
        /// Correspondent Census Tract [VALNN25]
        /// </summary>
        public string? CensusTrack { get => _censusTrack; set => SetField(ref _censusTrack, value); }

        /// <summary>
        /// Correspondent Certification License Type [VALNNA004]
        /// </summary>
        public string? CertificationLicenseType { get => _certificationLicenseType; set => SetField(ref _certificationLicenseType, value); }

        /// <summary>
        /// Correspondent CMS GAAR Score [VALNNA005]
        /// </summary>
        public int? CmsGaarScore { get => _cmsGaarScore; set => SetField(ref _cmsGaarScore, value); }

        /// <summary>
        /// Correspondent Condo Project Status Type [VALNN68]
        /// </summary>
        public string? CondoProjectStatusType { get => _condoProjectStatusType; set => SetField(ref _condoProjectStatusType, value); }

        /// <summary>
        /// Correspondent COOP Monthly Maintenance Fee or Assessment [VALNNA007]
        /// </summary>
        public int? CoopMonthlyMaintenanceFee { get => _coopMonthlyMaintenanceFee; set => SetField(ref _coopMonthlyMaintenanceFee, value); }

        /// <summary>
        /// Correspondent COOP Number of Shares [VALNNA006]
        /// </summary>
        public int? CoopNumberOfShares { get => _coopNumberOfShares; set => SetField(ref _coopNumberOfShares, value); }

        /// <summary>
        /// Correspondent COOP Pro Rata Share Financing [VALNNA010]
        /// </summary>
        public int? CoopProRataShareFinancing { get => _coopProRataShareFinancing; set => SetField(ref _coopProRataShareFinancing, value); }

        /// <summary>
        /// Correspondent COOP Pro Rata Share of Each Lien [VALNNA009]
        /// </summary>
        public int? CoopProRataShareOfEachLien { get => _coopProRataShareOfEachLien; set => SetField(ref _coopProRataShareOfEachLien, value); }

        /// <summary>
        /// Correspondent COOP Shares Issued and Outstanding [VALNNA008]
        /// </summary>
        public int? CoopSharesIssuedAndOutstanding { get => _coopSharesIssuedAndOutstanding; set => SetField(ref _coopSharesIssuedAndOutstanding, value); }

        /// <summary>
        /// Correspondent CU Score [VALNNA011]
        /// </summary>
        public decimal? CuScore { get => _cuScore; set => SetField(ref _cuScore, value); }

        /// <summary>
        /// Correspondent Customer Price [VALNNA031]
        /// </summary>
        public string? CustomerPrice { get => _customerPrice; set => SetField(ref _customerPrice, value); }

        /// <summary>
        /// Correspondent Date Of Sale [VALNN26]
        /// </summary>
        public DateTime? DateOfSale { get => _dateOfSale; set => SetField(ref _dateOfSale, value); }

        /// <summary>
        /// Correspondent Digital Appraisal ID [VALNNA037]
        /// </summary>
        public string? DigitalAppraisalId { get => _digitalAppraisalId; set => SetField(ref _digitalAppraisalId, value); }

        /// <summary>
        /// Correspondent Digital Appraisal Viewed [VALNNA036]
        /// </summary>
        public string? DigitalAppraisalViewed { get => _digitalAppraisalViewed; set => SetField(ref _digitalAppraisalViewed, value); }

        /// <summary>
        /// Correspondent Effective Age [VALNNA001]
        /// </summary>
        public int? EffectiveAge { get => _effectiveAge; set => SetField(ref _effectiveAge, value); }

        /// <summary>
        /// Correspondent Energy Efficient Indicator [VALNN27]
        /// </summary>
        public bool? EnergyEfficientIndicator { get => _energyEfficientIndicator; set => SetField(ref _energyEfficientIndicator, value); }

        /// <summary>
        /// Valuation EntityDeleted
        /// </summary>
        public bool? EntityDeleted { get => _entityDeleted; set => SetField(ref _entityDeleted, value); }

        /// <summary>
        /// Correspondent Estimated Cost Amount [VALNNA012]
        /// </summary>
        public string? EstimatedCostAmount { get => _estimatedCostAmount; set => SetField(ref _estimatedCostAmount, value); }

        /// <summary>
        /// Correspondent Estimated Value Of Repairs [VALNN28]
        /// </summary>
        public decimal? EstValueOfRepairs { get => _estValueOfRepairs; set => SetField(ref _estValueOfRepairs, value); }

        /// <summary>
        /// Correspondent Final Appraisal [VALNN88]
        /// </summary>
        public bool? FinalAppraisalIndicator { get => _finalAppraisalIndicator; set => SetField(ref _finalAppraisalIndicator, value); }

        /// <summary>
        /// Correspondent Final Inspection Req Indicator [VALNN29]
        /// </summary>
        public bool? FinalInspectionReqIndicator { get => _finalInspectionReqIndicator; set => SetField(ref _finalInspectionReqIndicator, value); }

        /// <summary>
        /// Correspondent Gross Building Area Square Feet Count [VALNNA013]
        /// </summary>
        public string? GrossBuildingAreaSquareFeetCount { get => _grossBuildingAreaSquareFeetCount; set => SetField(ref _grossBuildingAreaSquareFeetCount, value); }

        /// <summary>
        /// Correspondent HOA Budgeted Assessment Income [VALNN30]
        /// </summary>
        public decimal? HoaBudgetedAssessmentIncome { get => _hoaBudgetedAssessmentIncome; set => SetField(ref _hoaBudgetedAssessmentIncome, value); }

        /// <summary>
        /// Correspondent HOA Budgeted Replacement Reserves [VALNN31]
        /// </summary>
        public decimal? HoaBudgetedReplacementReserves { get => _hoaBudgetedReplacementReserves; set => SetField(ref _hoaBudgetedReplacementReserves, value); }

        /// <summary>
        /// Correspondent HOA Dues Amount [VALNNA014]
        /// </summary>
        public decimal? HoaDuesAmount { get => _hoaDuesAmount; set => SetField(ref _hoaDuesAmount, value); }

        /// <summary>
        /// Correspondent HOA Dues Period [VALNNA015]
        /// </summary>
        public StringEnumValue<HoaDuesPeriod> HoaDuesPeriod { get => _hoaDuesPeriod; set => SetField(ref _hoaDuesPeriod, value); }

        /// <summary>
        /// Correspondent HOA Litigation Status [VALNN32]
        /// </summary>
        public string? HoaLitigationStatus { get => _hoaLitigationStatus; set => SetField(ref _hoaLitigationStatus, value); }

        /// <summary>
        /// Correspondent Housing Type [VALNN73]
        /// </summary>
        public StringEnumValue<AttachmentType> HousingType { get => _housingType; set => SetField(ref _housingType, value); }

        /// <summary>
        /// Valuation Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Correspondent Improvement or General Description [VALNNA016]
        /// </summary>
        public string? ImprovementOrGeneralDescription { get => _improvementOrGeneralDescription; set => SetField(ref _improvementOrGeneralDescription, value); }

        /// <summary>
        /// Correspondent Inspector Company [VALNN78]
        /// </summary>
        public string? InspectorCompany { get => _inspectorCompany; set => SetField(ref _inspectorCompany, value); }

        /// <summary>
        /// Correspondent Inspector License [VALNN79]
        /// </summary>
        public string? InspectorLicense { get => _inspectorLicense; set => SetField(ref _inspectorLicense, value); }

        /// <summary>
        /// Correspondent Inspector License Expiration Date [VALNN82]
        /// </summary>
        public DateTime? InspectorLicenseExpirationDate { get => _inspectorLicenseExpirationDate; set => SetField(ref _inspectorLicenseExpirationDate, value); }

        /// <summary>
        /// Correspondent Inspector License State [VALNN81]
        /// </summary>
        public StringEnumValue<State> InspectorLicenseState { get => _inspectorLicenseState; set => SetField(ref _inspectorLicenseState, value); }

        /// <summary>
        /// Correspondent Inspector License Type [VALNN80]
        /// </summary>
        public string? InspectorLicenseType { get => _inspectorLicenseType; set => SetField(ref _inspectorLicenseType, value); }

        /// <summary>
        /// Correspondent Inspector Name [VALNN77]
        /// </summary>
        public string? InspectorName { get => _inspectorName; set => SetField(ref _inspectorName, value); }

        /// <summary>
        /// Correspondent Subject Property Improve Indicator [VALNN33]
        /// </summary>
        public bool? IsSubjectPropertyImproved { get => _isSubjectPropertyImproved; set => SetField(ref _isSubjectPropertyImproved, value); }

        /// <summary>
        /// Correspondent LCA Score [VALNNA017]
        /// </summary>
        public decimal? LcaScore { get => _lcaScore; set => SetField(ref _lcaScore, value); }

        /// <summary>
        /// Correspondent Leasehold Indicator [VALNNA018]
        /// </summary>
        public bool? LeaseholdIndicator { get => _leaseholdIndicator; set => SetField(ref _leaseholdIndicator, value); }

        /// <summary>
        /// Correspondent Lender/Client Name [VALNNA019]
        /// </summary>
        public string? LenderClientName { get => _lenderClientName; set => SetField(ref _lenderClientName, value); }

        /// <summary>
        /// Correspondent License State [VALNNA020]
        /// </summary>
        public string? LicenseState { get => _licenseState; set => SetField(ref _licenseState, value); }

        /// <summary>
        /// Correspondent Living Area [VALNN36]
        /// </summary>
        public decimal? LivingArea { get => _livingArea; set => SetField(ref _livingArea, value); }

        /// <summary>
        /// Correspondent Monthly Rent Amount Unit3 [VALNN37]
        /// </summary>
        public decimal? MonthlyRentAmountUnit3 { get => _monthlyRentAmountUnit3; set => SetField(ref _monthlyRentAmountUnit3, value); }

        /// <summary>
        /// Correspondent Monthly Rent Amount Unit4 [VALNN38]
        /// </summary>
        public decimal? MonthlyRentAmountUnit4 { get => _monthlyRentAmountUnit4; set => SetField(ref _monthlyRentAmountUnit4, value); }

        /// <summary>
        /// Correspondent NFIP Panel date [VALNN39]
        /// </summary>
        public DateTime? NfipPaneldate { get => _nfipPaneldate; set => SetField(ref _nfipPaneldate, value); }

        /// <summary>
        /// Correspondent NFIP Panel Number [VALNN40]
        /// </summary>
        public string? NfipPanelNumber { get => _nfipPanelNumber; set => SetField(ref _nfipPanelNumber, value); }

        /// <summary>
        /// Correspondent Number of Bedrooms [VALNN41]
        /// </summary>
        public int? NumberofBedrooms { get => _numberofBedrooms; set => SetField(ref _numberofBedrooms, value); }

        /// <summary>
        /// Correspondent Number of Bedrooms Unit 1 [VALNN42]
        /// </summary>
        public int? NumberofBedroomsUnit1 { get => _numberofBedroomsUnit1; set => SetField(ref _numberofBedroomsUnit1, value); }

        /// <summary>
        /// Correspondent Number of Bedrooms Unit 2 [VALNN43]
        /// </summary>
        public int? NumberofBedroomsUnit2 { get => _numberofBedroomsUnit2; set => SetField(ref _numberofBedroomsUnit2, value); }

        /// <summary>
        /// Correspondent Number Of Bedroom Unit 3 [VALNN01]
        /// </summary>
        public int? NumberOfBedroomUnit3 { get => _numberOfBedroomUnit3; set => SetField(ref _numberOfBedroomUnit3, value); }

        /// <summary>
        /// Correspondent Number Of Bedroom Unit 4 [VALNN02]
        /// </summary>
        public int? NumberOfBedroomUnit4 { get => _numberOfBedroomUnit4; set => SetField(ref _numberOfBedroomUnit4, value); }

        /// <summary>
        /// Correspondent Number of Stories in Building [VALNNA033]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.DECIMAL_1)]
        public decimal? NumberOfStories { get => _numberOfStories; set => SetField(ref _numberOfStories, value); }

        /// <summary>
        /// Correspondent Number of Units [VALNN44]
        /// </summary>
        public int? NumberOfUnits { get => _numberOfUnits; set => SetField(ref _numberOfUnits, value); }

        /// <summary>
        /// Correspondent Occupancy Data [VALNNA021]
        /// </summary>
        public StringEnumValue<OccupancyData> OccupancyData { get => _occupancyData; set => SetField(ref _occupancyData, value); }

        /// <summary>
        /// Correspondent Order ID [VALNN84]
        /// </summary>
        public string? OrderId { get => _orderId; set => SetField(ref _orderId, value); }

        /// <summary>
        /// Correspondent Order Type [VALNN69]
        /// </summary>
        public string? OrderType { get => _orderType; set => SetField(ref _orderType, value); }

        /// <summary>
        /// Correspondent Panel Number [VALNN45]
        /// </summary>
        public string? PanelNumber { get => _panelNumber; set => SetField(ref _panelNumber, value); }

        /// <summary>
        /// Correspondent Zip Code 4 digits [VALNN65]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE)]
        public string? PostalCode { get => _postalCode; set => SetField(ref _postalCode, value); }

        /// <summary>
        /// Correspondent Project Attachment Type [VALNN67]
        /// </summary>
        public string? ProjectAttachmentType { get => _projectAttachmentType; set => SetField(ref _projectAttachmentType, value); }

        /// <summary>
        /// Correspondent Project Design Type [VALNNA022]
        /// </summary>
        public string? ProjectDesignType { get => _projectDesignType; set => SetField(ref _projectDesignType, value); }

        /// <summary>
        /// Correspondent Property Appraisal Type [VALNN46]
        /// </summary>
        public string? PropertyAppraisalType { get => _propertyAppraisalType; set => SetField(ref _propertyAppraisalType, value); }

        /// <summary>
        /// Correspondent Property Appraisal Unit Number [VALNN62]
        /// </summary>
        public string? PropertyAppraisalUnitNumber { get => _propertyAppraisalUnitNumber; set => SetField(ref _propertyAppraisalUnitNumber, value); }

        /// <summary>
        /// Correspondent Property Attachment Type [VALNN47]
        /// </summary>
        public StringEnumValue<AttachmentType> PropertyAttachmentType { get => _propertyAttachmentType; set => SetField(ref _propertyAttachmentType, value); }

        /// <summary>
        /// Correspondent Property Usage Code [VALNN48]
        /// </summary>
        public StringEnumValue<PropertyUsageType> PropertyUsageCode { get => _propertyUsageCode; set => SetField(ref _propertyUsageCode, value); }

        /// <summary>
        /// Property Valuation Method Type [VALNNA044]
        /// </summary>
        public StringEnumValue<PropertyValuationMethodType> PropertyValuationMethodType { get => _propertyValuationMethodType; set => SetField(ref _propertyValuationMethodType, value); }

        /// <summary>
        /// Correspondent Property Value [VALNN49]
        /// </summary>
        public decimal? PropertyValue { get => _propertyValue; set => SetField(ref _propertyValue, value); }

        /// <summary>
        /// Correspondent Property Value Trend Type [VALNNA023]
        /// </summary>
        public StringEnumValue<PropertyValueTrendType> PropertyValueTrendType { get => _propertyValueTrendType; set => SetField(ref _propertyValueTrendType, value); }

        /// <summary>
        /// Correspondent PUD [VALNN72]
        /// </summary>
        public bool? PudIndicator { get => _pudIndicator; set => SetField(ref _pudIndicator, value); }

        /// <summary>
        /// Correspondent Purchase Contract Sales Price [VALNN50]
        /// </summary>
        public decimal? PurchaseContractSalesPrice { get => _purchaseContractSalesPrice; set => SetField(ref _purchaseContractSalesPrice, value); }

        /// <summary>
        /// Correspondent Rent Amount Unit 1 [VALNN51]
        /// </summary>
        public decimal? RentAmountUnit1 { get => _rentAmountUnit1; set => SetField(ref _rentAmountUnit1, value); }

        /// <summary>
        /// Correspondent Rent Amount Unit 2 [VALNN52]
        /// </summary>
        public decimal? RentAmountUnit2 { get => _rentAmountUnit2; set => SetField(ref _rentAmountUnit2, value); }

        /// <summary>
        /// Rent Schedule [VALNNA042]
        /// </summary>
        public bool? RentSchedule { get => _rentSchedule; set => SetField(ref _rentSchedule, value); }

        /// <summary>
        /// Correspondent Review Contact [VALNN87]
        /// </summary>
        public string? ReviewContact { get => _reviewContact; set => SetField(ref _reviewContact, value); }

        /// <summary>
        /// Correspondent Review Date [VALNN86]
        /// </summary>
        public DateTime? ReviewDate { get => _reviewDate; set => SetField(ref _reviewDate, value); }

        /// <summary>
        /// Correspondent Rural Property Neighborhood Location Type [VALNNA024]
        /// </summary>
        public bool? RuralPropertyNeighborhoodLocationType { get => _ruralPropertyNeighborhoodLocationType; set => SetField(ref _ruralPropertyNeighborhoodLocationType, value); }

        /// <summary>
        /// Correspondent Source (Service Partner/TPOC) [VALNN83]
        /// </summary>
        public string? ServicePartnerOrTpocSource { get => _servicePartnerOrTpocSource; set => SetField(ref _servicePartnerOrTpocSource, value); }

        /// <summary>
        /// Correspondent Site Owned in Common Indicator [VALNNA038]
        /// </summary>
        public bool? SiteOwnedInCommonIndicator { get => _siteOwnedInCommonIndicator; set => SetField(ref _siteOwnedInCommonIndicator, value); }

        /// <summary>
        /// Correspondent Site Value [VALNN53]
        /// </summary>
        public decimal? SiteValue { get => _siteValue; set => SetField(ref _siteValue, value); }

        /// <summary>
        /// Correspondent Standard Deviation [VALNN54]
        /// </summary>
        public string? StandardDeviation { get => _standardDeviation; set => SetField(ref _standardDeviation, value); }

        /// <summary>
        /// Correspondent Stated Gross Rent [VALNN56]
        /// </summary>
        public decimal? StatedGrossRent { get => _statedGrossRent; set => SetField(ref _statedGrossRent, value); }

        /// <summary>
        /// Correspondent Stated Property Condition [VALNN57]
        /// </summary>
        public string? StatedPropertyCondition { get => _statedPropertyCondition; set => SetField(ref _statedPropertyCondition, value); }

        /// <summary>
        /// Correspondent Stated Property Type [VALNN58]
        /// </summary>
        public StringEnumValue<PropertyType> StatedPropertyType { get => _statedPropertyType; set => SetField(ref _statedPropertyType, value); }

        /// <summary>
        /// Structural Design Type [VALNNA045]
        /// </summary>
        public StringEnumValue<StructuralDesignType> StructuralDesignType { get => _structuralDesignType; set => SetField(ref _structuralDesignType, value); }

        /// <summary>
        /// Correspondent Subject Address City [VALNN59]
        /// </summary>
        public string? SubjectAddressCity { get => _subjectAddressCity; set => SetField(ref _subjectAddressCity, value); }

        /// <summary>
        /// Correspondent State [VALNN55]
        /// </summary>
        public StringEnumValue<State> SubjectPropertyState { get => _subjectPropertyState; set => SetField(ref _subjectPropertyState, value); }

        /// <summary>
        /// Correspondent Subject Property Unit Number [VALNN60]
        /// </summary>
        public string? SubjectPropertyUnitNumber { get => _subjectPropertyUnitNumber; set => SetField(ref _subjectPropertyUnitNumber, value); }

        /// <summary>
        /// Correspondent Supervisor License Type [VALNNA025]
        /// </summary>
        public string? SupervisorLicenseType { get => _supervisorLicenseType; set => SetField(ref _supervisorLicenseType, value); }

        /// <summary>
        /// Correspondent Supervisory Appraisal License # [VALNN61]
        /// </summary>
        public string? SupervisoryAppraisalLicenseNumber { get => _supervisoryAppraisalLicenseNumber; set => SetField(ref _supervisoryAppraisalLicenseNumber, value); }

        /// <summary>
        /// Correspondent Supervisory Appraiser Expiration Date [VALNN76]
        /// </summary>
        public DateTime? SupervisoryAppraiserExpirationDate { get => _supervisoryAppraiserExpirationDate; set => SetField(ref _supervisoryAppraiserExpirationDate, value); }

        /// <summary>
        /// Correspondent Tax Amounts [VALNNA026]
        /// </summary>
        public int? TaxAmounts { get => _taxAmounts; set => SetField(ref _taxAmounts, value); }

        /// <summary>
        /// UAD 2025 [VALNNA046]
        /// </summary>
        public bool? Uad2025 { get => _uad2025; set => SetField(ref _uad2025, value); }

        /// <summary>
        /// Correspondent UAD Construction Method Type [VALNNA040]
        /// </summary>
        public StringEnumValue<UadConstructionMethodType> UadConstructionMethodType { get => _uadConstructionMethodType; set => SetField(ref _uadConstructionMethodType, value); }

        /// <summary>
        /// Correspondent UAD Project Legal Structure Type [VALNNA041]
        /// </summary>
        public StringEnumValue<UadProjectLegalStructureType> UadProjectLegalStructureType { get => _uadProjectLegalStructureType; set => SetField(ref _uadProjectLegalStructureType, value); }

        /// <summary>
        /// Correspondent Valuation Assignment Type [VALNNA039]
        /// </summary>
        public StringEnumValue<ValuationAssignmentType> ValuationAssignmentType { get => _valuationAssignmentType; set => SetField(ref _valuationAssignmentType, value); }

        /// <summary>
        /// Correspondent Appraisers Valuation Method [VALNN18]
        /// </summary>
        public string? ValuationMethod { get => _valuationMethod; set => SetField(ref _valuationMethod, value); }

        /// <summary>
        /// Correspondent Valuation Received by Customer [VALNNA028]
        /// </summary>
        public string? ValuationReceivedByCustomer { get => _valuationReceivedByCustomer; set => SetField(ref _valuationReceivedByCustomer, value); }

        /// <summary>
        /// Correspondent Valuation Received by LOS [VALNNA029]
        /// </summary>
        public DateTime? ValuationReceivedByLos { get => _valuationReceivedByLos; set => SetField(ref _valuationReceivedByLos, value); }

        /// <summary>
        /// Correspondent Valuation Sent to Customer [VALNNA030]
        /// </summary>
        public DateTime? ValuationSentToCustomer { get => _valuationSentToCustomer; set => SetField(ref _valuationSentToCustomer, value); }

        /// <summary>
        /// Correspondent Vendor Delivery Date [VALNN85]
        /// </summary>
        public DateTime? VendorDeliveryDate { get => _vendorDeliveryDate; set => SetField(ref _vendorDeliveryDate, value); }

        /// <summary>
        /// Correspondent Vendor Fee [VALNNA032]
        /// </summary>
        public string? VendorFee { get => _vendorFee; set => SetField(ref _vendorFee, value); }

        /// <summary>
        /// Correspondent Year Built [VALNN64]
        /// </summary>
        public string? YearBuilt { get => _yearBuilt; set => SetField(ref _yearBuilt, value); }

        /// <summary>
        /// Correspondent Zoning Compliance [VALNN66]
        /// </summary>
        public string? ZoningCompliance { get => _zoningCompliance; set => SetField(ref _zoningCompliance, value); }
    }
}