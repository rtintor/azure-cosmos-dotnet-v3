//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

#if NET8_0_OR_GREATER
namespace Microsoft.Azure.Cosmos.Encryption.Custom.Samples
{
    using System;
    using System.Buffers;
    using System.Security.Cryptography;

    /// <summary>
    /// Example AEAD DataEncryptionKey using AesGcm. Format: nonce(12) | ciphertext(N) | tag(16).
    /// This demonstrates the required contract. Replace with a DPP-backed implementation.
    /// </summary>
    internal sealed class AesGcmDek : DataEncryptionKey
    {
        private const int NonceSize = 12;
        private const int TagSize = 16;

        private readonly byte[] key;

        public AesGcmDek(byte[] rawKey)
        {
            this.key = rawKey ?? throw new ArgumentNullException(nameof(rawKey));
            if (this.key.Length != 16 && this.key.Length != 32)
            {
                throw new ArgumentException("Key must be 128 or 256 bits for AesGcm.", nameof(rawKey));
            }
        }

        public override byte[] RawKey => this.key;

        public override string EncryptionAlgorithm => CustomAlgorithmRegistration.AlgorithmName;

        public override byte[] EncryptData(byte[] plainText)
        {
            byte[] output = new byte[this.GetEncryptByteCount(plainText?.Length ?? 0)];
            int written = this.EncryptData(plainText, 0, plainText?.Length ?? 0, output, 0);
            if (written != output.Length)
            {
                Array.Resize(ref output, written);
            }

            return output;
        }

        public override int EncryptData(byte[] plainText, int plainTextOffset, int plainTextLength, byte[] output, int outputOffset)
        {
            if (plainText == null)
            {
                throw new ArgumentNullException(nameof(plainText));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            byte[] nonce = ArrayPool<byte>.Shared.Rent(NonceSize);
            try
            {
                RandomNumberGenerator.Fill(nonce.AsSpan(0, NonceSize));

                Span<byte> outSpan = output.AsSpan(outputOffset, NonceSize + plainTextLength + TagSize);
                nonce.AsSpan(0, NonceSize).CopyTo(outSpan.Slice(0, NonceSize));

                Span<byte> ciphertext = outSpan.Slice(NonceSize, plainTextLength);
                Span<byte> tag = outSpan.Slice(NonceSize + plainTextLength, TagSize);

                using AesGcm aes = new AesGcm(this.key, TagSize);
                aes.Encrypt(nonce.AsSpan(0, NonceSize), plainText.AsSpan(plainTextOffset, plainTextLength), ciphertext, tag);

                return NonceSize + plainTextLength + TagSize;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(nonce, clearArray: true);
            }
        }

        public override int GetEncryptByteCount(int plainTextLength)
        {
            return NonceSize + plainTextLength + TagSize;
        }

        public override byte[] DecryptData(byte[] cipherText)
        {
            byte[] output = new byte[this.GetDecryptByteCount(cipherText?.Length ?? 0)];
            int written = this.DecryptData(cipherText, 0, cipherText?.Length ?? 0, output, 0);
            Array.Resize(ref output, written);
            return output;
        }

        public override int DecryptData(byte[] cipherText, int cipherTextOffset, int cipherTextLength, byte[] output, int outputOffset)
        {
            if (cipherText == null)
            {
                throw new ArgumentNullException(nameof(cipherText));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            if (cipherTextLength < NonceSize + TagSize)
            {
                throw new ArgumentException("Ciphertext too short.");
            }

            ReadOnlySpan<byte> inSpan = cipherText.AsSpan(cipherTextOffset, cipherTextLength);
            ReadOnlySpan<byte> nonce = inSpan.Slice(0, NonceSize);
            ReadOnlySpan<byte> ciphertext = inSpan.Slice(NonceSize, cipherTextLength - NonceSize - TagSize);
            ReadOnlySpan<byte> tag = inSpan.Slice(cipherTextLength - TagSize, TagSize);

            using AesGcm aes = new AesGcm(this.key, TagSize);
            aes.Decrypt(nonce, ciphertext, tag, output.AsSpan(outputOffset, ciphertext.Length));

            return ciphertext.Length;
        }

        public override int GetDecryptByteCount(int cipherTextLength)
        {
            if (cipherTextLength < NonceSize + TagSize)
            {
                return 0;
            }

            return cipherTextLength - NonceSize - TagSize;
        }
    }
}
#endif
