namespace HuaweiMobileServices.Push;

internal class NotificationListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public NotificationListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject notificationData; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <onNotificationMessage>b__0() { }

	}

	private Action<NotificationData> mOnNotificationMessage; //Field offset: 0x20

	public NotificationListenerWrapper(Action<NotificationData> onNotificationMessage) { }

	public void onNotificationMessage(AndroidJavaObject notificationData) { }

}
