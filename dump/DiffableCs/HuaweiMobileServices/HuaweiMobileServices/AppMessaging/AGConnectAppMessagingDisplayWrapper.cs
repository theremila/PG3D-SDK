namespace HuaweiMobileServices.AppMessaging;

internal class AGConnectAppMessagingDisplayWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public AGConnectAppMessagingDisplayWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject appMessage; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <displayMessage>b__0() { }

	}

	private Action<AppMessage> mListener; //Field offset: 0x20

	public AGConnectAppMessagingDisplayWrapper(Action<AppMessage> listener) { }

	public void displayMessage(AndroidJavaObject appMessage, AGConnectAppMessagingCallbackWrapper callback) { }

}
