namespace HuaweiMobileServices.AppMessaging;

internal class AGConnectAppMessagingOnDisplayListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public AGConnectAppMessagingOnDisplayListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject appMessage; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <onMessageDisplay>b__0() { }

	}

	private Action<AppMessage> mListener; //Field offset: 0x20

	public AGConnectAppMessagingOnDisplayListenerWrapper(Action<AppMessage> listener) { }

	public void onMessageDisplay(AndroidJavaObject appMessage) { }

}
