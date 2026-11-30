namespace ExitGames.Client.Photon.Chat;

public interface IChatClientListener
{

	public void DebugReturn(DebugLevel level, string message) { }

	public void OnChatStateChange(ChatState state) { }

	public void OnConnected() { }

	public void OnDisconnected() { }

	public void OnGetMessages(string channelName, String[] senders, Object[] messages) { }

	public void OnPrivateMessage(string sender, object message, string channelName) { }

	public void OnStatusUpdate(string user, int status, bool gotMessage, object message) { }

	public void OnSubscribed(String[] channels, Boolean[] results) { }

	public void OnUnsubscribed(String[] channels) { }

}
