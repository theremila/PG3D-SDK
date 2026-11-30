namespace HuaweiMobileServices.AppMessaging;

internal class AGConnectAppMessagingCallbackWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public AGConnectAppMessagingCallbackWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject appMessage; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <onMessageClick>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public AGConnectAppMessagingCallbackWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject appMessage; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <onMessageDisplay>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public AGConnectAppMessagingCallbackWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject appMessage; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <onMessageError>b__0() { }

	}

	private Action<AppMessage> mOnMessageClick; //Field offset: 0x20
	private Action<AppMessage> mOnMessageDisplay; //Field offset: 0x28
	private Action<AppMessage> monMessageError; //Field offset: 0x30

	public AGConnectAppMessagingCallbackWrapper(Action<AppMessage> onMessageClick, Action<AppMessage> OnMessageDisplay, Action<AppMessage> OnMessageError) { }

	public void onMessageClick(AndroidJavaObject appMessage) { }

	public void onMessageDisplay(AndroidJavaObject appMessage) { }

	public void onMessageError(AndroidJavaObject appMessage) { }

}
