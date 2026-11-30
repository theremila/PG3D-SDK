namespace Firebase.Messaging;

public static class FirebaseMessaging
{

	public static event EventHandler<MessageReceivedEventArgs> MessageReceived
	{
		 add { } //Length: 73
		 remove { } //Length: 73
	}

	public static event EventHandler<TokenReceivedEventArgs> TokenReceived
	{
		 add { } //Length: 73
		 remove { } //Length: 73
	}

	public static void add_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	public static void add_TokenReceived(EventHandler<TokenReceivedEventArgs> value) { }

	public static Task<String> GetTokenAsync() { }

	public static void remove_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	public static void remove_TokenReceived(EventHandler<TokenReceivedEventArgs> value) { }

}
