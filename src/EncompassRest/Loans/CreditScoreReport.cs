using System;
using EncompassRest.Schema;

namespace EncompassRest.Loans
{
    /// <summary>
    /// CreditScoreReport
    /// </summary>
    [Entity(SerializeWholeListWhenDirty = true)]
    public sealed partial class CreditScoreReport : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<string?>? _borDecScore;
        private DirtyValue<string?>? _borDecScoreBureau;
        private DirtyValue<DateTime?>? _borEfxCreditScoreDate;
        private DirtyValue<int?>? _borEfxCreditScoreRanksPercent;
        private DirtyValue<string?>? _borEfxFactorCode1;
        private DirtyValue<string?>? _borEfxFactorCode2;
        private DirtyValue<string?>? _borEfxFactorCode3;
        private DirtyValue<string?>? _borEfxFactorCode4;
        private DirtyValue<string?>? _borEfxFactorCode5;
        private DirtyValue<string?>? _borEfxKeyFactor1;
        private DirtyValue<string?>? _borEfxKeyFactor2;
        private DirtyValue<string?>? _borEfxKeyFactor3;
        private DirtyValue<string?>? _borEfxKeyFactor4;
        private DirtyValue<bool?>? _borEfxKeyFactor5;
        private DirtyValue<string?>? _borEquifaxScore;
        private DirtyValue<DateTime?>? _borExpCreditScoreDate;
        private DirtyValue<int?>? _borExpCreditScoreRanksPercent;
        private DirtyValue<string?>? _borExperianScore;
        private DirtyValue<string?>? _borExpFactorCode1;
        private DirtyValue<string?>? _borExpFactorCode2;
        private DirtyValue<string?>? _borExpFactorCode3;
        private DirtyValue<string?>? _borExpFactorCode4;
        private DirtyValue<string?>? _borExpFactorCode5;
        private DirtyValue<string?>? _borExpKeyFactor1;
        private DirtyValue<string?>? _borExpKeyFactor2;
        private DirtyValue<string?>? _borExpKeyFactor3;
        private DirtyValue<string?>? _borExpKeyFactor4;
        private DirtyValue<bool?>? _borExpKeyFactor5;
        private DirtyValue<string?>? _borTransUnionScore;
        private DirtyValue<DateTime?>? _borTuCreditScoreDate;
        private DirtyValue<int?>? _borTuCreditScoreRanksPercent;
        private DirtyValue<string?>? _borTuFactorCode1;
        private DirtyValue<string?>? _borTuFactorCode2;
        private DirtyValue<string?>? _borTuFactorCode3;
        private DirtyValue<string?>? _borTuFactorCode4;
        private DirtyValue<string?>? _borTuFactorCode5;
        private DirtyValue<string?>? _borTuKeyFactor1;
        private DirtyValue<string?>? _borTuKeyFactor2;
        private DirtyValue<string?>? _borTuKeyFactor3;
        private DirtyValue<string?>? _borTuKeyFactor4;
        private DirtyValue<bool?>? _borTuKeyFactor5;
        private DirtyValue<string?>? _coBorDecScore;
        private DirtyValue<string?>? _coBorDecScoreBureau;
        private DirtyValue<DateTime?>? _coBorEfxCreditScoreDate;
        private DirtyValue<int?>? _coBorEfxCreditScoreRanksPercent;
        private DirtyValue<string?>? _coBorEfxFactorCode1;
        private DirtyValue<string?>? _coBorEfxFactorCode2;
        private DirtyValue<string?>? _coBorEfxFactorCode3;
        private DirtyValue<string?>? _coBorEfxFactorCode4;
        private DirtyValue<string?>? _coBorEfxFactorCode5;
        private DirtyValue<string?>? _coBorEfxKeyFactor1;
        private DirtyValue<string?>? _coBorEfxKeyFactor2;
        private DirtyValue<string?>? _coBorEfxKeyFactor3;
        private DirtyValue<string?>? _coBorEfxKeyFactor4;
        private DirtyValue<bool?>? _coBorEfxKeyFactor5;
        private DirtyValue<string?>? _coBorEquifaxScore;
        private DirtyValue<DateTime?>? _coBorExpCreditScoreDate;
        private DirtyValue<int?>? _coBorExpCreditScoreRanksPercent;
        private DirtyValue<string?>? _coBorExperianScore;
        private DirtyValue<string?>? _coBorExpFactorCode1;
        private DirtyValue<string?>? _coBorExpFactorCode2;
        private DirtyValue<string?>? _coBorExpFactorCode3;
        private DirtyValue<string?>? _coBorExpFactorCode4;
        private DirtyValue<string?>? _coBorExpFactorCode5;
        private DirtyValue<string?>? _coBorExpKeyFactor1;
        private DirtyValue<string?>? _coBorExpKeyFactor2;
        private DirtyValue<string?>? _coBorExpKeyFactor3;
        private DirtyValue<string?>? _coBorExpKeyFactor4;
        private DirtyValue<bool?>? _coBorExpKeyFactor5;
        private DirtyValue<string?>? _coBorTransUnionScore;
        private DirtyValue<DateTime?>? _coBorTuCreditScoreDate;
        private DirtyValue<int?>? _coBorTuCreditScoreRanksPercent;
        private DirtyValue<string?>? _coBorTuFactorCode1;
        private DirtyValue<string?>? _coBorTuFactorCode2;
        private DirtyValue<string?>? _coBorTuFactorCode3;
        private DirtyValue<string?>? _coBorTuFactorCode4;
        private DirtyValue<string?>? _coBorTuFactorCode5;
        private DirtyValue<string?>? _coBorTuKeyFactor1;
        private DirtyValue<string?>? _coBorTuKeyFactor2;
        private DirtyValue<string?>? _coBorTuKeyFactor3;
        private DirtyValue<string?>? _coBorTuKeyFactor4;
        private DirtyValue<bool?>? _coBorTuKeyFactor5;
        private DirtyValue<string?>? _efxAddr;
        private DirtyValue<string?>? _efxCity;
        private DirtyValue<string?>? _efxFax;
        private DirtyValue<string?>? _efxName;
        private DirtyValue<string?>? _efxPhone;
        private DirtyValue<string?>? _efxRangeScoresFrom;
        private DirtyValue<string?>? _efxRangeScoresTo;
        private DirtyValue<string?>? _efxScoreModel;
        private DirtyValue<StringEnumValue<State>>? _efxState;
        private DirtyValue<string?>? _efxWebsite;
        private DirtyValue<string?>? _efxZip;
        private DirtyValue<string?>? _expAddr;
        private DirtyValue<string?>? _expCity;
        private DirtyValue<string?>? _expFax;
        private DirtyValue<string?>? _expName;
        private DirtyValue<string?>? _expPhone;
        private DirtyValue<string?>? _expRangeScoresFrom;
        private DirtyValue<string?>? _expRangeScoresTo;
        private DirtyValue<string?>? _expScoreModel;
        private DirtyValue<StringEnumValue<State>>? _expState;
        private DirtyValue<string?>? _expWebsite;
        private DirtyValue<string?>? _expZip;
        private DirtyValue<string?>? _fileContactsAgencyAddr;
        private DirtyValue<string?>? _fileContactsAgencyCity;
        private DirtyValue<string?>? _fileContactsAgencyEmail;
        private DirtyValue<string?>? _fileContactsAgencyFax;
        private DirtyValue<string?>? _fileContactsAgencyName;
        private DirtyValue<string?>? _fileContactsAgencyPhone;
        private DirtyValue<StringEnumValue<State>>? _fileContactsAgencyState;
        private DirtyValue<string?>? _fileContactsAgencyZip;
        private DirtyValue<bool?>? _preApprovalCreditReport;
        private DirtyValue<bool?>? _prequalCreditReportIndicator;
        private DirtyValue<DateTime?>? _reportDate;
        private DirtyValue<string?>? _reportRefNumber;
        private DirtyValue<string?>? _scoreModel;
        private DirtyValue<string?>? _tuAddr;
        private DirtyValue<string?>? _tuCity;
        private DirtyValue<string?>? _tuFax;
        private DirtyValue<string?>? _tuName;
        private DirtyValue<string?>? _tuPhone;
        private DirtyValue<string?>? _tuRangeScoresFrom;
        private DirtyValue<string?>? _tuRangeScoresTo;
        private DirtyValue<string?>? _tuScoreModel;
        private DirtyValue<StringEnumValue<State>>? _tuState;
        private DirtyValue<string?>? _tuWebsite;
        private DirtyValue<string?>? _tuZip;

