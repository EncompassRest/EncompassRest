using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using EncompassRest.Loans.Enums;
using EncompassRest.Schema;

namespace EncompassRest.Loans
{
    /// <summary>
    /// Shipping
    /// </summary>
    public sealed partial class Shipping : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<DateTime?>? _actualShipDate;
        private DirtyValue<string?>? _carrierName;
        private DirtyValue<decimal?>? _downPaymentAmount;
        private DirtyValue<string?>? _ecReceivedFrom;
        private DirtyValue<string?>? _ecStatus;
        private DirtyValue<DateTime?>? _ecStatusUpdateDate;
        private DirtyValue<string?>? _ecSubmissionType;
        private DirtyValue<StringEnumValue<EcUpdatesAllowed>>? _ecUpdatesAllowed;
        private DirtyValue<string?>? _id;
        private DirtyValue<string?>? _investorCode;
        private DirtyValue<string?>? _investorConnectDeliveredToCategory;
        private DirtyValue<string?>? _investorConnectDeliveredToCompany;
        private DirtyValue<string?>? _investorConnectDeliveryStatus;
        private DirtyValue<DateTime?>? _investorConnectDeliveryStatusDateTime;
        private DirtyValue<DateTime?>? _investorCureByDate;
        private DirtyValue<DateTime?>? _investorDeliveryDate;
        private DirtyValue<string?>? _locationCode;
        private DirtyValue<string?>? _packageTrackingNumber;
        private DirtyValue<string?>? _physicalFileStorageComments;
        private DirtyValue<string?>? _physicalFileStorageId;
        private DirtyValue<string?>? _physicalFileStorageLocation;
        private DirtyValue<string?>? _poolID;
        private DirtyValue<string?>? _poolNumber;
        private DirtyValue<string?>? _recordingNumber;
        private DirtyValue<string?>? _resourceId;
        private DirtyValue<string?>? _senderEmailId;
        private DirtyValue<string?>? _shipmentMethod;
        private DirtyValue<string?>? _shipperName;
        private DirtyList<ShippingContact>? _shippingContacts;
        private DirtyValue<DateTime?>? _targetDeliveryDate;

        /// <summary>
        /// Shipping Actual Shipping Date [2014]
        /// </summary>
        public DateTime? ActualShipDate { get => _actualShipDate; set => SetField(ref _actualShipDate, value); }

        /// <summary>
        /// Shipping Carrier Name [2017]
        /// </summary>
        public string? CarrierName { get => _carrierName; set => SetField(ref _carrierName, value); }

        /// <summary>
        /// Shipping DownPaymentAmount
        /// </summary>
        public decimal? DownPaymentAmount { get => _downPaymentAmount; set => SetField(ref _downPaymentAmount, value); }

        /// <summary>
        /// Investor Connect EC Received From [INVESTOREC.X1]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EcReceivedFrom { get => _ecReceivedFrom; set => SetField(ref _ecReceivedFrom, value); }

        /// <summary>
        /// Investor Connect EC Status [INVESTOREC.X2]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EcStatus { get => _ecStatus; set => SetField(ref _ecStatus, value); }

        /// <summary>
        /// Investor Connect EC Status Update Date [INVESTOREC.X3]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.DATETIME, ReadOnly = true)]
        public DateTime? EcStatusUpdateDate { get => _ecStatusUpdateDate; set => SetField(ref _ecStatusUpdateDate, value); }

        /// <summary>
        /// Investor Connect EC Submission Type [INVESTOREC.X4]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? EcSubmissionType { get => _ecSubmissionType; set => SetField(ref _ecSubmissionType, value); }

        /// <summary>
        /// Investor Connect EC Updates Allowed [INVESTOREC.X5]
        /// </summary>
        public StringEnumValue<EcUpdatesAllowed> EcUpdatesAllowed { get => _ecUpdatesAllowed; set => SetField(ref _ecUpdatesAllowed, value); }

        /// <summary>
        /// Shipping Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Investor Code [4664]
        /// </summary>
        public string? InvestorCode { get => _investorCode; set => SetField(ref _investorCode, value); }

        /// <summary>
        /// Investor Connect Delivered To Category [INVESTORCONN.X4]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? InvestorConnectDeliveredToCategory { get => _investorConnectDeliveredToCategory; set => SetField(ref _investorConnectDeliveredToCategory, value); }

