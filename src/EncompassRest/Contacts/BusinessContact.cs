using System;
using System.Collections.Generic;
using System.Globalization;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using EncompassRest.Utilities;
using EnumsNET;
using Newtonsoft.Json;

namespace EncompassRest.Contacts
{
    /// <summary>
    /// BusinessContact
    /// </summary>
    public sealed class BusinessContact : Contact
    {
        private DirtyValue<StringEnumValue<BusinessContactCategory>>? _categoryId;
        private DirtyList<BusinessCategoryField>? _categoryFields;
        private DirtyValue<string?>? _companyName;
        private DirtyValue<int?>? _fees;
        private BusinessContactLicense? _personalContactLicense;
        private BusinessContactLicense? _businessContactLicense;
        private DirtyValue<bool?>? _noSpam;

        /// <summary>
        /// The business category id. Known categories are available from <see cref="BusinessContactCategory"/>.
        /// Custom categories configured in Encompass Settings are accepted as their id string.
        /// </summary>
        [JsonConverter(typeof(BusinessContactCategoryConverter))]
        public StringEnumValue<BusinessContactCategory> CategoryId { get => _categoryId; set => SetField(ref _categoryId, value); }

        /// <summary>
        /// BusinessContact CategoryFields
        /// </summary>
        [AllowNull]
        public IList<BusinessCategoryField> CategoryFields { get => GetField(ref _categoryFields); set => SetField(ref _categoryFields, value); }

        /// <summary>
        /// The contact's company name.
        /// </summary>
        public string? CompanyName { get => _companyName; set => SetField(ref _companyName, value); }

        /// <summary>
        /// Rate or fee charged by the contact’s services.
        /// </summary>
        public int? Fees { get => _fees; set => SetField(ref _fees, value); }

        /// <summary>
        /// Licensing information.
        /// </summary>
        [AllowNull]
        public BusinessContactLicense PersonalContactLicense { get => GetField(ref _personalContactLicense); set => SetField(ref _personalContactLicense, value); }

        /// <summary>
        /// Business licensing information.
        /// </summary>
        [AllowNull]
        public BusinessContactLicense BusinessContactLicense { get => GetField(ref _businessContactLicense); set => SetField(ref _businessContactLicense, value); }

        /// <summary>
        /// BusinessContact NoSpam
        /// </summary>
        public bool? NoSpam { get => _noSpam; set => SetField(ref _noSpam, value); }

        /// <summary>
        /// The contact type.
        /// </summary>
        [JsonIgnore]
        public override ContactType Type => ContactType.Business;

        /// <summary>
        /// Business contact creation constructor
        /// </summary>
        /// <param name="firstName">The contact's first name.</param>
        /// <param name="personalEmail">The contact's personal email address.</param>
        public BusinessContact(string firstName, string personalEmail)
            : base(firstName, personalEmail)
        {
        }

        /// <summary>
        /// Business contact update constructor
        /// </summary>
        /// <param name="client">The client to initialize the contact object with.</param>
        /// <param name="contactId">The contactId (or id) is the unique identifier of the contact.</param>
        /// <param name="firstName">The contact's first name.</param>
        /// <param name="personalEmail">The contact's personal email address.</param>
        public BusinessContact(EncompassRestClient client, string contactId, string firstName, string personalEmail)
            : this((IEncompassRestClient)client, contactId, firstName, personalEmail)
        {
        }

        /// <summary>
        /// Business contact update constructor
        /// </summary>
        /// <param name="client">The client to initialize the contact object with.</param>
        /// <param name="contactId">The contactId (or id) is the unique identifier of the contact.</param>
        /// <param name="firstName">The contact's first name.</param>
        /// <param name="personalEmail">The contact's personal email address.</param>
        public BusinessContact(IEncompassRestClient client, string contactId, string firstName, string personalEmail)
            : base(client, contactId, firstName, personalEmail)
        {
        }

        /// <summary>
        /// Business contact deserialization constructor
        /// </summary>
        [Obsolete("Use another constructor instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [JsonConstructor]
        public BusinessContact()
        {
        }
    }

    internal sealed class BusinessContactCategoryConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(StringEnumValue<BusinessContactCategory>);

        public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return new StringEnumValue<BusinessContactCategory>((string?)null);
            }
            var text = reader.Value?.ToString();
            if (text != null && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) && Enum.IsDefined(typeof(BusinessContactCategory), id))
            {
                text = ((BusinessContactCategory)id).ToString();
            }
            return new StringEnumValue<BusinessContactCategory>(text);
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            var text = value is StringEnumValue<BusinessContactCategory> enumValue ? enumValue.Value : value?.ToString();
            if (text != null && Enums.TryParse(text, false, out BusinessContactCategory category, EnumFormat.Name, EnumFormat.EnumMemberValue))
            {
                writer.WriteValue((int)category);
                return;
            }
            if (text != null && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            {
                writer.WriteValue(id);
                return;
            }
            writer.WriteValue(text);
        }
    }
}