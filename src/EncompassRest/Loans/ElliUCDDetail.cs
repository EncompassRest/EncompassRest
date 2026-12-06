using EncompassRest.Utilities;
using Newtonsoft.Json;

namespace EncompassRest.Loans
{
    /// <summary>
    /// ElliUCDDetail
    /// </summary>
    public sealed partial class ElliUCDDetail : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<string?>? _cdFields;
        private DirtyValue<string?>? _leFields;

        /// <summary>
        /// ElliUCDDetail cdFields. Encompass may return either a string or an object.
        /// </summary>
        [JsonConverter(typeof(JsonValueOrStringConverter))]
        public string? cdFields { get => _cdFields; set => SetField(ref _cdFields, value); }

        /// <summary>
        /// ElliUCDDetail leFields. Encompass may return either a string or an object.
        /// </summary>
        [JsonConverter(typeof(JsonValueOrStringConverter))]
        public string? leFields { get => _leFields; set => SetField(ref _leFields, value); }
    }
}