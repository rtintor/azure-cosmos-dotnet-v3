//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Cosmos.Encryption.Custom
{
    using System;
    using System.Collections.Concurrent;

    /// <summary>
    /// Registry for plug-in data encryption algorithms.
    /// Consumers can register an algorithm string and a factory that constructs a DataEncryptionKey
    /// from raw DEK bytes. Registered algorithms are treated as "raw key" algorithms for wrapping/unwrapping
    /// using the configured EncryptionKeyWrapProvider.
    /// </summary>
    public static class DataEncryptionAlgorithmFactory
    {
        internal sealed class Registration
        {
            public Func<byte[], DataEncryptionKey> Factory { get; }

            public bool UsesRawDek { get; }

            public Func<int, byte[]> KeyGenerator { get; }

            public Registration(Func<byte[], DataEncryptionKey> factory, bool usesRawDek, Func<int, byte[]> keyGenerator)
            {
                this.Factory = factory ?? throw new ArgumentNullException(nameof(factory));
                this.UsesRawDek = usesRawDek;
                this.KeyGenerator = keyGenerator;
            }
        }

        private static readonly ConcurrentDictionary<string, Registration> Registrations = new ConcurrentDictionary<string, Registration>(StringComparer.Ordinal);

        /// <summary>
        /// Register a custom algorithm.
        /// </summary>
        /// <param name="algorithm">Algorithm identifier string.</param>
        /// <param name="factory">Factory to construct a DataEncryptionKey from raw key bytes.</param>
        /// <param name="usesRawDek">True if the algorithm stores raw DEK bytes (wrapped via EncryptionKeyWrapProvider). Defaults to true.</param>
        /// <param name="keyGenerator">Optional custom raw DEK generator. If null, 32 random bytes are generated.</param>
        public static void Register(string algorithm, Func<byte[], DataEncryptionKey> factory, bool usesRawDek = true, Func<int, byte[]> keyGenerator = null)
        {
            if (string.IsNullOrWhiteSpace(algorithm))
            {
                throw new ArgumentNullException(nameof(algorithm));
            }

            Registrations[algorithm] = new Registration(factory, usesRawDek, keyGenerator);
        }

        /// <summary>
        /// Checks if an algorithm has been registered.
        /// </summary>
        /// <param name="algorithm">Algorithm identifier string.</param>
        /// <returns>True if the algorithm is registered.</returns>
        public static bool IsRegistered(string algorithm)
        {
            if (string.IsNullOrWhiteSpace(algorithm))
            {
                return false;
            }

            return Registrations.ContainsKey(algorithm);
        }

        internal static bool IsRawDekAlgorithm(string algorithm)
        {
            if (!Registrations.TryGetValue(algorithm, out Registration registration))
            {
                return false;
            }

            return registration.UsesRawDek;
        }

        internal static DataEncryptionKey Create(string algorithm, byte[] rawKey)
        {
            if (!Registrations.TryGetValue(algorithm, out Registration registration))
            {
                throw new ArgumentException($"Algorithm not registered: {algorithm}", nameof(algorithm));
            }

            return registration.Factory(rawKey);
        }

        internal static byte[] GenerateKey(string algorithm)
        {
            if (Registrations.TryGetValue(algorithm, out Registration registration) && registration.KeyGenerator != null)
            {
                // Call custom generator with default size hint of 32 bytes.
                return registration.KeyGenerator(32);
            }

            // Default to 32 bytes raw key (256-bit) if no generator provided.
            byte[] rawKey = new byte[32];
            SecurityUtility.GenerateRandomBytes(rawKey);
            return rawKey;
        }
    }
}
