#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EncompassRest
{
    /// <summary>
    /// The Encompass schema metadata the generator works from: the V1 loan schema, the V3 standard field definitions and the V3 virtual field definitions.
    /// It holds field definitions only, never loan data or credentials, so it can be committed and the generator can run without Encompass access.
    /// Snapshot files are stored as compact UTF-8 JSON gzip-compressed (<c>*.json.gz</c>). Standard and virtual field definitions are sorted by id, and the keys of each field object are sorted, so refreshes still produce reviewable diffs. The loan schema keeps the key order Encompass returned, because that order is used when generating field mappings.
    /// </summary>
    internal sealed class SchemaSnapshot
    {
        internal const string LoanSchemaFileName = "LoanSchema.v1.json";
        internal const string StandardFieldsFileName = "StandardFields.v3.json";
        internal const string VirtualFieldsFileName = "VirtualFields.v3.json";
        internal const string CompressedExtension = ".gz";

        private static readonly JsonSerializer s_serializer = JsonSerializer.Create(new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Ignore });

        private readonly JObject _loanSchema;
        private readonly JArray _standardFields;
        private readonly JArray _virtualFields;

        /// <summary>
        /// The schema version Encompass reported for the loan schema.
        /// </summary>
        public string? SchemaVersion => _loanSchema.Value<string>("schema_version") ?? _loanSchema.Value<string>("schemaVersion");

        /// <summary>
        /// The raw V1 loan schema JSON, as returned by <c>GET /encompass/v1/schema/loan?includeFieldExtensions=true</c>.
        /// </summary>
        public string LoanSchemaJson => _loanSchema.ToString(Formatting.None);

        /// <summary>
        /// The V3 standard field definitions.
        /// </summary>
        public IReadOnlyList<StandardFieldDefinition> StandardFields { get; }

        /// <summary>
        /// The V3 virtual field definitions.
        /// </summary>
        public IReadOnlyList<VirtualFieldDefinition> VirtualFields { get; }

        /// <summary>
        /// Creates a snapshot from raw API responses.
        /// </summary>
        /// <param name="loanSchemaJson">The V1 loan schema JSON.</param>
        /// <param name="standardFieldsJson">The V3 standard field definitions JSON array.</param>
        /// <param name="virtualFieldsJson">The V3 virtual field definitions JSON array.</param>
        public SchemaSnapshot(string loanSchemaJson, string standardFieldsJson, string virtualFieldsJson)
            : this(JObject.Parse(loanSchemaJson), JArray.Parse(standardFieldsJson), JArray.Parse(virtualFieldsJson))
        {
        }

        private SchemaSnapshot(JObject loanSchema, JArray standardFields, JArray virtualFields)
        {
            // Do not reorder keys in the loan schema: FieldPatterns and FieldInstances are dictionaries whose iteration order is used when generating field mappings and comments.
            _loanSchema = loanSchema;
            _standardFields = SortById(standardFields);
            _virtualFields = SortById(virtualFields);
            StandardFields = _standardFields.ToObject<List<StandardFieldDefinition>>(s_serializer)!;
            VirtualFields = _virtualFields.ToObject<List<VirtualFieldDefinition>>(s_serializer)!;
        }

        /// <summary>
        /// Loads a snapshot from a folder. Prefers the gzip-compressed files, and falls back to plain <c>.json</c> when those are present instead.
        /// </summary>
        /// <param name="directory">The snapshot folder.</param>
        /// <returns></returns>
        public static SchemaSnapshot Load(string directory)
        {
            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException($"Schema snapshot folder '{directory}' does not exist. Run with --refresh-snapshot to create it.");
            }
            return new SchemaSnapshot(
                ReadObject(directory, LoanSchemaFileName),
                ReadArray(directory, StandardFieldsFileName),
                ReadArray(directory, VirtualFieldsFileName));
        }

        /// <summary>
        /// Saves the snapshot as compact gzip-compressed JSON. Standard and virtual field definitions are sorted by id, and the keys of each field object are sorted, so refreshes produce reviewable diffs.
        /// A leftover plain <c>.json</c> file for the same snapshot entry is removed so later loads use the compressed file.
        /// </summary>
        /// <param name="directory">The snapshot folder.</param>
        public void Save(string directory)
        {
            Directory.CreateDirectory(directory);
            WriteCompressed(directory, LoanSchemaFileName, _loanSchema);
            WriteCompressed(directory, StandardFieldsFileName, _standardFields);
            WriteCompressed(directory, VirtualFieldsFileName, _virtualFields);
        }

        private static JObject ReadObject(string directory, string fileName) => JObject.Parse(ReadText(directory, fileName));

        private static JArray ReadArray(string directory, string fileName) => JArray.Parse(ReadText(directory, fileName));

        private static string ReadText(string directory, string fileName)
        {
            var compressedPath = Path.Combine(directory, fileName + CompressedExtension);
            if (File.Exists(compressedPath))
            {
                return ReadGzip(compressedPath);
            }
            var plainPath = Path.Combine(directory, fileName);
            if (File.Exists(plainPath))
            {
                return File.ReadAllText(plainPath);
            }
            throw new FileNotFoundException($"Schema snapshot file '{fileName}{CompressedExtension}' or '{fileName}' was not found in '{directory}'.");
        }

        private static string ReadGzip(string path)
        {
            using (var fileStream = File.OpenRead(path))
            using (var gzipStream = new GZipStream(fileStream, CompressionMode.Decompress))
            using (var reader = new StreamReader(gzipStream, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }

        private static void WriteCompressed(string directory, string fileName, JToken token)
        {
            var compressedPath = Path.Combine(directory, fileName + CompressedExtension);
            var plainPath = Path.Combine(directory, fileName);
            using (var fileStream = File.Create(compressedPath))
            using (var gzipStream = new GZipStream(fileStream, CompressionLevel.SmallestSize, leaveOpen: true))
            using (var writer = new StreamWriter(gzipStream, new UTF8Encoding(false)))
            using (var jsonWriter = new JsonTextWriter(writer) { Formatting = Formatting.None, CloseOutput = false })
            {
                token.WriteTo(jsonWriter);
            }
            NormalizeGzipHeader(compressedPath);
            if (File.Exists(plainPath))
            {
                File.Delete(plainPath);
            }
        }

        // Zero the gzip mtime and set the OS byte to unknown so the same JSON produces the same file on every machine and at every time.
        private static void NormalizeGzipHeader(string path)
        {
            using (var fileStream = File.Open(path, FileMode.Open, FileAccess.ReadWrite))
            {
                if (fileStream.Length < 10)
                {
                    return;
                }
                fileStream.Position = 4;
                fileStream.Write(new byte[4], 0, 4);
                fileStream.Position = 9;
                fileStream.WriteByte(0xff);
            }
        }

        private static JArray SortById(JArray definitions) => new JArray(definitions.Select(SortKeys).OfType<JObject>().OrderBy(d => d.Value<string>("id"), StringComparer.OrdinalIgnoreCase).ThenBy(d => d.Value<string>("id"), StringComparer.Ordinal));

        private static JToken SortKeys(JToken token)
        {
            if (token is JObject obj)
            {
                var sorted = new JObject();
                foreach (var property in obj.Properties().OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    sorted.Add(property.Name, SortKeys(property.Value));
                }
                return sorted;
            }
            if (token is JArray array)
            {
                return new JArray(array.Select(SortKeys));
            }
            return token;
        }
    }
}