        /// <summary>
        /// Credit Report - Borr Dec Score [CREDITNNA004]
        /// </summary>
        public string? BorDecScore { get => _borDecScore; set => SetField(ref _borDecScore, value); }

        /// <summary>
        /// Credit Report - Borr Dec Score Bureau [CREDITNNA006]
        /// </summary>
        public string? BorDecScoreBureau { get => _borDecScoreBureau; set => SetField(ref _borDecScoreBureau, value); }

        /// <summary>
        /// Credit Report - Borr EFX Credit Score Date [CREDITNNA031]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public DateTime? BorEfxCreditScoreDate { get => _borEfxCreditScoreDate; set => SetField(ref _borEfxCreditScoreDate, value); }

        /// <summary>
        /// Credit Report - Borr EFX Your Credit Score Ranks Higher Than % of U.S. Consumers [CREDITNNA030]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public int? BorEfxCreditScoreRanksPercent { get => _borEfxCreditScoreRanksPercent; set => SetField(ref _borEfxCreditScoreRanksPercent, value); }

        /// <summary>
        /// Credit Report - Borr EFX Factor Code 1 [CREDITNNA037]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxFactorCode1 { get => _borEfxFactorCode1; set => SetField(ref _borEfxFactorCode1, value); }

        /// <summary>
        /// Credit Report - Borr EFX Factor Code 2 [CREDITNNA038]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxFactorCode2 { get => _borEfxFactorCode2; set => SetField(ref _borEfxFactorCode2, value); }

