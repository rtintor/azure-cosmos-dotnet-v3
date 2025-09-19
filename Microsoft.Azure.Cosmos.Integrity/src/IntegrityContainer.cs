//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Cosmos.Integrity
{
    using System;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Container wrapper that signs items on write and verifies on read, using DPP SDK.
    /// This is a functional stub; DPP calls are TODO and the behavior is opt-in via IntegrityOptions.
    /// </summary>
    internal sealed class IntegrityContainer : Container
    {
        private readonly Container inner;
        private readonly IntegrityCosmosClient client;

        public IntegrityContainer(Container inner, IntegrityCosmosClient client)
        {
            this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            this.ResponseFactory = client.ResponseFactory;
            this.CosmosSerializer = client.ClientOptions.Serializer;
        }

        public CosmosSerializer CosmosSerializer { get; }
        public CosmosResponseFactory ResponseFactory { get; }
        public override string Id => this.inner.Id;
        public override Database Database => this.inner.Database;
        public override Conflicts Conflicts => this.inner.Conflicts;
        public override Scripts.Scripts Scripts => this.inner.Scripts;

        public override async Task<ItemResponse<T>> CreateItemAsync<T>(
            T item,
            PartitionKey? partitionKey = null,
            ItemRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (partitionKey == null) throw new NotSupportedException("partitionKey cannot be null for IntegrityContainer operations.");

            using Stream stream = this.CosmosSerializer.ToStream(item);
            ResponseMessage response = await this.CreateItemStreamAsync(stream, partitionKey.Value, requestOptions, cancellationToken);
            return this.ResponseFactory.CreateItemResponse<T>(response);
        }

        public override async Task<ResponseMessage> CreateItemStreamAsync(
            Stream streamPayload,
            PartitionKey partitionKey,
            ItemRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            if (streamPayload == null) throw new ArgumentNullException(nameof(streamPayload));

            // TODO: serialize to JObject, compute DPP integrity metadata, attach to document under Options.MetadataPropertyName
            // Optionally bind AAD: id + pk + containerRid; use client.Options.BoundaryContainer to protect

            return await this.inner.CreateItemStreamAsync(streamPayload, partitionKey, requestOptions, cancellationToken);
        }

        public override async Task<ItemResponse<T>> ReadItemAsync<T>(
            string id,
            PartitionKey partitionKey,
            ItemRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            ResponseMessage response = await this.ReadItemStreamAsync(id, partitionKey, requestOptions, cancellationToken);
            return this.ResponseFactory.CreateItemResponse<T>(response);
        }

        public override async Task<ResponseMessage> ReadItemStreamAsync(
            string id,
            PartitionKey partitionKey,
            ItemRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            ResponseMessage response = await this.inner.ReadItemStreamAsync(id, partitionKey, requestOptions, cancellationToken);

            // TODO: verify integrity metadata from Options.MetadataPropertyName; throw or tag based on Options.ThrowOnVerificationFailure

            return response;
        }

        public override async Task<ItemResponse<T>> ReplaceItemAsync<T>(
            T item,
            string id,
            PartitionKey? partitionKey = null,
            ItemRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (partitionKey == null) throw new NotSupportedException("partitionKey cannot be null for IntegrityContainer operations.");

            using Stream stream = this.CosmosSerializer.ToStream(item);
            ResponseMessage response = await this.ReplaceItemStreamAsync(stream, id, partitionKey.Value, requestOptions, cancellationToken);
            return this.ResponseFactory.CreateItemResponse<T>(response);
        }

        public override Task<ResponseMessage> ReplaceItemStreamAsync(
            Stream streamPayload,
            string id,
            PartitionKey partitionKey,
            ItemRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            // TODO: recompute integrity and attach
            return this.inner.ReplaceItemStreamAsync(streamPayload, id, partitionKey, requestOptions, cancellationToken);
        }

        public override async Task<ItemResponse<T>> UpsertItemAsync<T>(
            T item,
            PartitionKey? partitionKey = null,
            ItemRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (partitionKey == null) throw new NotSupportedException("partitionKey cannot be null for IntegrityContainer operations.");

            using Stream stream = this.CosmosSerializer.ToStream(item);
            ResponseMessage response = await this.UpsertItemStreamAsync(stream, partitionKey.Value, requestOptions, cancellationToken);
            return this.ResponseFactory.CreateItemResponse<T>(response);
        }

        public override Task<ResponseMessage> UpsertItemStreamAsync(
            Stream streamPayload,
            PartitionKey partitionKey,
            ItemRequestOptions requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            // TODO: compute integrity and attach
            return this.inner.UpsertItemStreamAsync(streamPayload, partitionKey, requestOptions, cancellationToken);
        }

        // Pass-through for operations we don't intercept initially
        public override Task<ContainerResponse> ReadContainerAsync(ContainerRequestOptions requestOptions = null, CancellationToken cancellationToken = default) => this.inner.ReadContainerAsync(requestOptions, cancellationToken);
        public override Task<ResponseMessage> ReadContainerStreamAsync(ContainerRequestOptions requestOptions = null, CancellationToken cancellationToken = default) => this.inner.ReadContainerStreamAsync(requestOptions, cancellationToken);
        public override Task<ContainerResponse> ReplaceContainerAsync(ContainerProperties containerProperties, ContainerRequestOptions requestOptions = null, CancellationToken cancellationToken = default) => this.inner.ReplaceContainerAsync(containerProperties, requestOptions, cancellationToken);
        public override Task<ResponseMessage> ReplaceContainerStreamAsync(ContainerProperties containerProperties, ContainerRequestOptions requestOptions = null, CancellationToken cancellationToken = default) => this.inner.ReplaceContainerStreamAsync(containerProperties, requestOptions, cancellationToken);
        public override Task<ContainerResponse> DeleteContainerAsync(ContainerRequestOptions requestOptions = null, CancellationToken cancellationToken = default) => this.inner.DeleteContainerAsync(requestOptions, cancellationToken);
        public override Task<ResponseMessage> DeleteContainerStreamAsync(ContainerRequestOptions requestOptions = null, CancellationToken cancellationToken = default) => this.inner.DeleteContainerStreamAsync(requestOptions, cancellationToken);
        public override FeedIterator<T> GetItemQueryIterator<T>(QueryDefinition queryDefinition, string continuationToken = null, QueryRequestOptions requestOptions = null) => this.inner.GetItemQueryIterator<T>(queryDefinition, continuationToken, requestOptions);
        public override FeedIterator<T> GetItemQueryIterator<T>(string queryText = null, string continuationToken = null, QueryRequestOptions requestOptions = null) => this.inner.GetItemQueryIterator<T>(queryText, continuationToken, requestOptions);
        public override FeedIterator GetItemQueryStreamIterator(QueryDefinition queryDefinition, string continuationToken = null, QueryRequestOptions requestOptions = null) => this.inner.GetItemQueryStreamIterator(queryDefinition, continuationToken, requestOptions);
        public override FeedIterator GetItemQueryStreamIterator(string queryText = null, string continuationToken = null, QueryRequestOptions requestOptions = null) => this.inner.GetItemQueryStreamIterator(queryText, continuationToken, requestOptions);
        public override TransactionalBatch CreateTransactionalBatch(PartitionKey partitionKey) => this.inner.CreateTransactionalBatch(partitionKey);
        public override Task<ThroughputResponse> ReadThroughputAsync(RequestOptions requestOptions, CancellationToken cancellationToken = default) => this.inner.ReadThroughputAsync(requestOptions, cancellationToken);
        public override Task<int?> ReadThroughputAsync(CancellationToken cancellationToken = default) => this.inner.ReadThroughputAsync(cancellationToken);
        public override Task<ThroughputResponse> ReplaceThroughputAsync(int throughput, RequestOptions requestOptions = null, CancellationToken cancellationToken = default) => this.inner.ReplaceThroughputAsync(throughput, requestOptions, cancellationToken);
        public override Task<ThroughputResponse> ReplaceThroughputAsync(ThroughputProperties throughputProperties, RequestOptions requestOptions = null, CancellationToken cancellationToken = default) => this.inner.ReplaceThroughputAsync(throughputProperties, requestOptions, cancellationToken);
        public override Task<IReadOnlyList<FeedRange>> GetFeedRangesAsync(CancellationToken cancellationToken = default) => this.inner.GetFeedRangesAsync(cancellationToken);
        public override ChangeFeedEstimator GetChangeFeedEstimator(string processorName, Container leaseContainer) => this.inner.GetChangeFeedEstimator(processorName, leaseContainer);
        public override FeedIterator GetChangeFeedStreamIterator(ChangeFeedStartFrom changeFeedStartFrom, ChangeFeedMode changeFeedMode, ChangeFeedRequestOptions changeFeedRequestOptions = null) => this.inner.GetChangeFeedStreamIterator(changeFeedStartFrom, changeFeedMode, changeFeedRequestOptions);
        public override FeedIterator<T> GetChangeFeedIterator<T>(ChangeFeedStartFrom changeFeedStartFrom, ChangeFeedMode changeFeedMode, ChangeFeedRequestOptions changeFeedRequestOptions = null) => this.inner.GetChangeFeedIterator<T>(changeFeedStartFrom, changeFeedMode, changeFeedRequestOptions);
    }
}
