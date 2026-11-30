namespace HuaweiMobileServices.Push;

public interface IPushListener
{

	public void OnMessageDelivered(string msgId, Exception exception) { }

	public void OnMessageReceived(RemoteMessage remoteMessage) { }

	public void OnMessageSent(string msgId) { }

	public void OnNewToken(string token) { }

	public void OnNewToken(string token, Bundle bundle) { }

	public void OnSendError(string msgId, Exception exception) { }

	public void OnTokenError(Exception e) { }

	public void OnTokenError(Exception exception, Bundle bundle) { }

}
