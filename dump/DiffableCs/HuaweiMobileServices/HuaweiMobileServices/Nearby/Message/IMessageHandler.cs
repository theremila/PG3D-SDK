namespace HuaweiMobileServices.Nearby.Message;

public interface IMessageHandler
{

	public void OnBleSignalChanged(Message message, BleSignal bleSignal) { }

	public void OnDistanceChanged(Message message, BleSignal bleSignal) { }

	public void OnFound(Message message) { }

	public void OnLost(Message message) { }

}