        /// <summary>
        /// Credit Report - Borr EFX Factor Code 3 [CREDITNNA039]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxFactorCode3 { get => _borEfxFactorCode3; set => SetField(ref _borEfxFactorCode3, value); }

        /// <summary>
        /// Credit Report - Borr EFX Factor Code 4 [CREDITNNA040]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxFactorCode4 { get => _borEfxFactorCode4; set => SetField(ref _borEfxFactorCode4, value); }

        /// <summary>
        /// Credit Report - Borr EFX Factor Code 5 [CREDITNNA041]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxFactorCode5 { get => _borEfxFactorCode5; set => SetField(ref _borEfxFactorCode5, value); }

        /// <summary>
        /// Credit Report - Borr EFX Key Factors 1 [CREDITNNA032]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxKeyFactor1 { get => _borEfxKeyFactor1; set => SetField(ref _borEfxKeyFactor1, value); }

        /// <summary>
        /// Credit Report - Borr EFX Key Factors 2 [CREDITNNA033]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxKeyFactor2 { get => _borEfxKeyFactor2; set => SetField(ref _borEfxKeyFactor2, value); }

        /// <summary>
        /// Credit Report - Borr EFX Key Factors 3 [CREDITNNA034]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxKeyFactor3 { get => _borEfxKeyFactor3; set => SetField(ref _borEfxKeyFactor3, value); }

        /// <summary>
        /// Credit Report - Borr EFX Key Factors 4 [CREDITNNA035]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEfxKeyFactor4 { get => _borEfxKeyFactor4; set => SetField(ref _borEfxKeyFactor4, value); }

        /// <summary>
        /// Credit Report - Borr EFX Key Factors 5 [CREDITNNA036]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public bool? BorEfxKeyFactor5 { get => _borEfxKeyFactor5; set => SetField(ref _borEfxKeyFactor5, value); }

        /// <summary>
        /// Credit Report - Borr Equifax Score [CREDITNNA029]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorEquifaxScore { get => _borEquifaxScore; set => SetField(ref _borEquifaxScore, value); }

        /// <summary>
        /// Credit Report - Borr EXP Credit Score Date [CREDITNNA068]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public DateTime? BorExpCreditScoreDate { get => _borExpCreditScoreDate; set => SetField(ref _borExpCreditScoreDate, value); }

        /// <summary>
        /// Credit Report - Borr EXP Your Credit Score Ranks Higher Than % of U.S. Consumers [CREDITNNA067]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public int? BorExpCreditScoreRanksPercent { get => _borExpCreditScoreRanksPercent; set => SetField(ref _borExpCreditScoreRanksPercent, value); }

        /// <summary>
        /// Credit Report - Borr Experian Score [CREDITNNA066]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExperianScore { get => _borExperianScore; set => SetField(ref _borExperianScore, value); }

        /// <summary>
        /// Credit Report - Borr EXP Factor Code 1 [CREDITNNA074]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpFactorCode1 { get => _borExpFactorCode1; set => SetField(ref _borExpFactorCode1, value); }

        /// <summary>
        /// Credit Report - Borr EXP Factor Code 2 [CREDITNNA075]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpFactorCode2 { get => _borExpFactorCode2; set => SetField(ref _borExpFactorCode2, value); }

