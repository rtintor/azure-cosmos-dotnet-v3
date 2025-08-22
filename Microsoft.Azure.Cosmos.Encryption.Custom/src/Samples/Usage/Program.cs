//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Cosmos.Encryption.Custom.Samples.Usage
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Azure.Cosmos;

    /// <summary>
    /// Minimal end-to-end example showing how to register a custom algorithm and use EncryptionOptions per request.
    /// This sample is illustrative only; it doesn't create a real Encryptor or connect to a live account.
    /// </summary>
    internal static class Program
    {
#if NET6_0_OR_GREATER
#pragma warning disable VSTHRD200 // Async suffix for awaitable methods - entry point Main is allowed
    public static async Task Main(string[] args)
        {
            _ = args;
#pragma warning restore VSTHRD200
#else
        public static void Main(string[] args)
        {
            _ = args;
#pragma warning disable VSTHRD002 // Synchronously waiting on tasks causes deadlocks - sample program only
            Program.RunAsync().GetAwaiter().GetResult();
#pragma warning restore VSTHRD002
            return;
        }

        public static async Task RunAsync()
        {
#endif

            // Register the custom algorithm (AesGcmDek on .NET 8+).
            CustomAlgorithmRegistration.Register();

            Console.WriteLine("Registered custom algorithm: {0}", CustomAlgorithmRegistration.AlgorithmName);

            // Pseudo-code sketch (replace with real client, encryptor, and container):
            Console.WriteLine("Use EncryptionOptions with Encryption.Custom like this:\n");
            Console.WriteLine("var encryptor = /* build CosmosEncryptor with a DEK provider */;");
            Console.WriteLine("Container enc = container.WithEncryptor(encryptor);");
            Console.WriteLine("var opts = new EncryptionOptions { DataEncryptionKeyId = \"my-dek-id\", EncryptionAlgorithm = CustomAlgorithmRegistration.AlgorithmName, PathsToEncrypt = new [] { \"/sensitive\" } };\n");
            Console.WriteLine("await enc.CreateItemAsync(myItem, new PartitionKey(myItem.pk), new ItemRequestOptions { EncryptionOptions = opts });");

            await Task.CompletedTask;
        }
    }
}
