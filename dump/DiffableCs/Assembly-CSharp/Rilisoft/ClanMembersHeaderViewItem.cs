namespace Rilisoft;

internal sealed class ClanMembersHeaderViewItem : DynamicWrapGridItem
{
	public enum 丁七丙丆丙三丟丘丞 : int
	{
		None = -1,
		WarScores = 0,
		Details = 1,
		Gems = 2,
		RankExperience = 3,
	}

	[CompilerGenerated]
	private sealed class 丟专七不世丏丆七且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanMembersHeaderViewItem <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 丟专七不世丏丆七且(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	public UILabel headerLabel; //Field offset: 0x30
	public UILabel countLabel; //Field offset: 0x38
	public UITexture icon; //Field offset: 0x40
	public 丁七丙丆丙三丟丘丞 type; //Field offset: 0x48
	[SerializeField]
	private UIBasicSprite _blinkBG; //Field offset: 0x50
	[SerializeField]
	private int _blinkIteration; //Field offset: 0x58
	[SerializeField]
	private Color _blinkColor; //Field offset: 0x5C
	private Coroutine 东丒丒丛三与且丟丝; //Field offset: 0x70
	private Color 东不丝东丈丑丑与丛; //Field offset: 0x78
	private int 丙世上丗专丐丟丈丁; //Field offset: 0x88

	public ClanMembersHeaderViewItem() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public virtual void UpdateContent(object 且丒丒且丛丐丈丘不) { }

	internal static 丁七丙丆丙三丟丘丞 一东丑专七且丅世万(丁七丙丆丙三丟丘丞 专万丁丌且丌万丟丘) { }

	private string 丄丈万丟丄三三丟丏(丁七丙丆丙三丟丘丞 专万丁丌且丌万丟丘) { }

	private void 不丂业丗不丟丏丂丝() { }

	private string 专丌丂万三不丞丁世(丁七丙丆丙三丟丘丞 专万丁丌且丌万丟丘) { }

	[IteratorStateMachine(typeof(丟专七不世丏丆七且))]
	private IEnumerator 且丕丝与丕丞丙专丌() { }

	internal void 丘丈丑七丞丒东丏丒() { }

	internal static 丁七丙丆丙三丟丘丞 丝万丐丙一丁丝丈世(丁七丙丆丙三丟丘丞 专万丁丌且丌万丟丘) { }

}
