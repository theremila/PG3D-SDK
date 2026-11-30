namespace HuaweiMobileServices.Nearby.Message;

public class MessageEngine : JavaObjectWrapper
{

	public MessageEngine(AndroidJavaObject javaObject) { }

	public ITask<Void> Get(MessageHandler handler) { }

	public ITask<Void> Get(MessageHandler handler, GetOption option) { }

	public void HandleIntent(AndroidIntent intent, MessageHandler handler) { }

	public ITask<Void> Put(Message message) { }

	public ITask<Void> Put(Message message, PutOption option) { }

	public ITask<Void> RegisterStatusCallback(StatusCallback statusCallback) { }

	public ITask<Void> UnGet(MessageHandler handler) { }

	public ITask<Void> UnPut(Message message) { }

	public ITask<Void> UnRegisterStatusCallback(StatusCallback statusCallback) { }

}
