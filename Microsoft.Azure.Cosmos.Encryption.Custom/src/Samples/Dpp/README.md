# DPP-backed custom encryption sample (opt-in)

This sample shows how to plug Microsoft Data Protection and Provenance (DPP) SDK into the Cosmos Encryption.Custom algorithm registry without taking a hard dependency in the library. It intentionally avoids assuming a specific crypto mode; it uses a generic DPP protection configuration.

Status:

- Code is compiled only when the `DPP_SDK` compilation symbol is defined.
- You should reference the DPP SDK packages in your app or a sample adapter project:
  - Microsoft.Identity.Services.DataProtection.Core or .Jwt
  - Microsoft.Identity.Services.DataProtection.Serialization.Json

Enable:

1) Add the packages to your app or a samples project.
2) Define `DPP_SDK` for that project (Build > Conditional compilation symbols).
3) Call `CustomAlgorithmRegistration.Register()` once at startup.
4) Optionally configure a singleton ProtectionBoundaryContainer and context factory:

   // C# sample
   var config = ProtectionConfigurations.BinaryEncryptionConfiguration
     .WithSerializer(new JsonContentSerializer());
   var boundary = new ProtectionBoundaryContainer(config);
  DppDek.Configure(new DppOptions
   {
     BoundarySingleton = boundary,
     ContextFactory = () => new Dictionary<string,string>
     {
       { "tenant", "contoso" },
       { "scope", "cosmos-item" }
     }
   });

Notes:

- The sample binds a minimal context `{ alg = DataProtection }`. Provide your own context (AAD) for provenance checks (e.g., tenant, partition keys, resource IDs).
- For production, build and reuse a singleton `ProtectionBoundaryContainer` to enable DPP auditing.
- Size overhead is conservative in `GetEncryptByteCount`; tune based on your chosen configuration.
