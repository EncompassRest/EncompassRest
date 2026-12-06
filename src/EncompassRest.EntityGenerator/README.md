# EncompassRest.EntityGenerator

Generates the loan models in `src/EncompassRest/Loans`, their enums in `src/EncompassRest/Loans/Enums`, and the embedded field descriptor files (`LoanFields.json`, `LoanFieldPatterns.json`, `VirtualFields.json`, `VirtualFieldPatterns.json` and `LoanFields.zip`).

It no longer needs the Encompass desktop SDK. It reads Encompass Developer Connect schema metadata, saved in `Snapshot/`:

| File | Endpoint | Used for |
| --- | --- | --- |
| `LoanSchema.v1.json.gz` | [`GET /encompass/v1/schema/loan?includeFieldExtensions=true`](https://developer.icemortgagetechnology.com/developer-connect/reference/get-loan-schema) | Entities, properties, types, options and field ID mappings |
| `StandardFields.v3.json.gz` | [`GET /encompass/v3/schemas/loan/standardFields`](https://developer.icemortgagetechnology.com/developer-connect/reference/get-field-schema-1) | Field descriptions, formats and options |
| `VirtualFields.v3.json.gz` | [`GET /encompass/v3/schemas/loan/virtualFields`](https://developer.icemortgagetechnology.com/developer-connect/reference/get-virtual-fields) | Virtual field IDs, descriptions and formats |

The snapshot is stored as compact (unindented) UTF-8 JSON, gzip-compressed. Standard and virtual field definitions are sorted by id, and the keys of each field object are sorted, so a refresh still produces a reviewable diff. The loan schema keeps the key order Encompass returned. The generator also reads a leftover plain `.json` file if the `.json.gz` is missing. The snapshot holds field definitions only, never loan data or credentials.

## Regenerate from the saved snapshot

No Encompass access is needed:

```
dotnet run --project src/EncompassRest.EntityGenerator
```

## Refresh the snapshot from an Encompass instance

Set the credentials as environment variables, then run with `--refresh-snapshot`. The generator tries the client credentials grant first and falls back to the password grant when `ENCOMPASS_USERNAME` and `ENCOMPASS_PASSWORD` are set.

```
export ENCOMPASS_INSTANCE_ID=... ENCOMPASS_CLIENT_ID=... ENCOMPASS_CLIENT_SECRET=...
export ENCOMPASS_USERNAME=... ENCOMPASS_PASSWORD=...   # only for the password grant
dotnet run --project src/EncompassRest.EntityGenerator -- --refresh-snapshot
```

Add `--snapshot-only` to save the snapshot without regenerating. Without `--refresh-snapshot`, that rewrites an existing snapshot in the current compressed format. Run with `--help` for all options.

## Backward compatibility

Regenerating never changes the public surface in a breaking way:

- An existing `string` or `StringEnumValue<T>` property keeps its type when the schema's options change. Options the kept enum doesn't describe go into `OptionsJson`.
- Properties Encompass drops from the schema are listed in `s_retainedPropertySchemas`, still generated, and marked `[Obsolete]`.
- Enums with hand-written members, such as obsolete aliases, are listed in `s_handMaintainedEnums` and aren't overwritten.
- `V3 Get Virtual Fields` doesn't return options, so options already in `VirtualFields.json` and `VirtualFieldPatterns.json` are kept.

Build the generator against the committed models before regenerating, since it compares against the compiled `EncompassRest` assembly.
