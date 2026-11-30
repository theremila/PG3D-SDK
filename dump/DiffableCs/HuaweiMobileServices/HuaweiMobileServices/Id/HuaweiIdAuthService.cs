namespace HuaweiMobileServices.Id;

public class HuaweiIdAuthService : JavaObjectWrapper
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Action<HMSException> onFailure; //Field offset: 0x10
		public HuaweiIdAuthService <>4__this; //Field offset: 0x18
		public Action<AuthHuaweiId> onSuccess; //Field offset: 0x20
		public Action<AuthHuaweiId> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass2_0() { }

		internal void <StartSignIn>b__0(AndroidIntent resultIntent) { }

		internal void <StartSignIn>b__1(AuthHuaweiId authHuaweiId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public AuthHuaweiId authHuaweiId; //Field offset: 0x10
		public <>c__DisplayClass2_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass2_1() { }

		internal void <StartSignIn>b__2() { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static HuaweiIdAuthService() { }

	public HuaweiIdAuthService(AndroidJavaObject javaObject) { }

	public ITask<Void> CancelAuthorization() { }

	public ITask<Void> SignOut() { }

	public ITask<AuthHuaweiId> SilentSignIn() { }

	public void StartSignIn(Action<AuthHuaweiId> onSuccess, Action<HMSException> onFailure) { }

	public Task<AuthHuaweiId> StartSignInAsync() { }

}
