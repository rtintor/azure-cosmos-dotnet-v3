//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Cosmos.Integrity
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// CosmosClient wrapper that adds integrity protections.
    /// </summary>
    internal sealed class IntegrityCosmosClient : CosmosClient
    {
        private readonly CosmosClient inner;

        public IntegrityCosmosClient(CosmosClient inner, IntegrityOptions options)
        {
            this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
            this.Options = options ?? throw new ArgumentNullException(nameof(options));
        }

        public IntegrityOptions Options { get; }

        public override CosmosClientOptions ClientOptions => this.inner.ClientOptions;
        public override CosmosResponseFactory ResponseFactory => this.inner.ResponseFactory;
        public override Uri Endpoint => this.inner.Endpoint;

        public override Database GetDatabase(string id)
        {
            return this.inner.GetDatabase(id);
        }

        public override Container GetContainer(string databaseId, string containerId)
        {
            return new IntegrityContainer(this.inner.GetContainer(databaseId, containerId), this);
        }

        public override Task<AccountProperties> ReadAccountAsync()
        {
            return this.inner.ReadAccountAsync();
        }

        protected override void Dispose(bool disposing)
        {
            this.inner.Dispose();
        }
    }
}
