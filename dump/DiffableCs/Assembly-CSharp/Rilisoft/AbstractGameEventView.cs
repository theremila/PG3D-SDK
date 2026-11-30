namespace Rilisoft;

public abstract class AbstractGameEventView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 七三丄丕丅世丏丞丏
	{
		public DroppedItemData lastDroppedItem; //Field offset: 0x10

		public 七三丄丕丅世丏丞丏() { }

		internal bool 上且丝万丘丈下丈丁(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 业丈与丂专丑丈万丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AbstractGameEventView <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 业丈与丂专丑丈万丐(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丝万丏丘丈不丒三丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AbstractGameEventView <>4__this; //Field offset: 0x20
		public GameObject obj; //Field offset: 0x28
		public int fakeSpinsCount; //Field offset: 0x30
		public Vector3 localOffset; //Field offset: 0x34
		private UIPanel <panel>5__2; //Field offset: 0x40
		private float <scrollTime>5__3; //Field offset: 0x48
		private float <timeElapsed>5__4; //Field offset: 0x4C
		private Vector3 <startPanelPosition>5__5; //Field offset: 0x50
		private Vector3 <endPanelPosition>5__6; //Field offset: 0x5C
		private Vector2 <startOffset>5__7; //Field offset: 0x68
		private Vector2 <endOffset>5__8; //Field offset: 0x70
		private float <acceleration>5__9; //Field offset: 0x78
		private int <prevElapsedItems>5__10; //Field offset: 0x7C
		private float <oneMoveTime>5__11; //Field offset: 0x80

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
		public 丝万丏丘丈不丒三丐(int <>1__state) { }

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

	protected const string 丅丟丕丂丂丘丗下专; //Field offset: 0x0
	protected const string 业丈七丂丛丁丂丛丕; //Field offset: 0x0
	protected const string 丑丙丁丅丈丏丘丒丅; //Field offset: 0x0
	internal static bool 丕丒丈丐丙丏世丅丐; //Field offset: 0x0
	internal static Action<GameEventItem> 丅丛丘专专丟世业丕; //Field offset: 0x8
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x20
	private Vector4 丟下丗丙丐丄丛丆丆; //Field offset: 0x28
	protected bool 一七丑丌丁丘丙与不; //Field offset: 0x38
	[CompilerGenerated]
	private 丘丌丑专七专七世丈 <下且丂丂三三下丈丟>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <丏丌丟上东不丝东丐>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <万丞丌丑丗丅丆丝下>k__BackingField; //Field offset: 0x4C
	private bool 一丏丙专丑丒不丐东; //Field offset: 0x50
	[SerializeField]
	protected UILabel _endTimerLabel; //Field offset: 0x58
	[SerializeField]
	protected GameObject _progressIndicator; //Field offset: 0x60
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x68
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x70
	[SerializeField]
	protected GameObject _backButton; //Field offset: 0x78
	[SerializeField]
	protected GameObject _infoButton; //Field offset: 0x80
	[SerializeField]
	protected GameObject _bankButtonHolder; //Field offset: 0x88
	[SerializeField]
	protected GameEventProgressBar _progressBar; //Field offset: 0x90
	[SerializeField]
	protected float _waitAfterSpin; //Field offset: 0x98
	[Header("sound settings")]
	[SerializeField]
	protected AudioClip _openClip; //Field offset: 0xA0
	[SerializeField]
	protected AudioClip _closeClip; //Field offset: 0xA8
	[SerializeField]
	protected AudioClip _spinClip; //Field offset: 0xB0
	[SerializeField]
	private float spinClipPlayDelay; //Field offset: 0xB8
	[SerializeField]
	protected AudioClip _changeChestClip; //Field offset: 0xC0
	[SerializeField]
	protected AudioClip _chestOpenClip; //Field offset: 0xC8
	[SerializeField]
	protected AudioClip _chestCloseClip; //Field offset: 0xD0
	[SerializeField]
	private AnimationCurve _stopCurve; //Field offset: 0xD8

	public abstract bool 丂丝业丆丘丛丂丘丈
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected private float 丅不丆东丑丂丛与下
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public abstract bool 三丞专丘世丐且丄丈
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public private bool 丑丝丒万丐专一丌丕
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public 丘丌丑专七专七世丈 丘下丘丘一上丌且丕
	{
		 get { } //Length: 5
	}

	protected 丘丌丑专七专七世丈 东丄与三东丙三丘一
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static AbstractGameEventView() { }

	protected AbstractGameEventView() { }

	public abstract void CloseChests(Action 丕丞丈丈丗丑丆丙丙, bool 丕与七丆上丂丄一丏 = false) { }

	public abstract bool get_AnyAnimationsPlaying() { }

	public 丘丌丑专七专七世丈 get_gameEvent() { }

	public abstract bool get_SpinActive() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	public void MoveScrollTo(Transform 下丑丞丛丛丏世丐丆, bool 丒三下万丌丈不丈丆, int 专丕丗专上世丝一且) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public abstract void Show(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, bool 丑七丘一丁世万一丈 = false) { }

	public override void ShowChest(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞) { }

	public abstract void Shutdown() { }

	public abstract void SpinTo(int 丂丌七且丑丛丒丘一, List<GameEventItemData> 丈世丏丅丗业丅专三) { }

	public override void UpdateProgressBar() { }

	private void 丁丆业丑丏三丌丈丙(int 丐丅丄三下东且丏不) { }

	[IteratorStateMachine(typeof(业丈与丂专丑丈万丐))]
	protected override IEnumerator 丂丝下丐丕丆丌不业() { }

	[IteratorStateMachine(typeof(丝万丏丘丈不丒三丐))]
	private IEnumerator 丄丁三万丄与丐丙丝(GameObject 且丄丐丄丒丌东丙万, Vector3 丁丆下世下一丐丟丒, float 丘丒下丛丒丂丅丄丐, int 专丕丗专上世丝一且) { }

	protected abstract void 丅丁丛丏丈七丙丗东(bool 丞丟丟上七丗不下丐) { }

	internal Action 丅丞世丐丘业东不丄(bool 丗丁丈丒丕三丗东丅) { }

	[CompilerGenerated]
	protected float 三不丐丄丂不丌丌丒() { }

	protected void 不万丕丙下丑与丆丐(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞) { }

	protected bool 不不丛东下不上丑下() { }

	[CompilerGenerated]
	protected 丘丌丑专七专七世丈 丑丁下东且一丌丂丐() { }

	[CompilerGenerated]
	private void 丒丄丏丈丞业世丈丅() { }

	private void 丗丈丝东丞丕丐丗丙(GameEventScrollContainerView 丐下丝丁丁丏丆万丁) { }

	protected abstract void 丗丙且世丟业世丁丆(bool 丞丟丟上七丗不下丐) { }

	protected override void 且丙万上万丈且且世() { }

	[CompilerGenerated]
	private void 丕丅丛丐丆专丙专丑(float 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丘丝丒丑三丅丌上丝(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	protected void 东下丅丂丅与且七丅(丘丌丑专七专七世丈 丞丟丟上七丗不下丐) { }

}
