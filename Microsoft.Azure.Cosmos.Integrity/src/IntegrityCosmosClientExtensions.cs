//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Cosmos.Integrity
{
    using System;

    /// <summary>
    /// Extension methods for <see cref="CosmosClient"/> to support per-item integrity protection via DPP SDK.
    /// </summary>
    public static class IntegrityCosmosClientExtensions
    {
        /// <summary>
        /// Provides an instance of CosmosClient with support for performing operations involving integrity protection.
        /// </summary>
        /// <param name="cosmosClient">CosmosClient instance on which integrity support is needed.</param>
        /// <param name="options">Integrity options including DPP configuration and behavior.</param>
        /// <returns>CosmosClient instance with support for integrity protection.</returns>
        public static CosmosClient WithIntegrity(
            this CosmosClient cosmosClient,
            IntegrityOptions options)
        {
            if (cosmosClient == null)
            {
                throw new ArgumentNullException(nameof(cosmosClient));
            }

            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            return new IntegrityCosmosClient(cosmosClient, options);
        }
    }
}
