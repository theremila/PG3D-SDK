namespace Rilisoft;

internal sealed class ClanMembersHeaderViewItem : DynamicWrapGridItem
{
	[CompilerGenerated]
	private sealed class 与丑东丗东丝丂丑且 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与丑东丗东丝丂丑且(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	public enum 丒丆丟下丆丟丅丏不 : int
	{
		None = -1,
		WarScores = 0,
		Details = 1,
		Gems = 2,
		RankExperience = 3,
	}

	public UILabel headerLabel; //Field offset: 0x30
	public UILabel countLabel; //Field offset: 0x38
	public UITexture icon; //Field offset: 0x40
	public 丒丆丟下丆丟丅丏不 type; //Field offset: 0x48
	[SerializeField]
	private UIBasicSprite _blinkBG; //Field offset: 0x50
	[SerializeField]
	private int _blinkIteration; //Field offset: 0x58
	[SerializeField]
	private Color _blinkColor; //Field offset: 0x5C
	private Coroutine 丒与丙下丕丂一三丝; //Field offset: 0x70
	private Color 丕丟与丝丟专丗丌丘; //Field offset: 0x78
	private int 丏丒丕丙丂丄世丞丅; //Field offset: 0x88

	public ClanMembersHeaderViewItem() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public virtual void UpdateContent(object 丙万七丅与丄一丝丞) { }

	internal static 丒丆丟下丆丟丅丏不 丄丆与专丝丘不丞业(丒丆丟下丆丟丅丏不 丐丄丈业丆七丆不丕) { }

	private string 三丙丂丐丈丄丒丄丁(丒丆丟下丆丟丅丏不 丐丄丈业丆七丆不丕) { }

	private void 上万下下丗丐且丆丏() { }

	[IteratorStateMachine(typeof(与丑东丗东丝丂丑且))]
	private IEnumerator 丐与丘丞丄丟业三且() { }

	internal void 丗丂丗不丘东专专丂() { }

	private string 丝万一世丈丛下与丝(丒丆丟下丆丟丅丏不 丐丄丈业丆七丆不丕) { }

	internal static 丒丆丟下丆丟丅丏不 丞丛丕丄丐上丕丞丆(丒丆丟下丆丟丅丏不 丐丄丈业丆七丆不丕) { }

}
