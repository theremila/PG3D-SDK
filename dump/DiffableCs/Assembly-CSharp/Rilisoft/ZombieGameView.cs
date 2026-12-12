namespace Rilisoft;

public class ZombieGameView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丟丆七丟丆与丌世丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ZombieGameView <>4__this; //Field offset: 0x20
		public GameObject obj; //Field offset: 0x28
		public int fakeSpinsCount; //Field offset: 0x30
		public Vector3 localOffset; //Field offset: 0x34
		private UIPanel <panel>5__2; //Field offset: 0x40
		private float <scrollTime>5__3; //Field offset: 0x48
		private float <timeElapsed>5__4; //Field offset: 0x4C
		private Transform <panelTransform>5__5; //Field offset: 0x50
		private Vector3 <startPanelPosition>5__6; //Field offset: 0x58
		private Vector3 <endPanelPosition>5__7; //Field offset: 0x64
		private Vector2 <startOffset>5__8; //Field offset: 0x70
		private Vector2 <endOffset>5__9; //Field offset: 0x78
		private float <acceleration>5__10; //Field offset: 0x80
		private int <prevElapsedItems>5__11; //Field offset: 0x84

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
		public 丟丆七丟丆与丌世丛(int <>1__state) { }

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
	[CompilerGenerated]
	private static ZombieGameView <东丛丞丂丆丙丌上丅>k__BackingField; //Field offset: 0x0
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x20
	private Vector4 丆丂丆丘丈与丅专且; //Field offset: 0x28
	protected bool 丞丏丒丑丄一丘万丗; //Field offset: 0x38
	private bool 丘丅与丟丙不丂丝丄; //Field offset: 0x39
	[SerializeField]
	private 丁与丝丈丒丟丟专世 currentPrise; //Field offset: 0x40
	[CompilerGenerated]
	private 丝丒七不丟丄丕下丄 <丘丄专丁丈丄丛丒丂>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <丘丄不丄丝丝丘东且>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private float <世丌丄世丌与且一下>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private EventHandler 丙丅丗业东丆七上七; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 丆丒丛世东丌丒丞丐; //Field offset: 0x60
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x68
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x70
	[SerializeField]
	protected GameObject _backButton; //Field offset: 0x78
	[SerializeField]
	protected float _waitAfterSpin; //Field offset: 0x80
	[SerializeField]
	protected GiftHUDItem giftRewardView; //Field offset: 0x88
	[Header("sound settings")]
	[SerializeField]
	protected AudioClip _openClip; //Field offset: 0x90
	[SerializeField]
	protected AudioClip _closeClip; //Field offset: 0x98
	[SerializeField]
	protected AudioClip _spinClip; //Field offset: 0xA0
	[SerializeField]
	private float spinClipPlayDelay; //Field offset: 0xA8
	[SerializeField]
	protected AudioClip _changeChestClip; //Field offset: 0xB0
	[SerializeField]
	protected AudioClip _chestOpenClip; //Field offset: 0xB8
	[SerializeField]
	protected AudioClip _chestCloseClip; //Field offset: 0xC0
	[SerializeField]
	private AnimationCurve _stopCurve; //Field offset: 0xC8
	[SerializeField]
	private GameEventRewardView RewardView; //Field offset: 0xD0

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

	protected 丝丒七不丟丄丕下丄 一丂丆上七专丂三下
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal static ZombieGameView 丁丗七业丄与专专丝
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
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

	public ZombieGameView() { }

	public void AddReward(GameEventItemData 万丙且丕丑丛丕下下) { }

	private void Awake() { }

	public 丝丒七不丟丄丕下丄 get_gameEvent() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	public void GetReward() { }

	public void MoveScrollTo(Transform 上世业且丁丝且丆丘, bool 专丂丁丞丙世丘丈三, int 上三且丏世丞丛万业) { }

	public void OnBackColiderClick() { }

	public void OnClose() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public void OnWatch() { }

	public void ShowChest(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝) { }

	protected void 丁丗丄业丞东丐万且() { }

	private void 丂丆丘丒专丅且丁一(GameEventScrollView 丗丞丏与万业丘专业) { }

	protected void 丂丆丙不且丆万丅丌() { }

	[CompilerGenerated]
	private void 七不丏世丑丐丄丗专(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丆万与丝丄丒丕七七(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 万一业丈丑不丈丗与(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 万丌丕与丂世丒东丞(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丈丑丂丑一丞上业丕(float 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static ZombieGameView 三东丌上三丘一丛丕() { }

	[CompilerGenerated]
	private static void 上丛专丒一与丝丌丐(ZombieGameView 丞丟丙丅下万丒丙七) { }

	private void 下丛丐丞丝丞丈丌业(int 三业专丐丈东丙专三) { }

	private void 与业业丏丒丞上丒业() { }

	[CompilerGenerated]
	protected float 丘丐专一专丟丑丛丟() { }

	[IteratorStateMachine(typeof(丟丆七丟丆与丌世丛))]
	private IEnumerator 业丘七丈上丌三世专(GameObject 丕世上丌丆丌丑丆且, Vector3 上丑丘世专丗业东东, float 丗丅不丝万丝丂丁上, int 上三且丏世丞丛万业) { }

	[CompilerGenerated]
	protected void 业丘丘丞丅且丌世丕(丝丒七不丟丄丕下丄 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	protected 丝丒七不丟丄丕下丄 丛丐三丏专丟万丙丗() { }

	[CompilerGenerated]
	internal void 丟丞丆专丂丌丗三丂(EventHandler 丞丟丙丅下万丒丙七) { }

}
