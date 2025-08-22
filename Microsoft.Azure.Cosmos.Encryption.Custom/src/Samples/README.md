Custom algorithm registration (preview)

This folder shows how to plug a custom content-encryption algorithm into Encryption.Custom without modifying its core types.

How it works:

- Register an algorithm string and a DataEncryptionKey factory at process startup using DataEncryptionAlgorithmFactory.Register.
- Create DEKs with DataEncryptionKeyContainer.CreateDataEncryptionKeyAsync using your algorithm string. The raw DEK bytes will be wrapped using your configured EncryptionKeyWrapProvider.
- Use EncryptionOptions with your algorithm string for Create/Upsert/Replace operations. The MDE-style processor will call your DataEncryptionKey implementation for per-property encryption/decryption.

Notes:

- You must provide buffer-based methods and accurate GetEncryptByteCount/GetDecryptByteCount to avoid allocations and to size buffers correctly.
- Queries over encrypted fields require deterministic encryption; the sample path uses randomized mode like MDE. Deterministic support is out of scope for this stub.

Quick start

- At process startup, register your algorithm:

```csharp
using Microsoft.Azure.Cosmos.Encryption.Custom.Samples;
CustomAlgorithmRegistration.Register();
```

- Generate and create a DEK with your algorithm string (wrap/unwrap happens via your configured key wrap provider):

```csharp
using Microsoft.Azure.Cosmos.Encryption.Custom;
string algo = CustomAlgorithmRegistration.AlgorithmName;
byte[] rawKey = DataEncryptionKey.Generate(algo);
DataEncryptionKey dek = DataEncryptionKey.Create(rawKey, algo);
```

- Use EncryptionOptions per request with an EncryptionContainer:

```csharp
// Acquire an Encryptor that resolves DEKs by id (not shown here).
// Get an EncryptionContainer from a regular Container:
Container enc = container.WithEncryptor(encryptor);

EncryptionOptions opts = new EncryptionOptions
{
	DataEncryptionKeyId = "my-dek-id",
	EncryptionAlgorithm = algo,
	PathsToEncrypt = new[] { "/sensitive" }
};

await enc.CreateItemAsync(myItem, new PartitionKey(myItem.pk), new ItemRequestOptions { EncryptionOptions = opts });
```

Where to plug your crypto

- Implement DataEncryptionKey for your algorithm and register it via DataEncryptionAlgorithmFactory.Register.
- The per-property JSON encryption uses your DEK when EncryptionOptions.EncryptionAlgorithm matches your registered string.
