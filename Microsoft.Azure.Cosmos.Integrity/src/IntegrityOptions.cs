//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Cosmos.Integrity
{
    using System.Collections.Generic;

    /// <summary>
    /// Options for configuring DPP-based integrity.
    /// This intentionally does not take a hard dependency on DPP SDK packages yet.
    /// </summary>
    public sealed class IntegrityOptions
    {
        /// <summary>
        /// The JSON property used to store integrity metadata/signature.
        /// </summary>
        public string MetadataPropertyName { get; set; } = "_dppIntegrity";

        /// <summary>
        /// Whether to throw on verification failure (true) or pass-through with an annotation header on the response (false).
        /// </summary>
        public bool ThrowOnVerificationFailure { get; set; } = true;

        /// <summary>
        /// Optional paths to include in the signature. Use "*" to include entire document by default.
        /// </summary>
        public IList<string> IncludedPaths { get; set; } = new List<string> { "*" };

        /// <summary>
        /// Optional paths to exclude from the signature. Default excludes server-managed props.
        /// </summary>
        public IList<string> ExcludedPaths { get; set; } = new List<string> { "_etag", "_ts" };

        /// <summary>
        /// Optional strategy for migration: allow unsigned documents to read without error.
        /// </summary>
        public bool AllowUnsignedReads { get; set; } = false;

        // TODO: plumb DPP SDK types here when packages are referenced, e.g.
        // public IProtectionBoundaryContainer BoundaryContainer { get; set; }
        // public Func<ItemContext, IDataContext> BuildDataContext { get; set; }
    }
}
