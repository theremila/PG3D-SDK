namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePurchaseConverter : IGooglePurchaseConverter
{
	[CompilerGenerated]
	private struct <CreateCartFromPurchase>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ICart> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IProductCache productCache; //Field offset: 0x20
		[Nullable(0)]
		public IGooglePurchase purchase; //Field offset: 0x28
		[Nullable(0)]
		public GooglePurchaseConverter <>4__this; //Field offset: 0x30
		[Nullable(0)]
		private Product <product>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<ResolvedUSku> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateOrderFromPurchase>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Order> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePurchaseConverter <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IGooglePurchase purchase; //Field offset: 0x28
		[Nullable(0)]
		public IProductCache productCache; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<ICart> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[Preserve]
	internal GooglePurchaseConverter(IProductDetailsConverter productDetailsConverter) { }

	[AsyncStateMachine(typeof(<CreateCartFromPurchase>d__3))]
	public override Task<ICart> CreateCartFromPurchase(IGooglePurchase purchase, IProductCache productCache) { }

	[AsyncStateMachine(typeof(<CreateOrderFromPurchase>d__1))]
	public override Task<Order> CreateOrderFromPurchase(IGooglePurchase purchase, IProductCache productCache) { }

	private Product DefaultProduct(IGooglePurchase purchase, string uSku, ProductType type) { }

	private static ProductType GetProductType(ICart cart) { }

}
