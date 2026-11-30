namespace HuaweiMobileServices.Push;

internal class PushListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public PushListenerWrapper <>4__this; //Field offset: 0x10
		public string token; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <onNewToken>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public PushListenerWrapper <>4__this; //Field offset: 0x10
		public string token; //Field offset: 0x18
		public Bundle bundle; //Field offset: 0x20

		public <>c__DisplayClass3_0() { }

		internal void <onNewToken>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public PushListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject e; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <onTokenError>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public PushListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject remoteMessage; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <onMessageReceived>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public PushListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject exception; //Field offset: 0x18
		public Bundle bundle; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <onTokenError>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public PushListenerWrapper <>4__this; //Field offset: 0x10
		public string msgId; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <onMessageSent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public PushListenerWrapper <>4__this; //Field offset: 0x10
		public string msgId; //Field offset: 0x18
		public AndroidJavaObject exception; //Field offset: 0x20

		public <>c__DisplayClass8_0() { }

		internal void <onMessageDelivered>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public PushListenerWrapper <>4__this; //Field offset: 0x10
		public string msgId; //Field offset: 0x18
		public AndroidJavaObject exception; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		internal void <onSendError>b__0() { }

	}

	private readonly IPushListener mListener; //Field offset: 0x20

	public PushListenerWrapper(IPushListener listener) { }

	public void onMessageDelivered(string msgId, AndroidJavaObject exception) { }

	public void onMessageReceived(AndroidJavaObject remoteMessage) { }

	public void onMessageSent(string msgId) { }

	public void onNewToken(string token) { }

	public void onNewToken(string token, Bundle bundle) { }

	public void onSendError(string msgId, AndroidJavaObject exception) { }

	public void onTokenError(AndroidJavaObject e) { }

	public void onTokenError(AndroidJavaObject exception, Bundle bundle) { }

}
