//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

#if NET8_0_OR_GREATER
namespace Microsoft.Azure.Cosmos.Encryption.Tests
{
    using System;
    using Microsoft.Azure.Cosmos.Encryption.Custom;
    using Microsoft.Azure.Cosmos.Encryption.Custom.Samples;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class CustomAlgorithmRoundTripTests
    {
        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            _ = context;
            // Ensure the custom algorithm is registered for this process
            CustomAlgorithmRegistration.Register();
        }

        [TestMethod]
        public void ArrayEncryptDecrypt_RoundTrips()
        {
            byte[] rawKey = DataEncryptionKey.Generate(CustomAlgorithmRegistration.AlgorithmName);
            DataEncryptionKey dek = DataEncryptionKey.Create(rawKey, CustomAlgorithmRegistration.AlgorithmName);

            byte[] plaintext = new byte[64];
            new Random(42).NextBytes(plaintext);

            byte[] ciphertext = dek.EncryptData(plaintext);
            Assert.IsNotNull(ciphertext);
            Assert.AreNotEqual(Convert.ToBase64String(plaintext), Convert.ToBase64String(ciphertext));

            byte[] roundTrip = dek.DecryptData(ciphertext);
            CollectionAssert.AreEqual(plaintext, roundTrip);
        }

        [TestMethod]
        public void BufferEncryptDecrypt_RoundTrips()
        {
            byte[] rawKey = DataEncryptionKey.Generate(CustomAlgorithmRegistration.AlgorithmName);
            DataEncryptionKey dek = DataEncryptionKey.Create(rawKey, CustomAlgorithmRegistration.AlgorithmName);

            byte[] plaintext = new byte[128];
            new Random(123).NextBytes(plaintext);

            int cipherLen = dek.GetEncryptByteCount(plaintext.Length);
            Assert.IsTrue(cipherLen > plaintext.Length);
            byte[] cipher = new byte[cipherLen];

            int written = dek.EncryptData(plaintext, 0, plaintext.Length, cipher, 0);
            Assert.AreEqual(cipherLen, written);

            int plainMax = dek.GetDecryptByteCount(cipher.Length);
            Assert.IsTrue(plainMax >= plaintext.Length);
            byte[] plainOut = new byte[plainMax];

            int decWritten = dek.DecryptData(cipher, 0, cipher.Length, plainOut, 0);
            Assert.AreEqual(plaintext.Length, decWritten);
            CollectionAssert.AreEqual(plaintext, plainOut.AsSpan(0, decWritten).ToArray());
        }
    }
}
#endif
