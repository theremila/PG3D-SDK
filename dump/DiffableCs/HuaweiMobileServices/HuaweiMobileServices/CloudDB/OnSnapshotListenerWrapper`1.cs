namespace HuaweiMobileServices.CloudDB;

internal class OnSnapshotListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public OnSnapshotListenerWrapper<T> <>4__this; //Field offset: 0x0
		public AndroidJavaObject snapshot; //Field offset: 0x0
		public AndroidJavaObject e; //Field offset: 0x0

		public <>c__DisplayClass3_0() { }

		internal void <onSnapshot>b__0() { }

	}

	private Action<CloudDBZoneSnapshot`1<T>> mCloudDBZoneSnapshot; //Field offset: 0x0
	private Action<AGConnectCloudDBException> mAGConnectCloudDBException; //Field offset: 0x0

	public OnSnapshotListenerWrapper`1(Action<CloudDBZoneSnapshot`1<T>> onCloudDBZoneSnapshot, Action<AGConnectCloudDBException> onAGConnectCloudDBException) { }

	public void onSnapshot(AndroidJavaObject snapshot, AndroidJavaObject e) { }

}
