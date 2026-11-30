namespace Xsolla.Core;

internal static class OrderStatusService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public Action<OrderStatus> onSuccess; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal void <GetOrderStatus>b__0(OrderStatus status) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public int orderId; //Field offset: 0x18
		public Action<OrderStatus> onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass1_0() { }

		internal void <PerformWebRequest>b__0(Error error) { }

		internal void <PerformWebRequest>b__1() { }

	}


	public static void GetOrderStatus(int orderId, Action<OrderStatus> onSuccess, Action<Error> onError) { }

	private static void PerformWebRequest(int orderId, Action<OrderStatus> onSuccess, Action<Error> onError) { }

}
