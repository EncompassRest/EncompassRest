#nullable enable
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace EncompassRest
{
    /// <summary>
    /// Downloads a <see cref="SchemaSnapshot"/> from an Encompass instance through Developer Connect.
    /// </summary>
    internal static class LiveSchemaSnapshotReader
    {
        private const int StandardFieldsPageSize = 3000;

        /// <summary>
        /// Downloads the loan schema, standard field definitions and virtual field definitions.
        /// </summary>
        /// <param name="output">Where progress is written. Credentials and tokens are never written.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns></returns>
        public static async Task<SchemaSnapshot> ReadAsync(TextWriter output, CancellationToken cancellationToken = default)
        {
            using (var client = await CreateClientAsync(output, cancellationToken).ConfigureAwait(false))
            {
                // https://developer.icemortgagetechnology.com/developer-connect/reference/get-loan-schema
                var loanSchemaJson = await client.Schema.GetLoanSchemaRawAsync("includeFieldExtensions=true", cancellationToken).ConfigureAwait(false);
                output.WriteLine("Downloaded the V1 loan schema.");

                // https://developer.icemortgagetechnology.com/developer-connect/reference/get-field-schema-1
                var standardFields = new JArray();
                var start = 0;
                while (true)
                {
                    var page = JArray.Parse(await client.Schema.GetStandardFieldsV3RawAsync(start, StandardFieldsPageSize, cancellationToken: cancellationToken).ConfigureAwait(false));
                    foreach (var field in page)
                    {
                        standardFields.Add(field);
                    }
                    if (page.Count < StandardFieldsPageSize)
                    {
                        break;
                    }
                    start += page.Count;
                }
                output.WriteLine($"Downloaded {standardFields.Count} V3 standard field definitions.");

                // https://developer.icemortgagetechnology.com/developer-connect/reference/get-virtual-fields
                var virtualFieldsJson = await client.Schema.GetVirtualFieldsV3RawAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
                output.WriteLine("Downloaded the V3 virtual field definitions.");

                return new SchemaSnapshot(loanSchemaJson, standardFields.ToString(), virtualFieldsJson);
            }
        }

        private static async Task<IEncompassRestClient> CreateClientAsync(TextWriter output, CancellationToken cancellationToken)
        {
            var instanceId = GetRequiredVariable("ENCOMPASS_INSTANCE_ID");
            var parameters = new ClientParameters(GetRequiredVariable("ENCOMPASS_CLIENT_ID"), GetRequiredVariable("ENCOMPASS_CLIENT_SECRET"));
            var userName = Environment.GetEnvironmentVariable("ENCOMPASS_USERNAME");
            var password = Environment.GetEnvironmentVariable("ENCOMPASS_PASSWORD");
            var hasUserCredentials = !string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(password);

            try
            {
                var client = await EncompassRestClient.CreateFromClientCredentialsAsync(parameters, instanceId, cancellationToken).ConfigureAwait(false);
                output.WriteLine("Signed in with the client credentials grant.");
                return client;
            }
            catch (EncompassRestException ex) when (hasUserCredentials)
            {
                output.WriteLine($"The client credentials grant was refused (HTTP {(int)ex.StatusCode}); trying the password grant.");
            }

            var passwordClient = await EncompassRestClient.CreateFromUserCredentialsAsync(parameters, instanceId, userName!, password!, cancellationToken).ConfigureAwait(false);
            output.WriteLine("Signed in with the password grant.");
            return passwordClient;
        }

        private static string GetRequiredVariable(string name)
        {
            var value = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrEmpty(value))
            {
                throw new InvalidOperationException($"Set the {name} environment variable to refresh the schema snapshot.");
            }
            return value!;
        }
    }
}
