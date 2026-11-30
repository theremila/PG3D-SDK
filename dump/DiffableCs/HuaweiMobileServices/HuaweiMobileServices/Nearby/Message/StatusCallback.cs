namespace HuaweiMobileServices.Nearby.Message;

public class StatusCallback : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public StatusCallback <>4__this; //Field offset: 0x10
		public bool grantPermission; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <onPermissionChanged>b__0() { }

	}

	private Action<Boolean> OnPermissionChanged; //Field offset: 0x20

	public StatusCallback(Action<Boolean> onPermissionChanged) { }

	public void onPermissionChanged(bool grantPermission) { }

}