        /// <summary>
        /// Credit Report - Borr EXP Factor Code 3 [CREDITNNA076]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpFactorCode3 { get => _borExpFactorCode3; set => SetField(ref _borExpFactorCode3, value); }

        /// <summary>
        /// Credit Report - Borr EXP Factor Code 4 [CREDITNNA077]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpFactorCode4 { get => _borExpFactorCode4; set => SetField(ref _borExpFactorCode4, value); }

        /// <summary>
        /// Credit Report - Borr EXP Factor Code 5 [CREDITNNA078]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpFactorCode5 { get => _borExpFactorCode5; set => SetField(ref _borExpFactorCode5, value); }

        /// <summary>
        /// Credit Report - Borr EXP Key Factors 1 [CREDITNNA069]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpKeyFactor1 { get => _borExpKeyFactor1; set => SetField(ref _borExpKeyFactor1, value); }

        /// <summary>
        /// Credit Report - Borr EXP Key Factors 2 [CREDITNNA070]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpKeyFactor2 { get => _borExpKeyFactor2; set => SetField(ref _borExpKeyFactor2, value); }

        /// <summary>
        /// Credit Report - Borr EXP Key Factors 3 [CREDITNNA071]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpKeyFactor3 { get => _borExpKeyFactor3; set => SetField(ref _borExpKeyFactor3, value); }

        /// <summary>
        /// Credit Report - Borr EXP Key Factors 4 [CREDITNNA072]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorExpKeyFactor4 { get => _borExpKeyFactor4; set => SetField(ref _borExpKeyFactor4, value); }

        /// <summary>
        /// Credit Report - Borr EXP Key Factors 5 [CREDITNNA073]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public bool? BorExpKeyFactor5 { get => _borExpKeyFactor5; set => SetField(ref _borExpKeyFactor5, value); }

        /// <summary>
        /// Credit Report - Borr TransUnion Score [CREDITNNA103]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTransUnionScore { get => _borTransUnionScore; set => SetField(ref _borTransUnionScore, value); }

        /// <summary>
        /// Credit Report - Borr TU Credit Score Date [CREDITNNA105]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public DateTime? BorTuCreditScoreDate { get => _borTuCreditScoreDate; set => SetField(ref _borTuCreditScoreDate, value); }

        /// <summary>
        /// Credit Report - Borr TU Your Credit Score Ranks Higher Than % of U.S. Consumers [CREDITNNA104]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public int? BorTuCreditScoreRanksPercent { get => _borTuCreditScoreRanksPercent; set => SetField(ref _borTuCreditScoreRanksPercent, value); }

        /// <summary>
        /// Credit Report - Borr TU Factor Code 1 [CREDITNNA111]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuFactorCode1 { get => _borTuFactorCode1; set => SetField(ref _borTuFactorCode1, value); }

        /// <summary>
        /// Credit Report - Borr TU Factor Code 2 [CREDITNNA112]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuFactorCode2 { get => _borTuFactorCode2; set => SetField(ref _borTuFactorCode2, value); }

        /// <summary>
        /// Credit Report - Borr TU Factor Code 3 [CREDITNNA113]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuFactorCode3 { get => _borTuFactorCode3; set => SetField(ref _borTuFactorCode3, value); }

        /// <summary>
        /// Credit Report - Borr TU Factor Code 4 [CREDITNNA114]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuFactorCode4 { get => _borTuFactorCode4; set => SetField(ref _borTuFactorCode4, value); }

        /// <summary>
        /// Credit Report - Borr TU Factor Code 5 [CREDITNNA115]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuFactorCode5 { get => _borTuFactorCode5; set => SetField(ref _borTuFactorCode5, value); }

        /// <summary>
        /// Credit Report - Borr TU Key Factors 1 [CREDITNNA106]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuKeyFactor1 { get => _borTuKeyFactor1; set => SetField(ref _borTuKeyFactor1, value); }

        /// <summary>
        /// Credit Report - Borr TU Key Factors 2 [CREDITNNA107]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuKeyFactor2 { get => _borTuKeyFactor2; set => SetField(ref _borTuKeyFactor2, value); }

        /// <summary>
        /// Credit Report - Borr TU Key Factors 3 [CREDITNNA108]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuKeyFactor3 { get => _borTuKeyFactor3; set => SetField(ref _borTuKeyFactor3, value); }

