//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Cosmos.Encryption.Custom.Samples
{
    using System;

    /// <summary>
    /// Example of how to register a custom algorithm implementation at process startup.
    /// Replace the stubbed DataProtectionDek with your implementation.
    /// </summary>
    internal static class CustomAlgorithmRegistration
    {
        public const string AlgorithmName = "DataProtection";

        public static void Register()
        {
            // This registers a factory to construct a DataEncryptionKey from raw bytes.
            // The raw bytes are treated as a secret and are wrapped via EncryptionKeyWrapProvider.
            var factory = GetDekFactory();
            DataEncryptionAlgorithmFactory.Register(
                AlgorithmName,
                factory,
                usesRawDek: true);
        }

        private static Func<byte[], DataEncryptionKey> GetDekFactory()
        {
            #if DPP_SDK
            // Use the DPP-backed implementation when the DPP SDK is available in your build.
            return rawKey => new Dpp.DppDek(rawKey);
            #elif NET8_0_OR_GREATER
            return rawKey => new AesGcmDek(rawKey);
            #else
            return rawKey => new DataProtectionDek(rawKey);
            #endif
        }

        private sealed class DataProtectionDek : DataEncryptionKey
        {
            private readonly byte[] key;

            public DataProtectionDek(byte[] rawKey)
            {
                this.key = rawKey ?? throw new ArgumentNullException(nameof(rawKey));
            }

            public override byte[] RawKey => this.key;

            public override string EncryptionAlgorithm => AlgorithmName;

            public override byte[] EncryptData(byte[] plainText)
            {
                // Implement using your chosen encryption method. This placeholder performs no real encryption.
                throw new NotImplementedException("Provide encrypt implementation.");
            }

            public override int EncryptData(byte[] plainText, int plainTextOffset, int plainTextLength, byte[] output, int outputOffset)
            {
                // Implement streaming/buffered encryption. Return written bytes count.
                throw new NotImplementedException("Provide encrypt (buffered) implementation.");
            }

            public override int GetEncryptByteCount(int plainTextLength)
            {
                // Return ciphertext length for a given plaintext length. Include tag size, IV, etc.
                throw new NotImplementedException("Return ciphertext size for your algorithm.");
            }

            public override byte[] DecryptData(byte[] cipherText)
            {
                // Implement using your chosen decryption method.
                throw new NotImplementedException("Provide decrypt implementation.");
            }

            public override int DecryptData(byte[] cipherText, int cipherTextOffset, int cipherTextLength, byte[] output, int outputOffset)
            {
                // Implement streaming/buffered decryption. Return written bytes count.
                throw new NotImplementedException("Provide decrypt (buffered) implementation.");
            }

            public override int GetDecryptByteCount(int cipherTextLength)
            {
                // Return an upper bound of plaintext size for a given ciphertext length.
                throw new NotImplementedException("Return plaintext upper bound for your algorithm.");
            }
        }
    }
}
