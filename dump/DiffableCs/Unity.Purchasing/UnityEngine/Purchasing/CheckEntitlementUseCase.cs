namespace UnityEngine.Purchasing;

internal class CheckEntitlementUseCase : ICheckEntitlementUseCase, IStoreCheckEntitlementCallback
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public ProductDefinition productDefinition; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <GetMatchingRequest>b__0(CheckEntitlementRequest request) { }

	}

	private readonly IStore m_Store; //Field offset: 0x10
	private readonly List<CheckEntitlementRequest> m_OngoingRequests; //Field offset: 0x18

	[Preserve]
	internal CheckEntitlementUseCase(IStore storeResponsible) { }

	private CheckEntitlementRequest GetMatchingRequest(ProductDefinition productDefinition) { }

	public override void OnCheckEntitlement(ProductDefinition productDefinition, EntitlementStatus status, string message = null) { }

	private static int Priority(EntitlementStatus status) { }

}
