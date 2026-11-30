namespace Xsolla.Core;

public class OrderTrackingData
{
	public readonly int orderId; //Field offset: 0x10
	public readonly Action successCallback; //Field offset: 0x18
	public readonly Action<Error> errorCallback; //Field offset: 0x20

	public OrderTrackingData(int orderId, Action successCallback, Action<Error> errorCallback) { }

}
