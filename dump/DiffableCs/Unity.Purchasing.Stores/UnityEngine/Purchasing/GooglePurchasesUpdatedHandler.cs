namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePurchasesUpdatedHandler : IGooglePurchasesUpdatedHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IGoogleBillingResult billingResult; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <HandleExistingPurchasesErrorCase>b__0(IGooglePurchase purchase) { }

	}

	[CompilerGenerated]
	private struct <HandleNoPurchasesErrorCase>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IGoogleBillingResult billingResult; //Field offset: 0x28
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x30
		[Nullable(0)]
		private IGooglePurchaseCallback <>7__wrap1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Product> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandlePurchasedProduct>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IGooglePurchase googlePurchase; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleUserCancelledPurchaseFailure>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IGoogleBillingResult billingResult; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private TaskAwaiter<List`1<IGooglePurchase>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseAlreadyOwned>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IGooglePurchase googlePurchase; //Field offset: 0x30
		[Nullable(0)]
		private IGooglePurchaseCallback <>7__wrap1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Product> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseCancelled>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IGoogleBillingResult billingResult; //Field offset: 0x30
		[Nullable(0)]
		private IGooglePurchaseCallback <>7__wrap1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Product> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseCancelled>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IGooglePurchase googlePurchase; //Field offset: 0x30
		[Nullable(0)]
		private IGooglePurchaseCallback <>7__wrap1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Product> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseFailedForUnknownReason>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IGooglePurchase googlePurchase; //Field offset: 0x30
		[Nullable(0)]
		public string debugMessage; //Field offset: 0x38
		[Nullable(0)]
		private IGooglePurchaseCallback <>7__wrap1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Product> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseOk>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IGooglePurchase googlePurchase; //Field offset: 0x28
		[Nullable(0)]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private IGooglePurchaseCallback <>7__wrap1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Product> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IGoogleLastKnownProductService m_LastKnownProductService; //Field offset: 0x10
	private readonly IGooglePurchaseStateEnumProvider m_GooglePurchaseStateEnumProvider; //Field offset: 0x18
	private readonly IGoogleQueryPurchasesUseCase m_GoogleQueryPurchasesUseCase; //Field offset: 0x20
	private readonly IGooglePurchaseCallback m_GooglePurchaseCallback; //Field offset: 0x28
	[Nullable(2)]
	private IProductCache m_ProductCache; //Field offset: 0x30

	[Preserve]
	internal GooglePurchasesUpdatedHandler(IGoogleLastKnownProductService googleLastKnownProductService, IGooglePurchaseCallback googlePurchaseCallback, IGooglePurchaseStateEnumProvider googlePurchaseStateEnumProvider, IGoogleQueryPurchasesUseCase googleQueryPurchasesUseCase) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <HandleUserCancelledPurchaseFailure>b__13_0(IGooglePurchase purchase) { }

	private void ApplyOnPurchases(List<IGooglePurchase> purchases, Action<IGooglePurchase> action) { }

	private void HandleErrorCases(IGoogleBillingResult billingResult, List<IGooglePurchase> purchases) { }

	private void HandleExistingPurchasesErrorCase(List<IGooglePurchase> purchases, IGoogleBillingResult billingResult) { }

	[AsyncStateMachine(typeof(<HandleNoPurchasesErrorCase>d__11))]
	private void HandleNoPurchasesErrorCase(IGoogleBillingResult billingResult) { }

	[AsyncStateMachine(typeof(<HandlePurchasedProduct>d__16))]
	private Task HandlePurchasedProduct(IGooglePurchase googlePurchase) { }

	private void HandleResultOkCases(IGoogleBillingResult result, List<IGooglePurchase> purchases) { }

	public override void HandleUpdatedPurchases(IGoogleBillingResult result, List<IGooglePurchase> purchases) { }

	[AsyncStateMachine(typeof(<HandleUserCancelledPurchaseFailure>d__12))]
	private void HandleUserCancelledPurchaseFailure(IGoogleBillingResult billingResult) { }

	private void HandleUserCancelledPurchaseFailure(IGoogleBillingResult billingResult, List<IGooglePurchase> googlePurchases) { }

	private bool IsDeferredSubscriptionChange(IGooglePurchase googlePurchase) { }

	private bool IsLastReplacementModeDeferred() { }

	[AsyncStateMachine(typeof(<OnPurchaseAlreadyOwned>d__21))]
	private void OnPurchaseAlreadyOwned(IGooglePurchase googlePurchase) { }

	[AsyncStateMachine(typeof(<OnPurchaseCancelled>d__19))]
	private void OnPurchaseCancelled(IGoogleBillingResult billingResult) { }

	[AsyncStateMachine(typeof(<OnPurchaseCancelled>d__20))]
	private void OnPurchaseCancelled(IGooglePurchase googlePurchase) { }

	[AsyncStateMachine(typeof(<OnPurchaseFailedForUnknownReason>d__22))]
	private void OnPurchaseFailedForUnknownReason(IGooglePurchase googlePurchase, string debugMessage) { }

	[AsyncStateMachine(typeof(<OnPurchaseOk>d__15))]
	private void OnPurchaseOk(IGooglePurchase googlePurchase) { }

	private Task<Product> ResolveOrUnknown(string id) { }

	[NullableContext(2)]
	public override void SetProductCache(IProductCache productCache) { }

	public void SubscribeToPurchasesUpdatedEvent(IGooglePurchasesUpdatedListener purchasesUpdatedListener) { }

}
