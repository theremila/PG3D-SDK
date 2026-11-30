namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal class UnresolvedOrders
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Guid orderId; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		[NullableContext(0)]
		internal bool <GetFirstOrDefaultOrderForId>b__0(UnresolvedOrder o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Guid orderId; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal bool <RemoveOrder>b__0(UnresolvedOrder o) { }

	}

	private readonly int m_RetryMax; //Field offset: 0x10
	private List<UnresolvedOrder> m_UnresolvedOrders; //Field offset: 0x18

	internal bool HasOrders
	{
		internal get { } //Length: 67
	}

	internal UnresolvedOrders(int retryMax) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetValidOrders>b__7_0(UnresolvedOrder order) { }

	internal void AddOrder(OrderData orderData) { }

	internal bool CheckShouldFinalizeAndIncrementRetryCount(Guid orderId) { }

	internal bool get_HasOrders() { }

	[NullableContext(2)]
	private UnresolvedOrder GetFirstOrDefaultOrderForId(Guid orderId) { }

	internal List<UnresolvedOrder> GetValidOrders() { }

	internal void MarkOrderCannotBeCancelled(Guid orderId) { }

	internal void RemoveOrder(Guid orderId) { }

}
