namespace Rilisoft;

internal sealed class CurrencySpecificWatchPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 业三丐一丒与丐下业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业三丐一丒与丐下业(int <>1__state) { }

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

	internal event EventHandler 丆丒丛世东丌丒丞丐
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event EventHandler 丙丅丗业东丆七上七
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
	internal void 丆万与丝丄丒丕七七(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 万一业丈丑不丈丗与(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 万丌丕与丂世丒东丞(EventHandler 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(业三丐一丒与丐下业))]
	private IEnumerator 万专世丅上上丟丟丂() { }

	private void 专丂专一丕丄丘丒丘(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 且丌下丙丄丒业丁丁() { }

	[CompilerGenerated]
	internal void 丟丞丆专丂丌丗三丂(EventHandler 丞丟丙丅下万丒丙七) { }

}
