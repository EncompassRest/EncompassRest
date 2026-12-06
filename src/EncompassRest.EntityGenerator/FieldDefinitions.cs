#nullable enable
using System.Collections.Generic;

namespace EncompassRest
{
    /// <summary>
    /// A standard field definition from <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/get-field-schema-1">V3 Get Field Schema</see>
    /// (<c>GET /encompass/v3/schemas/loan/standardFields</c>).
    /// </summary>
    internal sealed class StandardFieldDefinition
    {
        public string Id { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Format { get; set; }

        public bool? ReadOnly { get; set; }

        public bool? MultiInstance { get; set; }

        public List<FieldDefinitionOption>? Options { get; set; }
    }

    /// <summary>
    /// A virtual field definition from <see href="https://developer.icemortgagetechnology.com/developer-connect/reference/get-virtual-fields">V3 Get Virtual Fields</see>
    /// (<c>GET /encompass/v3/schemas/loan/virtualFields</c>).
    /// </summary>
    internal sealed class VirtualFieldDefinition
    {
        public string Id { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Format { get; set; }

        public bool MultiInstance { get; set; }

        public string? InstanceSpecifierType { get; set; }

        public string? VirtualFieldType { get; set; }

        public bool? ReadOnly { get; set; }

        public List<FieldDefinitionOption>? Options { get; set; }
    }

    /// <summary>
    /// An option of a field definition.
    /// </summary>
    internal sealed class FieldDefinitionOption
    {
        public string? Value { get; set; }

        public string? Text { get; set; }
    }
}
