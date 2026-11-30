namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePlayStoreFetchPurchasesService : IGooglePlayStoreFetchPurchasesService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IGooglePurchase, Boolean> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <PurchaseIsPending>b__12_0(IGooglePurchase purchase) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public GooglePlayStoreFetchPurchasesService <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public List<IGooglePurchase> deferredPurchases; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <OnPurchasesFetched>b__0() { }

		[NullableContext(0)]
		internal Task<Order> <OnPurchasesFetched>b__1(IGooglePurchase purchase) { }

	}

	[CompilerGenerated]
	private struct <OnPurchasesFetched>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePlayStoreFetchPurchasesService <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IGooglePurchase> purchases; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass10_0 <>8__1; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<Order[]> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x10
	private readonly IGooglePurchaseConverter m_PurchaseConverter; //Field offset: 0x18
	[Nullable(2)]
	private IProductCache m_ProductCache; //Field offset: 0x20
	[Nullable(2)]
	private IStorePurchaseFetchCallback m_FetchCallback; //Field offset: 0x28
	private IUtil m_Util; //Field offset: 0x30

	[Preserve]
	internal GooglePlayStoreFetchPurchasesService(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService transactionService, IGooglePurchaseConverter purchaseConverter, IUtil util) { }

	public override void FetchPurchases() { }

	[AsyncStateMachine(typeof(<OnPurchasesFetched>d__10))]
	private void OnPurchasesFetched(List<IGooglePurchase> purchases) { }

	private static Func<IGooglePurchase, Boolean> PurchaseIsPending() { }

	[NullableContext(2)]
	private void PurchaseRetrievalFailedForUnknownReasons(string message = null) { }

	public override void SetProductCache(IProductCache productCache) { }

	public override void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchCallback) { }

	private void UpdateDeferredProduct(IGooglePurchase deferredPurchase, string sku) { }

	private void UpdateDeferredProductsByPurchase(IGooglePurchase deferredPurchase) { }

	private void UpdateDeferredProductsByPurchases(List<IGooglePurchase> deferredPurchases) { }

}