        /// <summary>
        /// Credit Report - Borr TU Key Factors 4 [CREDITNNA109]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? BorTuKeyFactor4 { get => _borTuKeyFactor4; set => SetField(ref _borTuKeyFactor4, value); }

        /// <summary>
        /// Credit Report - Borr TU Key Factors 5 [CREDITNNA110]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public bool? BorTuKeyFactor5 { get => _borTuKeyFactor5; set => SetField(ref _borTuKeyFactor5, value); }

        /// <summary>
        /// Credit Report - Co-Borr Dec Score [CREDITNNA005]
        /// </summary>
        public string? CoBorDecScore { get => _coBorDecScore; set => SetField(ref _coBorDecScore, value); }

        /// <summary>
        /// Credit Report - Co-Borr Dec Score Bureau [CREDITNNA007]
        /// </summary>
        public string? CoBorDecScoreBureau { get => _coBorDecScoreBureau; set => SetField(ref _coBorDecScoreBureau, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Credit Score Date [CREDITNNA044]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public DateTime? CoBorEfxCreditScoreDate { get => _coBorEfxCreditScoreDate; set => SetField(ref _coBorEfxCreditScoreDate, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Your Credit Score Ranks Higher Than % of U.S. Consumers [CREDITNNA043]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public int? CoBorEfxCreditScoreRanksPercent { get => _coBorEfxCreditScoreRanksPercent; set => SetField(ref _coBorEfxCreditScoreRanksPercent, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Factor Code 1 [CREDITNNA050]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxFactorCode1 { get => _coBorEfxFactorCode1; set => SetField(ref _coBorEfxFactorCode1, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Factor Code 2 [CREDITNNA051]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxFactorCode2 { get => _coBorEfxFactorCode2; set => SetField(ref _coBorEfxFactorCode2, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Factor Code 3 [CREDITNNA052]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxFactorCode3 { get => _coBorEfxFactorCode3; set => SetField(ref _coBorEfxFactorCode3, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Factor Code 4 [CREDITNNA053]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxFactorCode4 { get => _coBorEfxFactorCode4; set => SetField(ref _coBorEfxFactorCode4, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Factor Code 5 [CREDITNNA054]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxFactorCode5 { get => _coBorEfxFactorCode5; set => SetField(ref _coBorEfxFactorCode5, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Key Factors 1 [CREDITNNA045]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxKeyFactor1 { get => _coBorEfxKeyFactor1; set => SetField(ref _coBorEfxKeyFactor1, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Key Factors 2 [CREDITNNA046]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxKeyFactor2 { get => _coBorEfxKeyFactor2; set => SetField(ref _coBorEfxKeyFactor2, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Key Factors 3 [CREDITNNA047]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxKeyFactor3 { get => _coBorEfxKeyFactor3; set => SetField(ref _coBorEfxKeyFactor3, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Key Factors 4 [CREDITNNA048]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEfxKeyFactor4 { get => _coBorEfxKeyFactor4; set => SetField(ref _coBorEfxKeyFactor4, value); }

        /// <summary>
        /// Credit Report - Co-Borr EFX Key Factors 5 [CREDITNNA049]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public bool? CoBorEfxKeyFactor5 { get => _coBorEfxKeyFactor5; set => SetField(ref _coBorEfxKeyFactor5, value); }

        /// <summary>
        /// Credit Report - Co-Borr Equifax Score [CREDITNNA042]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorEquifaxScore { get => _coBorEquifaxScore; set => SetField(ref _coBorEquifaxScore, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Credit Score Date [CREDITNNA081]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public DateTime? CoBorExpCreditScoreDate { get => _coBorExpCreditScoreDate; set => SetField(ref _coBorExpCreditScoreDate, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Your Credit Score Ranks Higher Than % of U.S. Consumers [CREDITNNA080]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public int? CoBorExpCreditScoreRanksPercent { get => _coBorExpCreditScoreRanksPercent; set => SetField(ref _coBorExpCreditScoreRanksPercent, value); }

        /// <summary>
        /// Credit Report - Co-Borr Experian Score [CREDITNNA079]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExperianScore { get => _coBorExperianScore; set => SetField(ref _coBorExperianScore, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Factor Code 1 [CREDITNNA087]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpFactorCode1 { get => _coBorExpFactorCode1; set => SetField(ref _coBorExpFactorCode1, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Factor Code 2 [CREDITNNA088]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpFactorCode2 { get => _coBorExpFactorCode2; set => SetField(ref _coBorExpFactorCode2, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Factor Code 3 [CREDITNNA089]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpFactorCode3 { get => _coBorExpFactorCode3; set => SetField(ref _coBorExpFactorCode3, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Factor Code 4 [CREDITNNA090]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpFactorCode4 { get => _coBorExpFactorCode4; set => SetField(ref _coBorExpFactorCode4, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Factor Code 5 [CREDITNNA091]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpFactorCode5 { get => _coBorExpFactorCode5; set => SetField(ref _coBorExpFactorCode5, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Key Factors 1 [CREDITNNA082]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpKeyFactor1 { get => _coBorExpKeyFactor1; set => SetField(ref _coBorExpKeyFactor1, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Key Factors 2 [CREDITNNA083]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpKeyFactor2 { get => _coBorExpKeyFactor2; set => SetField(ref _coBorExpKeyFactor2, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Key Factors 3 [CREDITNNA084]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpKeyFactor3 { get => _coBorExpKeyFactor3; set => SetField(ref _coBorExpKeyFactor3, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Key Factors 4 [CREDITNNA085]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorExpKeyFactor4 { get => _coBorExpKeyFactor4; set => SetField(ref _coBorExpKeyFactor4, value); }

        /// <summary>
        /// Credit Report - Co-Borr EXP Key Factors 5 [CREDITNNA086]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public bool? CoBorExpKeyFactor5 { get => _coBorExpKeyFactor5; set => SetField(ref _coBorExpKeyFactor5, value); }

        /// <summary>
        /// Credit Report - Co-Borr TransUnion Score [CREDITNNA116]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTransUnionScore { get => _coBorTransUnionScore; set => SetField(ref _coBorTransUnionScore, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Credit Score Date [CREDITNNA118]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public DateTime? CoBorTuCreditScoreDate { get => _coBorTuCreditScoreDate; set => SetField(ref _coBorTuCreditScoreDate, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Your Credit Score Ranks Higher Than % of U.S. Consumers [CREDITNNA117]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public int? CoBorTuCreditScoreRanksPercent { get => _coBorTuCreditScoreRanksPercent; set => SetField(ref _coBorTuCreditScoreRanksPercent, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Factor Code 1 [CREDITNNA124]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuFactorCode1 { get => _coBorTuFactorCode1; set => SetField(ref _coBorTuFactorCode1, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Factor Code 2 [CREDITNNA125]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuFactorCode2 { get => _coBorTuFactorCode2; set => SetField(ref _coBorTuFactorCode2, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Factor Code 3 [CREDITNNA126]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuFactorCode3 { get => _coBorTuFactorCode3; set => SetField(ref _coBorTuFactorCode3, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Factor Code 4 [CREDITNNA127]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuFactorCode4 { get => _coBorTuFactorCode4; set => SetField(ref _coBorTuFactorCode4, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Factor Code 5 [CREDITNNA128]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuFactorCode5 { get => _coBorTuFactorCode5; set => SetField(ref _coBorTuFactorCode5, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Key Factors 1 [CREDITNNA119]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuKeyFactor1 { get => _coBorTuKeyFactor1; set => SetField(ref _coBorTuKeyFactor1, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Key Factors 2 [CREDITNNA120]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuKeyFactor2 { get => _coBorTuKeyFactor2; set => SetField(ref _coBorTuKeyFactor2, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Key Factors 3 [CREDITNNA121]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuKeyFactor3 { get => _coBorTuKeyFactor3; set => SetField(ref _coBorTuKeyFactor3, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Key Factors 4 [CREDITNNA122]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? CoBorTuKeyFactor4 { get => _coBorTuKeyFactor4; set => SetField(ref _coBorTuKeyFactor4, value); }

        /// <summary>
        /// Credit Report - Co-Borr TU Key Factors 5 [CREDITNNA123]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public bool? CoBorTuKeyFactor5 { get => _coBorTuKeyFactor5; set => SetField(ref _coBorTuKeyFactor5, value); }

        /// <summary>
        /// Credit Report - EFX Addr [CREDITNNA018]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EfxAddr { get => _efxAddr; set => SetField(ref _efxAddr, value); }

        /// <summary>
        /// Credit Report - EFX City [CREDITNNA019]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EfxCity { get => _efxCity; set => SetField(ref _efxCity, value); }

        /// <summary>
        /// Credit Report - EFX Fax [CREDITNNA020]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE, ReadOnly = true)]
        public string? EfxFax { get => _efxFax; set => SetField(ref _efxFax, value); }

        /// <summary>
        /// Credit Report - EFX Name [CREDITNNA021]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EfxName { get => _efxName; set => SetField(ref _efxName, value); }

        /// <summary>
        /// Credit Report - EFX Phone [CREDITNNA022]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE, ReadOnly = true)]
        public string? EfxPhone { get => _efxPhone; set => SetField(ref _efxPhone, value); }

        /// <summary>
        /// Credit Report - EFX Range Scores From [CREDITNNA026]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EfxRangeScoresFrom { get => _efxRangeScoresFrom; set => SetField(ref _efxRangeScoresFrom, value); }

        /// <summary>
        /// Credit Report - EFX Range Scores To [CREDITNNA027]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EfxRangeScoresTo { get => _efxRangeScoresTo; set => SetField(ref _efxRangeScoresTo, value); }

        /// <summary>
        /// Credit Report - EFX Score Model [CREDITNNA028]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EfxScoreModel { get => _efxScoreModel; set => SetField(ref _efxScoreModel, value); }

        /// <summary>
        /// Credit Report - EFX State [CREDITNNA024]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public StringEnumValue<State> EfxState { get => _efxState; set => SetField(ref _efxState, value); }

        /// <summary>
        /// Credit Report - EFX Website [CREDITNNA025]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EfxWebsite { get => _efxWebsite; set => SetField(ref _efxWebsite, value); }

        /// <summary>
        /// Credit Report - EFX Zip [CREDITNNA023]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE, ReadOnly = true)]
        public string? EfxZip { get => _efxZip; set => SetField(ref _efxZip, value); }

        /// <summary>
        /// Credit Report - EXP Addr [CREDITNNA055]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ExpAddr { get => _expAddr; set => SetField(ref _expAddr, value); }

        /// <summary>
        /// Credit Report - EXP City [CREDITNNA056]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ExpCity { get => _expCity; set => SetField(ref _expCity, value); }

        /// <summary>
        /// Credit Report - EXP Fax [CREDITNNA057]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE, ReadOnly = true)]
        public string? ExpFax { get => _expFax; set => SetField(ref _expFax, value); }

        /// <summary>
        /// Credit Report - EXP Name [CREDITNNA058]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ExpName { get => _expName; set => SetField(ref _expName, value); }

        /// <summary>
        /// Credit Report - EXP Phone [CREDITNNA059]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE, ReadOnly = true)]
        public string? ExpPhone { get => _expPhone; set => SetField(ref _expPhone, value); }

        /// <summary>
        /// Credit Report - EXP Range Scores From [CREDITNNA063]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ExpRangeScoresFrom { get => _expRangeScoresFrom; set => SetField(ref _expRangeScoresFrom, value); }

        /// <summary>
        /// Credit Report - EXP Range Scores To [CREDITNNA064]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ExpRangeScoresTo { get => _expRangeScoresTo; set => SetField(ref _expRangeScoresTo, value); }

        /// <summary>
        /// Credit Report - EXP Score Model [CREDITNNA065]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ExpScoreModel { get => _expScoreModel; set => SetField(ref _expScoreModel, value); }

        /// <summary>
        /// Credit Report - EXP State [CREDITNNA061]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public StringEnumValue<State> ExpState { get => _expState; set => SetField(ref _expState, value); }

        /// <summary>
        /// Credit Report - EXP Website [CREDITNNA062]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ExpWebsite { get => _expWebsite; set => SetField(ref _expWebsite, value); }

        /// <summary>
        /// Credit Report - EXP Zip [CREDITNNA060]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE, ReadOnly = true)]
        public string? ExpZip { get => _expZip; set => SetField(ref _expZip, value); }

        /// <summary>
        /// Credit Report - File Contacts Agency Addr [CREDITNNA009]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? FileContactsAgencyAddr { get => _fileContactsAgencyAddr; set => SetField(ref _fileContactsAgencyAddr, value); }

        /// <summary>
        /// Credit Report - File Contacts Agency City [CREDITNNA010]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? FileContactsAgencyCity { get => _fileContactsAgencyCity; set => SetField(ref _fileContactsAgencyCity, value); }

        /// <summary>
        /// Credit Report - File Contacts Agency Email [CREDITNNA011]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? FileContactsAgencyEmail { get => _fileContactsAgencyEmail; set => SetField(ref _fileContactsAgencyEmail, value); }

        /// <summary>
        /// Credit Report - File Contacts Agency Fax [CREDITNNA012]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE, ReadOnly = true)]
        public string? FileContactsAgencyFax { get => _fileContactsAgencyFax; set => SetField(ref _fileContactsAgencyFax, value); }

        /// <summary>
        /// Credit Report - File Contacts Agency Name [CREDITNNA008]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? FileContactsAgencyName { get => _fileContactsAgencyName; set => SetField(ref _fileContactsAgencyName, value); }

        /// <summary>
        /// Credit Report - File Contacts Agency Phone [CREDITNNA013]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE, ReadOnly = true)]
        public string? FileContactsAgencyPhone { get => _fileContactsAgencyPhone; set => SetField(ref _fileContactsAgencyPhone, value); }

        /// <summary>
        /// Credit Report - File Contacts Agency State [CREDITNNA015]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public StringEnumValue<State> FileContactsAgencyState { get => _fileContactsAgencyState; set => SetField(ref _fileContactsAgencyState, value); }

        /// <summary>
        /// Credit Report - File Contacts Agency Zip [CREDITNNA014]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE, ReadOnly = true)]
        public string? FileContactsAgencyZip { get => _fileContactsAgencyZip; set => SetField(ref _fileContactsAgencyZip, value); }

        /// <summary>
        /// Credit Report - Pre-Approval Credit Report [CREDITNNA002]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public bool? PreApprovalCreditReport { get => _preApprovalCreditReport; set => SetField(ref _preApprovalCreditReport, value); }

        /// <summary>
        /// Credit Report - Prequal Credit Report Indicator [CREDITNNA001]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public bool? PrequalCreditReportIndicator { get => _prequalCreditReportIndicator; set => SetField(ref _prequalCreditReportIndicator, value); }

        /// <summary>
        /// Credit Report - Report Date [CREDITNNA017]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public DateTime? ReportDate { get => _reportDate; set => SetField(ref _reportDate, value); }

        /// <summary>
        /// Credit Report - Report Ref # [CREDITNNA016]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ReportRefNumber { get => _reportRefNumber; set => SetField(ref _reportRefNumber, value); }

        /// <summary>
        /// Credit Report - Score Model [CREDITNNA003]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ScoreModel { get => _scoreModel; set => SetField(ref _scoreModel, value); }

        /// <summary>
        /// Credit Report - TU Addr [CREDITNNA092]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? TuAddr { get => _tuAddr; set => SetField(ref _tuAddr, value); }

        /// <summary>
        /// Credit Report - TU City [CREDITNNA093]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? TuCity { get => _tuCity; set => SetField(ref _tuCity, value); }

        /// <summary>
        /// Credit Report - TU Fax [CREDITNNA094]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE, ReadOnly = true)]
        public string? TuFax { get => _tuFax; set => SetField(ref _tuFax, value); }

        /// <summary>
        /// Credit Report - TU Name [CREDITNNA095]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? TuName { get => _tuName; set => SetField(ref _tuName, value); }

        /// <summary>
        /// Credit Report - TU Phone [CREDITNNA096]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.PHONE, ReadOnly = true)]
        public string? TuPhone { get => _tuPhone; set => SetField(ref _tuPhone, value); }

        /// <summary>
        /// Credit Report - TU Range Scores From [CREDITNNA100]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? TuRangeScoresFrom { get => _tuRangeScoresFrom; set => SetField(ref _tuRangeScoresFrom, value); }

        /// <summary>
        /// Credit Report - TU Range Scores To [CREDITNNA101]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? TuRangeScoresTo { get => _tuRangeScoresTo; set => SetField(ref _tuRangeScoresTo, value); }

        /// <summary>
        /// Credit Report - TU Score Model [CREDITNNA102]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? TuScoreModel { get => _tuScoreModel; set => SetField(ref _tuScoreModel, value); }

        /// <summary>
        /// Credit Report - TU State [CREDITNNA098]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public StringEnumValue<State> TuState { get => _tuState; set => SetField(ref _tuState, value); }

        /// <summary>
        /// Credit Report - TU Website [CREDITNNA099]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? TuWebsite { get => _tuWebsite; set => SetField(ref _tuWebsite, value); }

        /// <summary>
        /// Credit Report - TU Zip [CREDITNNA097]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.ZIPCODE, ReadOnly = true)]
        public string? TuZip { get => _tuZip; set => SetField(ref _tuZip, value); }
    }
}