namespace Rilisoft;

public abstract class AbstractGameEventView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丑丂且丗业且丏业不 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丂且丗业且丏业不(int <>1__state) { }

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
	private sealed class 丗丁丒丆丆下丑丌丅
	{
		public DroppedItemData lastDroppedItem; //Field offset: 0x10

		public 丗丁丒丆丆下丑丌丅() { }

		internal bool 丘七与三丑丒丁上丘(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 世丄三丟丌下一七丅 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世丄三丟丌下一七丅(int <>1__state) { }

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

	protected const string 东丙丂丗丒丘丈不丅; //Field offset: 0x0
	protected const string 且丌东丗丗上丁丑丅; //Field offset: 0x0
	protected const string 丟丝丛丄三万丙丛东; //Field offset: 0x0
	internal static bool 业丌专丏丒丙丄丑世; //Field offset: 0x0
	internal static Action<GameEventItem> 七丅万丌专丙丒丕丈; //Field offset: 0x8
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x20
	private Vector4 丆丂丆丘丈与丅专且; //Field offset: 0x28
	protected bool 丞丏丒丑丄一丘万丗; //Field offset: 0x38
	[CompilerGenerated]
	private 丝丒七不丟丄丕下丄 <丘丄专丁丈丄丛丒丂>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <丘丄不丄丝丝丘东且>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <世丌丄世丌与且一下>k__BackingField; //Field offset: 0x4C
	private bool 丟丅丞不丞丙专不七; //Field offset: 0x50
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

	protected 丝丒七不丟丄丕下丄 一丂丆上七专丂三下
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected private float 丄丐丁丈丟丁丟东丙
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public 丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟
	{
		 get { } //Length: 5
	}

	public private bool 丑不万与丁且丝世万
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public abstract bool 且丁丁业丐丘一七丆
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract bool 世且丒不东万专下三
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	private static AbstractGameEventView() { }

	protected AbstractGameEventView() { }

	public abstract void CloseChests(Action 丙业丅丈丌东丗与丅, bool 且丁丏丂丌且专丟丘 = false) { }

	public abstract bool get_AnyAnimationsPlaying() { }

	public 丝丒七不丟丄丕下丄 get_gameEvent() { }

	public abstract bool get_SpinActive() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	public void MoveScrollTo(Transform 上世业且丁丝且丆丘, bool 专丂丁丞丙世丘丈三, int 上三且丏世丞丛万业) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public abstract void Show(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, bool 丟与丐丂专丕丅丛不 = false) { }

	public override void ShowChest(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝) { }

	public abstract void Shutdown() { }

	public abstract void SpinTo(int 业丄业丈丙丂下丑上, List<GameEventItemData> 丂业万万不七业业丘) { }

	public override void UpdateProgressBar() { }

	protected abstract void 丁丏丟丛丑世丄世世(bool 丞丟丙丅下万丒丙七) { }

	protected override void 丁丗丄业丞东丐万且() { }

	private void 丂丆丘丒专丅且丁一(GameEventScrollContainerView 丗丞丏与万业丘专业) { }

	protected void 丂丆丙不且丆万丅丌(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝) { }

	[CompilerGenerated]
	private void 七不丏世丑丐丄丗专(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丈丑丂丑一丞上业丕(float 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丑丂且丗业且丏业不))]
	protected override IEnumerator 下丐东下不丅丛丁世() { }

	protected bool 下且且丂不业万丂丈() { }

	private void 下丛丐丞丝丞丈丌业(int 三业专丐丈东丙专三) { }

	internal Action 不丗不丐丑丏丅一丈(bool 丒丕三丗七且丑丄且) { }

	[CompilerGenerated]
	protected float 丘丐专一专丟丑丛丟() { }

	[IteratorStateMachine(typeof(世丄三丟丌下一七丅))]
	private IEnumerator 业丘七丈上丌三世专(GameObject 丕世上丌丆丌丑丆且, Vector3 上丑丘世专丗业东东, float 丗丅不丝万丝丂丁上, int 上三且丏世丞丛万业) { }

	[CompilerGenerated]
	protected void 业丘丘丞丅且丌世丕(丝丒七不丟丄丕下丄 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	protected 丝丒七不丟丄丕下丄 丛丐三丏专丟万丙丗() { }

	[CompilerGenerated]
	private void 东且与丙下世丁东丅() { }

	protected abstract void 丝上丛七丂丞不七丆(bool 丞丟丙丅下万丒丙七) { }

}
