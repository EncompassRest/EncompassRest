using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using EncompassRest.Utilities;

namespace EncompassRest.Loans.V3
{
    /// <summary>
    /// V3 Loan Apis. The typed <see cref="Loan"/> methods use the library loan contract. Properties Encompass has added since that contract was generated are preserved on <see cref="ExtensibleObject.ExtensionData"/>.
    /// For a byte-for-byte contract, use the raw methods.
    /// </summary>
    /// <remarks>
    /// See <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/get-loan-1">V3 Get Loan</see>.
    /// </remarks>
    public interface ILoansV3 : IApiObject
    {
        /// <summary>
        /// Loan-scoped V3 routes.
        /// </summary>
        ILoanV3Apis GetLoanApis(string loanId);

        /// <summary>
        /// Gets a loan. <paramref name="options"/> selects entities, empty values, removed records, and the view.
        /// </summary>
        Task<Loan> GetLoanAsync(string loanId, V3LoanGetOptions? options = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a loan as raw JSON.
        /// </summary>
        Task<string> GetLoanRawAsync(string loanId, string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a loan. <see cref="V3LoanCreateOptions.LoanFolder"/> is required by V3 Create Loan.
        /// </summary>
        Task<string> CreateLoanAsync(Loan loan, V3LoanCreateOptions? options = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a loan from raw JSON.
        /// </summary>
        Task<string> CreateLoanRawAsync(string loan, string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates a loan.
        /// </summary>
        Task UpdateLoanAsync(Loan loan, V3LoanUpdateOptions? options = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates a loan from raw JSON.
        /// </summary>
        Task<string> UpdateLoanRawAsync(string loanId, string loan, string? queryString = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a loan.
        /// </summary>
        Task DeleteLoanAsync(string loanId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a loan and returns whether the response was successful.
        /// </summary>
        Task<bool> TryDeleteLoanAsync(string loanId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Converts a MISMO 3.4 file to a V3 loan contract. This does not create the loan.
        /// </summary>
        /// <remarks>See <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/converter-to-import-new-loan">V3 Converter to Import New Loan</see>.</remarks>
        Task<string> ConvertFromMismo34RawAsync(string mismo34, CancellationToken cancellationToken = default);

        /// <summary>
        /// Converts a MISMO 3.4 file to a V3 loan contract. This does not create the loan.
        /// </summary>
        Task<string> ConvertFromMismo34RawAsync(Stream mismo34, CancellationToken cancellationToken = default);

        /// <summary>
        /// Imports a MISMO 3.4 file onto an existing loan.
        /// </summary>
        /// <remarks>See <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/importer-to-update-loan">V3 Importer to Update Loan</see>.</remarks>
        Task<string> ImportMismo34RawAsync(string loanId, string mismo34, string? queryString = null, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// V3 Loan Apis.
    /// </summary>
    public sealed class LoansV3 : ApiObject, ILoansV3
    {
        internal const string Mismo34MediaType = "application/vnd.elliemae.mismo34+xml";

        internal LoansV3(EncompassRestClient client)
            : base(client, "encompass/v3")
        {
        }

        /// <inheritdoc/>
        public ILoanV3Apis GetLoanApis(string loanId)
        {
            Preconditions.NotNullOrEmpty(loanId, nameof(loanId));
            return new LoanV3Apis(Client, loanId);
        }

        /// <inheritdoc/>
        public async Task<Loan> GetLoanAsync(string loanId, V3LoanGetOptions? options = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(loanId, nameof(loanId));
            var loan = await GetDirtyAsync<Loan>($"loans/{loanId}", options?.ToQueryString(), nameof(GetLoanAsync), loanId, cancellationToken).ConfigureAwait(false);
            loan.Initialize(Client, loan.EncompassId!);
            return loan;
        }

        /// <inheritdoc/>
        public Task<string> GetLoanRawAsync(string loanId, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(loanId, nameof(loanId));
            return GetRawAsync($"loans/{loanId}", queryString, nameof(GetLoanRawAsync), loanId, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<string> CreateLoanAsync(Loan loan, V3LoanCreateOptions? options = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(loan, nameof(loan));
            if (string.IsNullOrWhiteSpace(options?.LoanFolder))
            {
                throw new ArgumentException($"{nameof(V3LoanCreateOptions.LoanFolder)} is required by V3 Create Loan.", nameof(options));
            }
            var loanId = await PostPopulateDirtyAsync("loans", options?.ToQueryString(), nameof(CreateLoanAsync), loan, options?.Populate == true, cancellationToken).ConfigureAwait(false);
            loan.Initialize(Client, loanId);
            return loanId;
        }

        /// <inheritdoc/>
        public Task<string> CreateLoanRawAsync(string loan, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(loan, nameof(loan));
            return PostAsync("loans", queryString, new JsonStringContent(loan), nameof(CreateLoanRawAsync), null, cancellationToken, ReadAsStringElseLocationFunc);
        }

        /// <inheritdoc/>
        public Task UpdateLoanAsync(Loan loan, V3LoanUpdateOptions? options = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(loan, nameof(loan));
            Preconditions.NotNullOrEmpty(loan.EncompassId, $"{nameof(loan)}.{nameof(loan.EncompassId)}");
            loan.Initialize(Client, loan.EncompassId);
            return PatchPopulateDirtyAsync($"loans/{loan.EncompassId}", options?.ToQueryString(), JsonStreamContent.Create(loan), nameof(UpdateLoanAsync), loan.EncompassId, loan, options?.Populate == true, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> UpdateLoanRawAsync(string loanId, string loan, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(loanId, nameof(loanId));
            Preconditions.NotNullOrEmpty(loan, nameof(loan));
            return PatchRawAsync($"loans/{loanId}", queryString, new JsonStringContent(loan), nameof(UpdateLoanRawAsync), loanId, cancellationToken);
        }

        /// <inheritdoc/>
        public Task DeleteLoanAsync(string loanId, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(loanId, nameof(loanId));
            return DeleteAsync($"loans/{loanId}", null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> TryDeleteLoanAsync(string loanId, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(loanId, nameof(loanId));
            return TryDeleteAsync($"loans/{loanId}", null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> ConvertFromMismo34RawAsync(string mismo34, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(mismo34, nameof(mismo34));
            return PostRawAsync("converter/loans", null, CreateMismoContent(new StringContent(mismo34)), nameof(ConvertFromMismo34RawAsync), null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> ConvertFromMismo34RawAsync(Stream mismo34, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNull(mismo34, nameof(mismo34));
            return PostRawAsync("converter/loans", null, CreateMismoContent(new StreamContent(mismo34)), nameof(ConvertFromMismo34RawAsync), null, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<string> ImportMismo34RawAsync(string loanId, string mismo34, string? queryString = null, CancellationToken cancellationToken = default)
        {
            Preconditions.NotNullOrEmpty(loanId, nameof(loanId));
            Preconditions.NotNullOrEmpty(mismo34, nameof(mismo34));
            return PostRawAsync($"loans/{loanId}/importer", queryString, CreateMismoContent(new StringContent(mismo34)), nameof(ImportMismo34RawAsync), loanId, cancellationToken);
        }

        private static HttpContent CreateMismoContent(HttpContent content)
        {
            content.Headers.ContentType = new MediaTypeHeaderValue(Mismo34MediaType);
            return content;
        }
    }

    /// <summary>
    /// Query options for V3 Get Loan.
    /// </summary>
    public sealed class V3LoanGetOptions
    {
        /// <summary>
        /// Comma-separated loan entities. Stored as supplied.
        /// </summary>
        public string? Entities { get; set; }

        /// <summary>
        /// Include empty fields and objects.
        /// </summary>
        public bool? IncludeEmpty { get; set; }

        /// <summary>
        /// Include records removed from entities.
        /// </summary>
        public bool? IncludeRemoved { get; set; }

        /// <summary>
        /// <c>entity</c>, <c>logs</c>, or <c>full</c>.
        /// </summary>
        public string? View { get; set; }

        internal string ToQueryString()
        {
            var query = new QueryParameters();
            if (!string.IsNullOrEmpty(Entities))
            {
                query.Add("entities", Entities);
            }
            if (IncludeEmpty.HasValue)
            {
                query.Add("includeEmpty", IncludeEmpty.Value ? "true" : "false");
            }
            if (IncludeRemoved.HasValue)
            {
                query.Add("includeRemoved", IncludeRemoved.Value ? "true" : "false");
            }
            if (!string.IsNullOrEmpty(View))
            {
                query.Add("view", View);
            }
            return query.ToString();
        }
    }

    /// <summary>
    /// Query options for V3 Create Loan.
    /// </summary>
    public sealed class V3LoanCreateOptions
    {
        /// <summary>
        /// Loan folder. Required by V3 Create Loan.
        /// </summary>
        public string? LoanFolder { get; set; }

        /// <summary>
        /// <c>entity</c>, <c>full</c>, <c>id</c>, or <c>logs</c>. <c>entity</c> and <c>full</c> also populate the loan object when <see cref="Populate"/> is true.
        /// </summary>
        public string? View { get; set; }

        /// <summary>
        /// Populates the loan from the response. Sends <c>view=entity</c> when <see cref="View"/> is empty.
        /// </summary>
        public bool Populate { get; set; }

        /// <summary>
        /// Optional action, such as <c>tpoRegister</c>.
        /// </summary>
        public string? Action { get; set; }

        /// <summary>
        /// User id assigned as loan officer.
        /// </summary>
        public string? LoanOfficerId { get; set; }

        /// <summary>
        /// Template type applied at creation. Required when <see cref="TemplatePath"/> is set.
        /// </summary>
        public string? TemplateType { get; set; }

        /// <summary>
        /// Template path applied at creation.
        /// </summary>
        public string? TemplatePath { get; set; }

        internal string ToQueryString()
        {
            var query = new QueryParameters();
            if (!string.IsNullOrEmpty(LoanFolder))
            {
                query.Add("loanFolder", LoanFolder);
            }
            var view = View;
            if (string.IsNullOrEmpty(view) && Populate)
            {
                view = "entity";
            }
            if (!string.IsNullOrEmpty(view))
            {
                query.Add("view", view);
            }
            if (!string.IsNullOrEmpty(Action))
            {
                query.Add("action", Action);
            }
            if (!string.IsNullOrEmpty(LoanOfficerId))
            {
                query.Add("loId", LoanOfficerId);
            }
            if (!string.IsNullOrEmpty(TemplateType))
            {
                query.Add("templateType", TemplateType);
            }
            if (!string.IsNullOrEmpty(TemplatePath))
            {
                query.Add("templatePath", TemplatePath);
            }
            return query.ToString();
        }
    }

    /// <summary>
    /// Query options for V3 Update Loan.
    /// </summary>
    public sealed class V3LoanUpdateOptions
    {
        /// <summary>
        /// Lock id already acquired for the loan.
        /// </summary>
        public string? LockId { get; set; }

        /// <summary>
        /// Optional action, such as <c>tpoRegister</c>.
        /// </summary>
        public string? Action { get; set; }

        /// <summary>
        /// Response view. <c>entity</c> is sent when <see cref="Populate"/> is true and this is empty.
        /// </summary>
        public string? View { get; set; }

        /// <summary>
        /// Populates the loan from the response.
        /// </summary>
        public bool Populate { get; set; }

        /// <summary>
        /// When true, returns the updated loan without saving it.
        /// </summary>
        public bool? Preview { get; set; }

        internal string ToQueryString()
        {
            var query = new QueryParameters();
            if (!string.IsNullOrEmpty(LockId))
            {
                query.Add("lockId", LockId);
            }
            if (!string.IsNullOrEmpty(Action))
            {
                query.Add("action", Action);
            }
            var view = View;
            if (string.IsNullOrEmpty(view) && Populate)
            {
                view = "entity";
            }
            if (!string.IsNullOrEmpty(view))
            {
                query.Add("view", view);
            }
            if (Preview.HasValue)
            {
                query.Add("preview", Preview.Value ? "true" : "false");
            }
            return query.ToString();
        }
    }

    /// <summary>
    /// Loan-scoped V3 routes.
    /// </summary>
    public interface ILoanV3Apis : ILoanApiObject
    {
        /// <summary>
        /// V3 field reader. Canonical field ids are not supported.
        /// </summary>
        ILoanFieldReaderV3 FieldReader { get; }

        /// <summary>
        /// V3 field writer.
        /// </summary>
        ILoanFieldWriter FieldWriter { get; }

        /// <summary>
        /// V3 eFolder attachments. Replaces the V1 attachment routes sunset in Encompass 27.1.
        /// </summary>
        ILoanAttachmentsV3 Attachments { get; }

        /// <summary>
        /// Enhanced conditions.
        /// </summary>
        IEnhancedConditions EnhancedConditions { get; }

        /// <summary>
        /// Funding fees and balances.
        /// </summary>
        ILoanFunding Funding { get; }
    }

    /// <summary>
    /// Loan-scoped V3 routes.
    /// </summary>
    public sealed class LoanV3Apis : LoanApiObject, ILoanV3Apis
    {
        private LoanFieldReaderV3? _fieldReader;
        private LoanFieldWriter? _fieldWriter;
        private LoanAttachmentsV3? _attachments;
        private EnhancedConditions? _enhancedConditions;
        private LoanFunding? _funding;

        internal LoanV3Apis(EncompassRestClient client, string loanId)
            : base(client, loanId, null, "v3")
        {
        }

        /// <inheritdoc/>
        public LoanFieldReaderV3 FieldReader => _fieldReader ??= new LoanFieldReaderV3(Client, LoanId);

        ILoanFieldReaderV3 ILoanV3Apis.FieldReader => FieldReader;

        /// <inheritdoc/>
        public LoanFieldWriter FieldWriter => _fieldWriter ??= new LoanFieldWriter(Client, LoanId);

        ILoanFieldWriter ILoanV3Apis.FieldWriter => FieldWriter;

        /// <inheritdoc/>
        public LoanAttachmentsV3 Attachments => _attachments ??= new LoanAttachmentsV3(Client, LoanId);

        ILoanAttachmentsV3 ILoanV3Apis.Attachments => Attachments;

        /// <inheritdoc/>
        public EnhancedConditions EnhancedConditions => _enhancedConditions ??= new EnhancedConditions(Client, LoanId);

        IEnhancedConditions ILoanV3Apis.EnhancedConditions => EnhancedConditions;

        /// <inheritdoc/>
        public LoanFunding Funding => _funding ??= new LoanFunding(Client, LoanId);

        ILoanFunding ILoanV3Apis.Funding => Funding;
    }
}
