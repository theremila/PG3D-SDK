namespace HuaweiMobileServices.AppMessaging;

internal class AGConnectAppMessagingOnClickListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public AGConnectAppMessagingOnClickListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject appMessage; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <onMessageClick>b__0() { }

	}

	private Action<AppMessage> mListener; //Field offset: 0x20

	public AGConnectAppMessagingOnClickListenerWrapper(Action<AppMessage> listener) { }

	public void onMessageClick(AndroidJavaObject appMessage) { }

}
