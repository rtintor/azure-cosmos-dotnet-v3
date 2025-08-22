//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

#if DPP_SDK
namespace Microsoft.Azure.Cosmos.Encryption.Custom.Samples.Dpp
{
    using System;
    using System.Collections.Generic;
    // DPP SDK namespaces - ensure packages are referenced in the consuming app or sample project.
    using Microsoft.Identity.Services.DataProtection;
    using Microsoft.Identity.Services.DataProtection.Serialization.Json;

    /// <summary>
    /// DEK implementation that delegates encryption/decryption to the DPP SDK using a ProtectionBoundaryContainer.
    /// The provided rawKey is used as a Data Protection Key (DPK) secret source.
    /// </summary>
    internal sealed class DppDek : DataEncryptionKey
    {
        private static volatile DppOptions? options;
        private static readonly object gate = new object();

        private readonly byte[] dpk;
        private readonly ProtectionBoundaryContainer boundary;

        public DppDek(byte[] rawKey)
        {
            this.dpk = rawKey ?? throw new ArgumentNullException(nameof(rawKey));

            // Use configured singleton boundary if provided, else create a default one.
            var current = options;
            if (current?.BoundarySingleton is not null)
            {
                this.boundary = current.BoundarySingleton;
            }
            else
            {
                // Minimal setup: Binary encryption configuration with Json serializer for payloads.
                // For production, prefer passing a singleton via Configure(options) to enable DPP auditing.
                var config = ProtectionConfigurations.BinaryEncryptionConfiguration
                    .WithSerializer(new JsonContentSerializer());

                this.boundary = new ProtectionBoundaryContainer(config);
            }
        }

        public override byte[] RawKey => this.dpk;

        public override string EncryptionAlgorithm => CustomAlgorithmRegistration.AlgorithmName;

        public override byte[] EncryptData(byte[] plainText)
        {
            if (plainText is null) throw new ArgumentNullException(nameof(plainText));

            // Bind context (AAD). Default includes algorithm; caller can extend via Configure.
            var contextMap = new Dictionary<string, string> { { "alg", this.EncryptionAlgorithm } };
            var current = options;
            if (current?.ContextFactory is not null)
            {
                foreach (var kvp in current.ContextFactory())
                {
                    // Do not overwrite default keys unless explicitly intended.
                    if (!contextMap.ContainsKey(kvp.Key))
                    {
                        contextMap[kvp.Key] = kvp.Value;
                    }
                }
            }
            var context = contextMap.ToDataContext();

            // DPP typically protects typed payloads; we wrap bytes.
            var payload = new Payload { Data = plainText };
            var protectedPayload = this.boundary.ProtectData(payload, context).GetAwaiter().GetResult();
            return protectedPayload.ToByteArray();
        }

        public override int EncryptData(byte[] plainText, int plainTextOffset, int plainTextLength, byte[] output, int outputOffset)
        {
            if (plainText is null) throw new ArgumentNullException(nameof(plainText));
            if (output is null) throw new ArgumentNullException(nameof(output));

            byte[] slice = plainTextOffset == 0 && plainTextLength == plainText.Length
                ? plainText
                : plainText.AsSpan(plainTextOffset, plainTextLength).ToArray();

            byte[] result = this.EncryptData(slice);
            result.CopyTo(output.AsSpan(outputOffset));
            return result.Length;
        }

        public override int GetEncryptByteCount(int plainTextLength)
        {
            // DPP adds format overhead; conservatively assume up to 30% growth plus constant.
            // Adjust based on actual chosen configuration if needed.
            const int constantOverhead = 128; // envelope + headers approx
            int variable = (int)Math.Ceiling(plainTextLength * 1.3);
            return checked(variable + constantOverhead);
        }

        public override byte[] DecryptData(byte[] cipherText)
        {
            if (cipherText is null) throw new ArgumentNullException(nameof(cipherText));
            var contextMap = new Dictionary<string, string> { { "alg", this.EncryptionAlgorithm } };
            var current = options;
            if (current?.ContextFactory is not null)
            {
                foreach (var kvp in current.ContextFactory())
                {
                    if (!contextMap.ContainsKey(kvp.Key))
                    {
                        contextMap[kvp.Key] = kvp.Value;
                    }
                }
            }
            var context = contextMap.ToDataContext();

            var unprotected = this.boundary.UnprotectData<Payload>(cipherText, context).GetAwaiter().GetResult();
            return unprotected.Data ?? Array.Empty<byte>();
        }

        public override int DecryptData(byte[] cipherText, int cipherTextOffset, int cipherTextLength, byte[] output, int outputOffset)
        {
            if (cipherText is null) throw new ArgumentNullException(nameof(cipherText));
            if (output is null) throw new ArgumentNullException(nameof(output));

            byte[] slice = cipherTextOffset == 0 && cipherTextLength == cipherText.Length
                ? cipherText
                : cipherText.AsSpan(cipherTextOffset, cipherTextLength).ToArray();

            byte[] result = this.DecryptData(slice);
            result.CopyTo(output.AsSpan(outputOffset));
            return result.Length;
        }

        public override int GetDecryptByteCount(int cipherTextLength)
        {
            // Upper bound is ciphertextLength; actual plaintext will be <= ciphertext length.
            return cipherTextLength;
        }

        // Simple wrapper DTO for raw bytes to satisfy DPP typed payloads.
        public sealed class Payload
        {
            public byte[] Data { get; set; } = Array.Empty<byte>();
        }

        /// <summary>
        /// Configure global options for DPP usage. Call once during app startup.
        /// </summary>
        public static void Configure(DppOptions newOptions)
        {
            if (newOptions is null) throw new ArgumentNullException(nameof(newOptions));
            lock (gate)
            {
                options = newOptions;
            }
        }
    }

    /// <summary>
    /// Options to customize DPP-backed encryption usage.
    /// </summary>
    public sealed class DppOptions
    {
        /// <summary>
        /// Provide a singleton ProtectionBoundaryContainer to enable auditing and reuse.
        /// If not set, a default BinaryEncryptionConfiguration + Json serializer is used per DEK instance.
        /// </summary>
        public ProtectionBoundaryContainer? BoundarySingleton { get; init; }

        /// <summary>
        /// Optional factory for additional context (AAD) to bind to protected data.
        /// Keys that collide with defaults (e.g., "alg") are ignored unless absent.
        /// </summary>
        public Func<Dictionary<string, string>>? ContextFactory { get; init; }
    }
}
#endif
