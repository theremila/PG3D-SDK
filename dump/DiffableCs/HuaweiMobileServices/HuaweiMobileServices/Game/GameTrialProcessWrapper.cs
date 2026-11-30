namespace HuaweiMobileServices.Game;

internal class GameTrialProcessWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public GameTrialProcessWrapper <>4__this; //Field offset: 0x10
		public bool hasRealName; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <onCheckRealNameResult>b__0() { }

	}

	private Action mOnTrialTimeOut; //Field offset: 0x20
	private Action<Boolean> mOnCheckRealNameResult; //Field offset: 0x28

	public GameTrialProcessWrapper(Action onTrialTimeOut, Action<Boolean> onCheckRealNameResult) { }

	[CompilerGenerated]
	private void <onTrialTimeOut>b__3_0() { }

	public void onCheckRealNameResult(bool hasRealName) { }

	public void onTrialTimeOut() { }

}
