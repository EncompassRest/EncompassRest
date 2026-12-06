using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Loans.FieldReader;
using EncompassRest.Utilities;

namespace EncompassRest.Loans.V3
{
    /// <summary>
    /// V3 field reader. Request body is an array of field ids. See <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/v3-field-reader">V3 Field Reader</see>.
    /// </summary>
    public interface ILoanFieldReaderV3 : ILoanApiObject
    {
        /// <summary>
        /// Reads field values. <paramref name="invalidFieldBehavior"/> is Include, Exclude, or Fail.
        /// </summary>
        Task<List<LoanFieldValue>> GetFieldValuesAsync(IEnumerable<string> fieldIds, string? invalidFieldBehavior = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Reads field values as raw JSON.
        /// </summary>
        Task<string> GetFieldValuesRawAsync(string fieldIds, string? queryString = null, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// V3 field reader.
    /// </summary>
    public sealed class LoanFieldReaderV3 : LoanApiObject, ILoanFieldReaderV3
    {
        internal LoanFieldReaderV3(EncompassRestClient client, string loanId)
            : base(client, loanId, "fieldReader", "v3")
        {
        }

        /// <inheritdoc/>
        public Task<List<LoanFieldValue>> GetFieldValuesAsync(IEnumerable<string> fieldIds, string? invalidFieldBehavior = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(fieldIds, nameof(fieldIds));
            QueryParameters? query = null;
            if (!string.IsNullOrEmpty(invalidFieldBehavior))
            {
                query = new QueryParameters();
                query.Add("invalidFieldBehavior", invalidFieldBehavior);
            }
            return PostAsync<List<LoanFieldValue>>(null, query?.ToString(), JsonStreamContent.Create(fieldIds), nameof(GetFieldValuesAsync), null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> GetFieldValuesRawAsync(string fieldIds, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(fieldIds, nameof(fieldIds));
            return PostRawAsync(null, queryString, new JsonStringContent(fieldIds), nameof(GetFieldValuesRawAsync), null, cancellationToken);
        }
    }

    /// <summary>
    /// One field update for <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/v3-field-writer">V3 Field Writer</see>.
    /// </summary>
    public sealed class FieldWriterItem : ExtensibleObject
    {
        /// <summary>
        /// Loan field id. Canonical field ids are not supported.
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// Value to write. Dates must be yyyy-MM-dd and date-times yyyy-MM-ddTHH:mm:ssZ.
        /// </summary>
        public string? Value { get; set; }

        /// <summary>
        /// When true, locks the field after writing it.
        /// </summary>
        public bool? Lock { get; set; }
    }

    /// <summary>
    /// V3 field writer.
    /// </summary>
    public interface ILoanFieldWriter : ILoanApiObject
    {
        /// <summary>
        /// Updates fields by field id.
        /// </summary>
        Task UpdateFieldsAsync(IEnumerable<FieldWriterItem> fields, string? lockId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates fields from raw JSON.
        /// </summary>
        Task<string> UpdateFieldsRawAsync(string fields, string? queryString = null, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// V3 field writer.
    /// </summary>
    public sealed class LoanFieldWriter : LoanApiObject, ILoanFieldWriter
    {
        internal LoanFieldWriter(EncompassRestClient client, string loanId)
            : base(client, loanId, "fieldWriter", "v3")
        {
        }

        /// <inheritdoc/>
        public Task UpdateFieldsAsync(IEnumerable<FieldWriterItem> fields, string? lockId = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(fields, nameof(fields));
            QueryParameters? query = null;
            if (!string.IsNullOrEmpty(lockId))
            {
                query = new QueryParameters();
                query.Add("lockId", lockId);
            }
            return PostAsync<string>(null, query?.ToString(), JsonStreamContent.Create(fields), nameof(UpdateFieldsAsync), null, cancellationToken, _ => Task.FromResult(string.Empty));
        }

        /// <inheritdoc/>
        public Task<string> UpdateFieldsRawAsync(string fields, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(fields, nameof(fields));
            return PostRawAsync(null, queryString, new JsonStringContent(fields), nameof(UpdateFieldsRawAsync), null, cancellationToken);
        }
    }

    /// <summary>
    /// V3 attachment list and upload/download URLs.
    /// </summary>
    /// <remarks>
    /// <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/create-attachment-url">V3 Create Attachment URL</see>
    /// replaces the V1 attachment routes sunset in Encompass 27.1.
    /// </remarks>
    public interface ILoanAttachmentsV3 : ILoanApiObject
    {
        /// <summary>
        /// Lists attachments. Put <c>view</c> in <paramref name="queryString"/> when a Summary, Detail, or Full view is needed.
        /// </summary>
        Task<string> GetAttachmentsRawAsync(string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets one attachment as raw JSON.
        /// </summary>
        Task<string> GetAttachmentRawAsync(string attachmentId, string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates an upload URL. Files larger than <see cref="AttachmentUploadLimits.MultiChunkThresholdBytes"/> are uploaded in chunks.
        /// </summary>
        Task<AttachmentUploadResponse> CreateUploadUrlAsync(AttachmentUploadRequest request, string? lockId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Uploads an attachment. The server chooses a single PUT or a multi-chunk upload from the file size.
        /// </summary>
        /// <param name="request">Attachment metadata. <see cref="AttachmentFile.Size"/> is required when <paramref name="content"/> cannot seek.</param>
        /// <param name="content">Attachment bytes. The stream is read once, in order.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, Stream content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Uploads an attachment and reports how many bytes have been accepted.
        /// </summary>
        Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, Stream content, IProgress<long>? progress, CancellationToken cancellationToken = default);

        /// <summary>
        /// Uploads an attachment with an existing loan lock id.
        /// </summary>
        /// <param name="request">Attachment metadata.</param>
        /// <param name="content">Attachment bytes.</param>
        /// <param name="lockId">Lock id already acquired for the loan.</param>
        /// <param name="progress">Receives the number of bytes accepted so far. May be <c>null</c>.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, Stream content, string? lockId, IProgress<long>? progress, CancellationToken cancellationToken = default);

        /// <summary>
        /// Uploads an attachment from a byte array.
        /// </summary>
        Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, byte[] content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Uploads an attachment from a byte array and reports how many bytes have been accepted.
        /// </summary>
        Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, byte[] content, IProgress<long>? progress, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates an upload URL from raw JSON.
        /// </summary>
        Task<string> CreateUploadUrlRawAsync(string request, string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates download URLs for the attachment ids.
        /// </summary>
        Task<List<AttachmentDownloadUrl>> CreateDownloadUrlsAsync(IEnumerable<string> attachmentIds, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates or removes attachments. <paramref name="action"/> is update or remove.
        /// </summary>
        Task<string> UpdateAttachmentsRawAsync(string attachments, string? action = null, string? lockId = null, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// V3 attachments.
    /// </summary>
    public sealed class LoanAttachmentsV3 : LoanApiObject, ILoanAttachmentsV3
    {
        internal LoanAttachmentsV3(EncompassRestClient client, string loanId)
            : base(client, loanId, null, "v3")
        {
        }

        /// <inheritdoc/>
        public Task<string> GetAttachmentsRawAsync(string? queryString = null, CancellationToken cancellationToken = default) => GetRawAsync("attachments", queryString, nameof(GetAttachmentsRawAsync), null, cancellationToken);

        /// <inheritdoc/>
        public Task<string> GetAttachmentRawAsync(string attachmentId, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(attachmentId, nameof(attachmentId));
            return GetRawAsync($"attachments/{attachmentId}", queryString, nameof(GetAttachmentRawAsync), attachmentId, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<AttachmentUploadResponse> CreateUploadUrlAsync(AttachmentUploadRequest request, string? lockId = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(request, nameof(request));
            QueryParameters? query = null;
            if (!string.IsNullOrEmpty(lockId))
            {
                query = new QueryParameters();
                query.Add("lockId", lockId);
            }
            return PostAsync("attachmentUploadUrl", query?.ToString(), JsonStreamContent.Create(request), nameof(CreateUploadUrlAsync), null, cancellationToken, AttachmentUploadResponseParser.ReadAsync);
        }

        /// <inheritdoc/>
        public Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, Stream content, CancellationToken cancellationToken = default) => UploadAttachmentAsync(request, content, null, null, cancellationToken);

        /// <inheritdoc/>
        public Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, Stream content, IProgress<long>? progress, CancellationToken cancellationToken = default) => UploadAttachmentAsync(request, content, null, progress, cancellationToken);

        /// <inheritdoc/>
        public Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, Stream content, string? lockId, IProgress<long>? progress, CancellationToken cancellationToken = default) => AttachmentUploader.UploadAsync(this, request, content, lockId, progress, cancellationToken);

        /// <inheritdoc/>
        public async Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, byte[] content, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(content, nameof(content));
            using (var stream = new MemoryStream(content, writable: false))
            {
                return await UploadAttachmentAsync(request, stream, cancellationToken).ConfigureAwait(false);
            }
        }

        /// <inheritdoc/>
        public async Task<string> UploadAttachmentAsync(AttachmentUploadRequest request, byte[] content, IProgress<long>? progress, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(content, nameof(content));
            using (var stream = new MemoryStream(content, writable: false))
            {
                return await UploadAttachmentAsync(request, stream, progress, cancellationToken).ConfigureAwait(false);
            }
        }

        /// <inheritdoc/>
        public Task<string> CreateUploadUrlRawAsync(string request, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(request, nameof(request));
            return PostRawAsync("attachmentUploadUrl", queryString, new JsonStringContent(request), nameof(CreateUploadUrlRawAsync), null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<List<AttachmentDownloadUrl>> CreateDownloadUrlsAsync(IEnumerable<string> attachmentIds, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(attachmentIds, nameof(attachmentIds));
            var body = new List<Dictionary<string, string>>();
            foreach (var attachmentId in attachmentIds)
            {
                body.Add(new Dictionary<string, string> { { "id", attachmentId } });
            }
            return PostAsync<List<AttachmentDownloadUrl>>("attachmentDownloadUrl", null, JsonStreamContent.Create(body), nameof(CreateDownloadUrlsAsync), null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> UpdateAttachmentsRawAsync(string attachments, string? action = null, string? lockId = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(attachments, nameof(attachments));
            var query = new QueryParameters();
            if (!string.IsNullOrEmpty(action))
            {
                query.Add("action", action);
            }
            if (!string.IsNullOrEmpty(lockId))
            {
                query.Add("lockId", lockId);
            }
            return PatchRawAsync("attachments", query.ToString(), new JsonStringContent(attachments), nameof(UpdateAttachmentsRawAsync), null, cancellationToken);
        }
    }

    /// <summary>
    /// Request for V3 Create Attachment URL.
    /// </summary>
    public sealed class AttachmentUploadRequest : ExtensibleObject
    {
        /// <summary>
        /// Attachment title.
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// File metadata. <see cref="AttachmentFile.Size"/> decides whether the response is multi-chunk.
        /// </summary>
        public AttachmentFile? File { get; set; }

        /// <summary>
        /// Document container the attachment is assigned to.
        /// </summary>
        public EntityReference? AssignTo { get; set; }
    }

    /// <summary>
    /// File metadata for an attachment upload.
    /// </summary>
    public sealed class AttachmentFile : ExtensibleObject
    {
        /// <summary>
        /// Content type of the file.
        /// </summary>
        public string? ContentType { get; set; }

        /// <summary>
        /// File name.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Size in bytes.
        /// </summary>
        public long? Size { get; set; }
    }

    /// <summary>
    /// Response from V3 Create Attachment URL. Additional cloud-storage fields are kept in <see cref="ExtensibleObject.ExtensionData"/>.
    /// </summary>
    public sealed class AttachmentUploadResponse : ExtensibleObject
    {
        /// <summary>
        /// Attachment id.
        /// </summary>
        public string? AttachmentId { get; set; }

        /// <summary>
        /// Authorization header required when uploading to cloud storage.
        /// </summary>
        public string? AuthorizationHeader { get; set; }

        /// <summary>
        /// When the upload URL expires.
        /// </summary>
        public string? ExpiresAt { get; set; }

        /// <summary>
        /// When true, upload the file in chunks and then call the commit URL.
        /// Files larger than <see cref="AttachmentUploadLimits.MultiChunkThresholdBytes"/> require chunking when cloud storage is enabled.
        /// </summary>
        public bool? MultiChunkRequired { get; set; }

        /// <summary>
        /// Chunk URLs and the commit URL. Present when <see cref="MultiChunkRequired"/> is true.
        /// </summary>
        public AttachmentMultiChunk? MultiChunk { get; set; }

        /// <summary>
        /// Upload URL used when multi-chunk is not required.
        /// </summary>
        public string? UploadUrl { get; set; }
    }

    /// <summary>
    /// Chunk list and commit URL for a multi-chunk attachment upload.
    /// </summary>
    public sealed class AttachmentMultiChunk : ExtensibleObject
    {
        /// <summary>
        /// Chunks in file order. Each <see cref="AttachmentChunk.Size"/> is the number of bytes to PUT to <see cref="AttachmentChunk.UploadUrl"/>.
        /// </summary>
        public List<AttachmentChunk>? ChunkList { get; set; }

        /// <summary>
        /// URL to POST after every chunk has been accepted.
        /// </summary>
        public string? CommitUrl { get; set; }
    }

    /// <summary>
    /// One chunk of a multi-chunk attachment upload.
    /// </summary>
    public sealed class AttachmentChunk : ExtensibleObject
    {
        /// <summary>
        /// Number of bytes to send to <see cref="UploadUrl"/>.
        /// </summary>
        public long? Size { get; set; }

        /// <summary>
        /// Pre-signed URL for this chunk.
        /// </summary>
        public string? UploadUrl { get; set; }
    }

    /// <summary>
    /// Documented attachment upload sizes from V3 Create Attachment URL.
    /// </summary>
    public static class AttachmentUploadLimits
    {
        /// <summary>
        /// Files larger than 60 MB are uploaded in chunks when cloud storage is enabled.
        /// </summary>
        public const long MultiChunkThresholdBytes = 60L * 1024L * 1024L;

        /// <summary>
        /// Each chunk URL accepts at most 20 MB.
        /// </summary>
        public const int ChunkSizeBytes = 20 * 1024 * 1024;
    }

    /// <summary>
    /// One download URL description from V3 Create Download Attachment URL.
    /// </summary>
    public sealed class AttachmentDownloadUrl : ExtensibleObject
    {
        /// <summary>
        /// Attachment id.
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// Authorization header required to download the file.
        /// </summary>
        public string? AuthorizationHeader { get; set; }

        /// <summary>
        /// URLs for the file.
        /// </summary>
        public List<string>? OriginalUrls { get; set; }

        /// <summary>
        /// Attachment title.
        /// </summary>
        public string? Title { get; set; }
    }

    /// <summary>
    /// Enhanced condition contract. Fields added after this model was written are kept in extension data.
    /// </summary>
    /// <remarks>See <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/get-all-enhanced-conditions">V3 Get All Enhanced Conditions</see>.</remarks>
    public sealed class EnhancedCondition : ExtensibleObject
    {
        /// <summary>Condition id.</summary>
        public string? Id { get; set; }
        /// <summary>Condition type, for example Preliminary or Underwriting.</summary>
        public string? ConditionType { get; set; }
        /// <summary>Condition title. Retrieve-only at the loan level.</summary>
        public string? Title { get; set; }
        /// <summary>Internal id shown in Encompass.</summary>
        public string? InternalId { get; set; }
        /// <summary>Internal description.</summary>
        public string? InternalDescription { get; set; }
        /// <summary>External id shown to TPO users.</summary>
        public string? ExternalId { get; set; }
        /// <summary>External description.</summary>
        public string? ExternalDescription { get; set; }
        /// <summary>Source that created the condition.</summary>
        public string? Source { get; set; }
        /// <summary>Category configured by the lender.</summary>
        public string? Category { get; set; }
        /// <summary>When the condition must be cleared.</summary>
        public string? PriorTo { get; set; }
        /// <summary>Recipient.</summary>
        public string? Recipient { get; set; }
        /// <summary>Date the condition takes effect.</summary>
        public string? StartDate { get; set; }
        /// <summary>Date the condition is no longer required.</summary>
        public string? EndDate { get; set; }
        /// <summary>Who the condition is requested from.</summary>
        public string? RequestedFrom { get; set; }
        /// <summary>Days allowed to receive the condition.</summary>
        public int? DaysToReceive { get; set; }
        /// <summary>Current status name.</summary>
        public string? Status { get; set; }
        /// <summary>When the current status was applied.</summary>
        public string? StatusDate { get; set; }
        /// <summary>Whether the condition has been removed.</summary>
        public bool? IsRemoved { get; set; }
        /// <summary>Tracking statuses delegated to additional roles. Added in Encompass 26.2.</summary>
        public List<DelegatedTrackingStatus>? DelegatedTrackingStatuses { get; set; }
    }

    /// <summary>
    /// A tracking status delegated to another role. Added in Encompass 26.2.
    /// </summary>
    public sealed class DelegatedTrackingStatus : ExtensibleObject
    {
        /// <summary>Tracking status name.</summary>
        public string? Name { get; set; }
        /// <summary>Action to perform.</summary>
        public string? Action { get; set; }
    }

    /// <summary>
    /// Enhanced condition routes under a loan.
    /// </summary>
    public interface IEnhancedConditions : ILoanApiObject
    {
        /// <summary>
        /// Lists enhanced conditions. <paramref name="view"/> is Summary, Detail, or Full.
        /// </summary>
        Task<List<EnhancedCondition>> GetConditionsAsync(string? conditionType = null, string? view = null, bool? includeRemoved = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lists enhanced conditions as raw JSON.
        /// </summary>
        Task<string> GetConditionsRawAsync(string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets one enhanced condition.
        /// </summary>
        Task<EnhancedCondition> GetConditionAsync(string conditionId, string? view = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds, updates, duplicates, or removes conditions. <paramref name="action"/> is Add, Update, Duplicate, or Remove.
        /// </summary>
        Task<string> ManageConditionsRawAsync(string conditions, string? action = null, string? lockId = null, string? view = null, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Enhanced conditions.
    /// </summary>
    public sealed class EnhancedConditions : LoanApiObject, IEnhancedConditions
    {
        internal EnhancedConditions(EncompassRestClient client, string loanId)
            : base(client, loanId, "conditions", "v3")
        {
        }

        /// <inheritdoc/>
        public Task<List<EnhancedCondition>> GetConditionsAsync(string? conditionType = null, string? view = null, bool? includeRemoved = null, CancellationToken cancellationToken = default)
        {
            var query = new QueryParameters();
            if (!string.IsNullOrEmpty(conditionType))
            {
                query.Add("conditionType", conditionType);
            }
            if (!string.IsNullOrEmpty(view))
            {
                query.Add("view", view);
            }
            if (includeRemoved.HasValue)
            {
                query.Add("includeRemoved", includeRemoved.Value ? "true" : "false");
            }
            return GetAsync<List<EnhancedCondition>>(null, query.ToString(), nameof(GetConditionsAsync), null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> GetConditionsRawAsync(string? queryString = null, CancellationToken cancellationToken = default) => GetRawAsync(null, queryString, nameof(GetConditionsRawAsync), null, cancellationToken);

        /// <inheritdoc/>
        public Task<EnhancedCondition> GetConditionAsync(string conditionId, string? view = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(conditionId, nameof(conditionId));
            QueryParameters? query = null;
            if (!string.IsNullOrEmpty(view))
            {
                query = new QueryParameters();
                query.Add("view", view);
            }
            return GetAsync<EnhancedCondition>(conditionId, query?.ToString(), nameof(GetConditionAsync), conditionId, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> ManageConditionsRawAsync(string conditions, string? action = null, string? lockId = null, string? view = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(conditions, nameof(conditions));
            var query = new QueryParameters();
            if (!string.IsNullOrEmpty(action))
            {
                query.Add("action", action);
            }
            if (!string.IsNullOrEmpty(lockId))
            {
                query.Add("lockId", lockId);
            }
            if (!string.IsNullOrEmpty(view))
            {
                query.Add("view", view);
            }
            return PatchRawAsync(null, query.ToString(), new JsonStringContent(conditions), nameof(ManageConditionsRawAsync), null, cancellationToken);
        }
    }

    /// <summary>
    /// A funding fee returned by V3 Get Funding Fees. The loan contract no longer returns these inside the loan as of Encompass 26.2.
    /// </summary>
    public sealed class FundingFee : ExtensibleObject
    {
        /// <summary>Funding fee id.</summary>
        public string? Id { get; set; }
        /// <summary>Whether the balance was checked.</summary>
        public bool? BalanceChecked { get; set; }
        /// <summary>Closing disclosure line id.</summary>
        public string? CdLineId { get; set; }
        /// <summary>Line id.</summary>
        public string? LineId { get; set; }
        /// <summary>Fee description.</summary>
        public string? FeeDescription { get; set; }
        /// <summary>Payee.</summary>
        public string? Payee { get; set; }
        /// <summary>Amount.</summary>
        public decimal? Amount { get; set; }
    }

    /// <summary>
    /// Funding fee and balance routes.
    /// </summary>
    public interface ILoanFunding : ILoanApiObject
    {
        /// <summary>
        /// Gets funding fees. See <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/v3-get-funding-fees">V3 Get Funding Fees</see>.
        /// </summary>
        Task<List<FundingFee>> GetFundingFeesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets funding fees as raw JSON.
        /// </summary>
        Task<string> GetFundingFeesRawAsync(string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets funding balances as raw JSON.
        /// </summary>
        Task<string> GetFundingBalancesRawAsync(string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Selects funding fee line items. <paramref name="fundingBalances"/> is the raw JSON body for <c>PATCH /encompass/v3/loans/{loanId}/fundingBalances</c>.
        /// </summary>
        /// <remarks>See <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/v3-patch-funding-balances">V3 Update Funding Balances</see>.</remarks>
        Task<string> UpdateFundingBalancesRawAsync(string fundingBalances, string? lockId = null, string? view = null, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Funding routes.
    /// </summary>
    public sealed class LoanFunding : LoanApiObject, ILoanFunding
    {
        internal LoanFunding(EncompassRestClient client, string loanId)
            : base(client, loanId, null, "v3")
        {
        }

        /// <inheritdoc/>
        public Task<List<FundingFee>> GetFundingFeesAsync(CancellationToken cancellationToken = default) => GetAsync<List<FundingFee>>("fundingFees", null, nameof(GetFundingFeesAsync), null, cancellationToken);

        /// <inheritdoc/>
        public Task<string> GetFundingFeesRawAsync(string? queryString = null, CancellationToken cancellationToken = default) => GetRawAsync("fundingFees", queryString, nameof(GetFundingFeesRawAsync), null, cancellationToken);

        /// <inheritdoc/>
        public Task<string> GetFundingBalancesRawAsync(string? queryString = null, CancellationToken cancellationToken = default) => GetRawAsync("fundingBalances", queryString, nameof(GetFundingBalancesRawAsync), null, cancellationToken);

        /// <inheritdoc/>
        public Task<string> UpdateFundingBalancesRawAsync(string fundingBalances, string? lockId = null, string? view = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(fundingBalances, nameof(fundingBalances));
            var query = new QueryParameters();
            if (!string.IsNullOrEmpty(lockId))
            {
                query.Add("lockId", lockId);
            }
            if (!string.IsNullOrEmpty(view))
            {
                query.Add("view", view);
            }
            return PatchRawAsync("fundingBalances", query.ToString(), new JsonStringContent(fundingBalances), nameof(UpdateFundingBalancesRawAsync), null, cancellationToken);
        }
    }
}
