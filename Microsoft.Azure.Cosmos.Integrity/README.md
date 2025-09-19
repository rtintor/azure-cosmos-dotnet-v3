# Microsoft.Azure.Cosmos.Integrity (prototype)

This is a minimal, non-intrusive skeleton for a new Cosmos SDK extension that adds per-item integrity protection using the Data Protection and Provenance (DPP) SDK.

It mirrors the pattern used by `Microsoft.Azure.Cosmos.Encryption`:
- `.WithIntegrity(...)` extension returns a wrapper `CosmosClient`.
- `IntegrityCosmosClient.GetContainer(...)` returns an `IntegrityContainer` that intercepts item operations.
- On write (Create/Replace/Upsert), the container computes a DPP signature/MAC over the item JSON (and binds it with additional context/AAD like id + partition key + container RID), and stores metadata under a reserved property (e.g. `_dppIntegrity`).
- On read and query, the container verifies the signature/MAC and throws or annotates responses if verification fails.

Note: This folder is not added to the solution; it is a design scaffold you can iterate on without impacting the existing build.

## Goals
- Integrity-only protection (no confidentiality), with built-in context checks via DPP.
- Pluggable key strategy:
  - Single trust boundary: HMAC configuration + managed envelope (e.g., dKDS) for low latency and size.
  - Multiple trust boundaries: Digital signatures with certificate validation (e.g., dSMS/AKV + SNI/MISE).
- AAD binding to prevent substitution: bind at minimum `id`, `partitionKey`, and container RID. Optionally bind tenant/user context.
- Versioned metadata to support future rotations and policy evolution.

## Usage sketch

```csharp
// Build AlgorithmBuilder with OTEL Audit enabled (required for SFI auditing)
// using Microsoft.Identity.Services.DataProtection.*;  // DPP SDK packages

var policiesJson = "{ /* see DPP Usage Guide for policy binding */ }";
// var algorithmBuilder = AlgorithmBuilder.Initialize(
//     System.Text.Json.JsonSerializer.Deserialize<CryptoPolicies>(policiesJson),
//     new AlgorithmBuilderOtelOptions(auditLoggerFactory, serviceMetadata));

var options = new IntegrityOptions
{
    // BoundaryContainer = new ProtectionBoundaryContainer(new JsonHmacConfiguration(/*...*/)),
    // or: new JsonSignatureConfiguration(/*...*/)
    // Choose metadata property name and behavior on verification failure
    MetadataPropertyName = "_dppIntegrity",
    ThrowOnVerificationFailure = true,
    // Optional: select which properties to sign; default is whole document minus a small exclude list
    IncludedPaths = new[] { "*" },
    ExcludedPaths = new[] { "_etag", "_ts" }
};

CosmosClient client = new CosmosClient(endpoint, key);
CosmosClient integrityClient = client.WithIntegrity(options);

Container c = integrityClient.GetContainer(dbId, containerId);
await c.CreateItemAsync(item, new PartitionKey(item.pk)); // will be signed
var read = await c.ReadItemAsync<MyType>(item.id, new PartitionKey(item.pk)); // will be verified
```

## Open questions and next steps
- Partial updates (Patch): first cut can block Patch with integrity enabled, or auto-read-modify-write.
- Transactional batch and bulk: add per-operation signing, similar to Encryption extension’s pattern.
- Change feed: verify on enumeration and expose an option to skip verify for throughput scenarios.
- Migration: offer a mode that accepts unsigned documents during rollout and flips to strict after backfill.

See `Microsoft.Azure.Cosmos.Encryption` for structure and flow we replicate here, and DPP SDK Usage Guide for configuration choices and auditing.
