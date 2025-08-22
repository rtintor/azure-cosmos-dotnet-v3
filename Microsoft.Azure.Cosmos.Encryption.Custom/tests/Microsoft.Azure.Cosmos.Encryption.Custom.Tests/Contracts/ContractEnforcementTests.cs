namespace Microsoft.Azure.Cosmos.Encryption.Tests.Contracts
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestCategory("Windows")]
    [TestCategory("UpdateContract")]
    [TestClass]
    public class ContractEnforcementTests
    {
        [TestMethod]
        public void ContractChanges()
        {
            string baseline;
#if NET8_0_OR_GREATER
            baseline = "DotNetSDKEncryptionCustomAPI.net8.0.json";
#else
            baseline = "DotNetSDKEncryptionCustomAPI.json";
#endif
            Cosmos.Tests.Contracts.ContractEnforcement.ValidateContractContainBreakingChanges(
                dllName: "Microsoft.Azure.Cosmos.Encryption.Custom",
                baselinePath: baseline,
                breakingChangesPath: "DotNetSDKEncryptionCustomAPIChanges.json");
        }
    }
}
