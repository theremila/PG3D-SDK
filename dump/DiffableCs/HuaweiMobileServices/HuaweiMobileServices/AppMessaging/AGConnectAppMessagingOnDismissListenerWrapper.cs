namespace HuaweiMobileServices.AppMessaging;

internal class AGConnectAppMessagingOnDismissListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public AGConnectAppMessagingOnDismissListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject appMessage; //Field offset: 0x18
		public DismissType dismissType; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal void <onMessageDismiss>b__0() { }

	}

	private Action<AppMessage, DismissType> mListener; //Field offset: 0x20

	public AGConnectAppMessagingOnDismissListenerWrapper(Action<AppMessage, DismissType> listener) { }

	public void onMessageDismiss(AndroidJavaObject appMessage, DismissType dismissType) { }

}
