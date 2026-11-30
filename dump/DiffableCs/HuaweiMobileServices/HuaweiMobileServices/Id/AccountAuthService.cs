namespace HuaweiMobileServices.Id;

public class AccountAuthService : JavaObjectWrapper
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Action<HMSException> onFailure; //Field offset: 0x10
		public AccountAuthService <>4__this; //Field offset: 0x18
		public Action<AuthAccount> onSuccess; //Field offset: 0x20
		public Action<AuthAccount> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass2_0() { }

		internal void <StartSignIn>b__0(AndroidIntent resultIntent) { }

		internal void <StartSignIn>b__1(AuthAccount authHuaweiId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public AuthAccount authHuaweiId; //Field offset: 0x10
		public <>c__DisplayClass2_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass2_1() { }

		internal void <StartSignIn>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Action<HMSException> onFailure; //Field offset: 0x10
		public AccountAuthService <>4__this; //Field offset: 0x18
		public Action<AuthAccount> onSuccess; //Field offset: 0x20
		public Action<AuthAccount> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal void <StartIndependentSignIn>b__0(AndroidIntent resultIntent) { }

		internal void <StartIndependentSignIn>b__1(AuthAccount authHuaweiId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_1
	{
		public AuthAccount authHuaweiId; //Field offset: 0x10
		public <>c__DisplayClass8_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass8_1() { }

		internal void <StartIndependentSignIn>b__2() { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static AccountAuthService() { }

	public AccountAuthService(AndroidJavaObject javaObject) { }

	public ITask<Void> CancelAuthorization() { }

	public ITask<AccountIcon> Channel() { }

	public ITask<Void> SignOut() { }

	public ITask<AuthAccount> SilentSignIn() { }

	public void StartIndependentSignIn(string accessToken, Action<AuthAccount> onSuccess, Action<HMSException> onFailure) { }

	public void StartSignIn(Action<AuthAccount> onSuccess, Action<HMSException> onFailure) { }

	public Task<AuthAccount> StartSignInAsync() { }

}