        /// <summary>
        /// Investor Connect Delivered To Company [INVESTORCONN.X3]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? InvestorConnectDeliveredToCompany { get => _investorConnectDeliveredToCompany; set => SetField(ref _investorConnectDeliveredToCompany, value); }

        /// <summary>
        /// Investor Connect Delivery Status [INVESTORCONN.X1]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? InvestorConnectDeliveryStatus { get => _investorConnectDeliveryStatus; set => SetField(ref _investorConnectDeliveryStatus, value); }

        /// <summary>
        /// Investor Connect Delivery Status Date Time [INVESTORCONN.X2]
        /// </summary>
        [LoanFieldProperty(Format = LoanFieldFormat.DATETIME, ReadOnly = true)]
        public DateTime? InvestorConnectDeliveryStatusDateTime { get => _investorConnectDeliveryStatusDateTime; set => SetField(ref _investorConnectDeliveryStatusDateTime, value); }

        /// <summary>
        /// Investor Cure by Date [5045]
        /// </summary>
        public DateTime? InvestorCureByDate { get => _investorCureByDate; set => SetField(ref _investorCureByDate, value); }

        /// <summary>
        /// Shipping Investor Delivery Date [2012]
        /// </summary>
        public DateTime? InvestorDeliveryDate { get => _investorDeliveryDate; set => SetField(ref _investorDeliveryDate, value); }

        /// <summary>
        /// Location Code [4663]
        /// </summary>
        public string? LocationCode { get => _locationCode; set => SetField(ref _locationCode, value); }

        /// <summary>
        /// Shipping Pkg Tracking Number [2018]
        /// </summary>
        public string? PackageTrackingNumber { get => _packageTrackingNumber; set => SetField(ref _packageTrackingNumber, value); }

        /// <summary>
        /// Shipping File Storage Comments [2022]
        /// </summary>
        public string? PhysicalFileStorageComments { get => _physicalFileStorageComments; set => SetField(ref _physicalFileStorageComments, value); }

        /// <summary>
        /// Shipping File Storage ID [2021]
        /// </summary>
        public string? PhysicalFileStorageId { get => _physicalFileStorageId; set => SetField(ref _physicalFileStorageId, value); }

        /// <summary>
        /// Shipping File Storage Location [2020]
        /// </summary>
        public string? PhysicalFileStorageLocation { get => _physicalFileStorageLocation; set => SetField(ref _physicalFileStorageLocation, value); }

        /// <summary>
        /// Shipping Pool ID [4020]
        /// </summary>
        public string? PoolID { get => _poolID; set => SetField(ref _poolID, value); }

        /// <summary>
        /// Shipping Pool Number [4021]
        /// </summary>
        public string? PoolNumber { get => _poolNumber; set => SetField(ref _poolNumber, value); }

        /// <summary>
        /// Shipping Recording Number [2015]
        /// </summary>
        public string? RecordingNumber { get => _recordingNumber; set => SetField(ref _recordingNumber, value); }

        /// <summary>
        /// Investor Connect Resource ID [INVESTOREC.X6]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? ResourceId { get => _resourceId; set => SetField(ref _resourceId, value); }

        /// <summary>
        /// Email ID of Sender [INVESTOREC.X7]
        /// </summary>
        [LoanFieldProperty(ReadOnly = true)]
        public string? SenderEmailId { get => _senderEmailId; set => SetField(ref _senderEmailId, value); }

        /// <summary>
        /// Shipping Shipment Method [2016]
        /// </summary>
        public string? ShipmentMethod { get => _shipmentMethod; set => SetField(ref _shipmentMethod, value); }

        /// <summary>
        /// Shipping Shipper Name [2019]
        /// </summary>
        public string? ShipperName { get => _shipperName; set => SetField(ref _shipperName, value); }

        /// <summary>
        /// Shipping ShippingContacts
        /// </summary>
        [AllowNull]
        public IList<ShippingContact> ShippingContacts { get => GetField(ref _shippingContacts); set => SetField(ref _shippingContacts, value); }

        /// <summary>
        /// Shipping Target Delivery Date [2013]
        /// </summary>
        public DateTime? TargetDeliveryDate { get => _targetDeliveryDate; set => SetField(ref _targetDeliveryDate, value); }
    }
}