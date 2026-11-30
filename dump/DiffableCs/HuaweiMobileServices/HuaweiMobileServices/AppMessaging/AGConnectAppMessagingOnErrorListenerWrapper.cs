namespace HuaweiMobileServices.AppMessaging;

internal class AGConnectAppMessagingOnErrorListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public AGConnectAppMessagingOnErrorListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject appMessage; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <onMessageError>b__0() { }

	}

	private Action<AppMessage> mListener; //Field offset: 0x20

	public AGConnectAppMessagingOnErrorListenerWrapper(Action<AppMessage> listener) { }

	public void onMessageError(AndroidJavaObject appMessage) { }

}
