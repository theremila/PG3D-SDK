namespace Firebase.Messaging;

internal sealed class FirebaseMessagingInternal
{
	public class Listener : IDisposable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public IntPtr message; //Field offset: 0x10
			public bool tookOwnership; //Field offset: 0x18

			public <>c__DisplayClass13_0() { }

			internal bool <MessageReceivedDelegateMethod>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public string token; //Field offset: 0x10

			public <>c__DisplayClass14_0() { }

			internal void <TokenReceivedDelegateMethod>b__0() { }

		}

		public sealed class MessageReceivedDelegate : MulticastDelegate
		{

			public MessageReceivedDelegate(object object, IntPtr method) { }

			public override bool Invoke(IntPtr message) { }

		}

		public sealed class TokenReceivedDelegate : MulticastDelegate
		{

			public TokenReceivedDelegate(object object, IntPtr method) { }

			public override void Invoke(string token) { }

		}

		private static Listener listener; //Field offset: 0x0
		private MessageReceivedDelegate messageReceivedDelegate; //Field offset: 0x10
		private TokenReceivedDelegate tokenReceivedDelegate; //Field offset: 0x18
		private FirebaseApp app; //Field offset: 0x20

		private Listener() { }

		internal static Listener Create() { }

		internal static void Destroy() { }

		public override void Dispose() { }

		protected virtual void Finalize() { }

		[MonoPInvokeCallback(typeof(MessageReceivedDelegate))]
		private static bool MessageReceivedDelegateMethod(IntPtr message) { }

		[MonoPInvokeCallback(typeof(TokenReceivedDelegate))]
		private static void TokenReceivedDelegateMethod(string token) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static EventHandler<MessageReceivedEventArgs> MessageReceivedInternal; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static EventHandler<TokenReceivedEventArgs> TokenReceivedInternal; //Field offset: 0x8
	private static Listener listener; //Field offset: 0x10

	public static event EventHandler<MessageReceivedEventArgs> MessageReceived
	{
		 add { } //Length: 516
		 remove { } //Length: 516
	}

	internal static event EventHandler<MessageReceivedEventArgs> MessageReceivedInternal
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	public static event EventHandler<TokenReceivedEventArgs> TokenReceived
	{
		 add { } //Length: 532
		 remove { } //Length: 532
	}

	internal static event EventHandler<TokenReceivedEventArgs> TokenReceivedInternal
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	private static FirebaseMessagingInternal() { }

	public static void add_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	[CompilerGenerated]
	internal static void add_MessageReceivedInternal(EventHandler<MessageReceivedEventArgs> value) { }

	public static void add_TokenReceived(EventHandler<TokenReceivedEventArgs> value) { }

	[CompilerGenerated]
	internal static void add_TokenReceivedInternal(EventHandler<TokenReceivedEventArgs> value) { }

	internal static void CreateOrDestroyListener() { }

	public static Task<String> GetTokenAsync() { }

	public static void remove_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	[CompilerGenerated]
	internal static void remove_MessageReceivedInternal(EventHandler<MessageReceivedEventArgs> value) { }

	public static void remove_TokenReceived(EventHandler<TokenReceivedEventArgs> value) { }

	[CompilerGenerated]
	internal static void remove_TokenReceivedInternal(EventHandler<TokenReceivedEventArgs> value) { }

	private static void SendPendingEvents() { }

	private static void SetListenerCallbacks(MessageReceivedDelegate messageCallback, TokenReceivedDelegate tokenCallback) { }

	private static void SetListenerCallbacksEnabled(bool message_callback_enabled, bool token_callback_enabled) { }

}
