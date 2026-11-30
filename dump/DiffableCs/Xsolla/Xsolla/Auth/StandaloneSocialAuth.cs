namespace Xsolla.Auth;

internal class StandaloneSocialAuth
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public StandaloneSocialAuth <>4__this; //Field offset: 0x10
		public Action onCancel; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action<Error> onError; //Field offset: 0x28

		public <>c__DisplayClass1_0() { }

		internal void <Perform>b__0() { }

		internal void <Perform>b__1(string url) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public StandaloneSocialAuth <>4__this; //Field offset: 0x10
		public Action onSuccess; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <UrlChangedHandler>b__0() { }

	}

	private bool isBrowserClosedByCode; //Field offset: 0x10

	public StandaloneSocialAuth() { }

	public void Perform(SocialProvider provider, Action onSuccess, Action<Error> onError, Action onCancel) { }

	private void UrlChangedHandler(string url, Action onSuccess, Action<Error> onError) { }

}
