namespace Xsolla.Core;

public static class OrderTrackingService
{
	private static readonly Dictionary<Int32, OrderTracker> Trackers; //Field offset: 0x0

	private static OrderTrackingService() { }

	public static void AddOrderForTracking(int orderId, bool isUserInvolvedToPayment, Action onSuccess, Action<Error> onError) { }

	private static OrderTracker CreateTracker(int orderId, bool isUserInvolvedToPayment, Action onSuccess, Action<Error> onError) { }

	public static void RemoveOrderFromTracking(int orderId) { }

	public static void ReplaceTracker(OrderTracker oldTracker, OrderTracker newTracker) { }

	private static void StartTracker(OrderTracker tracker) { }

}
