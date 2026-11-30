namespace Rilisoft;

internal sealed class CurrencySpecificWatchPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丐丕七丞专丁三且上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CurrencySpecificWatchPanel <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28
		private WaitForSecondsRealtime <wait>5__3; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丐丕七丞专丁三且上(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private List<UILabel> _damageLabel; //Field offset: 0x20
	[SerializeField]
	private UILabel _labelProgressNum; //Field offset: 0x28
	[SerializeField]
	private UISprite _progressBarFon; //Field offset: 0x30
	[SerializeField]
	private UISprite _progressBarHP; //Field offset: 0x38
	[SerializeField]
	private UISprite _progressBarOldHP; //Field offset: 0x40
	[SerializeField]
	private UIButton searchButton; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler ClosePressed; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler WatchPressed; //Field offset: 0x58
	[SerializeField]
	private UILabel watchHeader; //Field offset: 0x60
	[SerializeField]
	private UILabel watchTimer; //Field offset: 0x68
	[SerializeField]
	private UIButton watchButton; //Field offset: 0x70
	[SerializeField]
	private UILabel _rewardLabel; //Field offset: 0x78

	internal event EventHandler 世世丌不三业东丞丐
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event EventHandler 东丙上与丐丛丅与丂
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal UILabel RewardLabel
	{
		internal get { } //Length: 5
	}

	internal UIButton WatchButton
	{
		internal get { } //Length: 5
	}

	internal UILabel WatchHeader
	{
		internal get { } //Length: 5
	}

	internal UILabel WatchTimer
	{
		internal get { } //Length: 5
	}

	public CurrencySpecificWatchPanel() { }

	internal UILabel get_RewardLabel() { }

	internal UIButton get_WatchButton() { }

	internal UILabel get_WatchHeader() { }

	internal UILabel get_WatchTimer() { }

	public void OnClose() { }

	private void OnDisable() { }

	public void OnEnable() { }

	public void OnGetRewardOpen() { }

	public void OnWatch() { }

	[CompilerGenerated]
	internal void 丆下丝丙上丑且丆丅(EventHandler 丞丟丟上七丗不下丐) { }

	private void 丆且三万丌丅丐下丏() { }

	[CompilerGenerated]
	internal void 丐丗业丛丁与丂丐丑(EventHandler 丞丟丟上七丗不下丐) { }

	private void 丗专丁业且世丏丌丛(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[IteratorStateMachine(typeof(丐丕七丞专丁三且上))]
	private IEnumerator 且三七丒丒丅与丆丝() { }

	[CompilerGenerated]
	internal void 丝丄丗丌专丁丄不丈(EventHandler 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丝专专一丁丝丂丁东(EventHandler 丞丟丟上七丗不下丐) { }

}
