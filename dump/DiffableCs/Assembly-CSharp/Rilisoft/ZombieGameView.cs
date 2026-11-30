namespace Rilisoft;

public class ZombieGameView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丏丌丐丕丙与丄七丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丌丐丕丙与丄七丝(int <>1__state) { }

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
	[CompilerGenerated]
	private static ZombieGameView <丐丛与专不一且丏世>k__BackingField; //Field offset: 0x0
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x20
	private Vector4 丟下丗丙丐丄丛丆丆; //Field offset: 0x28
	protected bool 一七丑丌丁丘丙与不; //Field offset: 0x38
	private bool 七丝丛丒丂丙丌专东; //Field offset: 0x39
	[SerializeField]
	private 丏丂丕与业丂下丘丛 currentPrise; //Field offset: 0x40
	[CompilerGenerated]
	private 丘丌丑专七专七世丈 <下且丂丂三三下丈丟>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <丏丌丟上东不丝东丐>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private float <万丞丌丑丗丅丆丝下>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private EventHandler 东丙上与丐丛丅与丂; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 世世丌不三业东丞丐; //Field offset: 0x60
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

	protected private float 丅不丆东丑丂丛与下
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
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

	internal static ZombieGameView 丟丝丆丘丈丘丘丅丂
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public ZombieGameView() { }

	public void AddReward(GameEventItemData 世丅丐丆丘业丂丒丂) { }

	private void Awake() { }

	public 丘丌丑专七专七世丈 get_gameEvent() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	public void GetReward() { }

	public void MoveScrollTo(Transform 下丑丞丛丛丏世丐丆, bool 丒三下万丌丈不丈丆, int 专丕丗专上世丝一且) { }

	public void OnBackColiderClick() { }

	public void OnClose() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public void OnWatch() { }

	public void ShowChest(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞) { }

	private void 丁丆业丑丏三丌丈丙(int 丐丅丄三下东且丏不) { }

	[IteratorStateMachine(typeof(丏丌丐丕丙与丄七丝))]
	private IEnumerator 丄丁三万丄与丐丙丝(GameObject 且丄丐丄丒丌东丙万, Vector3 丁丆下世下一丐丟丒, float 丘丒下丛丒丂丅丄丐, int 专丕丗专上世丝一且) { }

	[CompilerGenerated]
	internal void 丆下丝丙上丑且丆丅(EventHandler 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	protected float 三不丐丄丂不丌丌丒() { }

	protected void 不万丕丙下丑与丆丐() { }

	[CompilerGenerated]
	private static void 丐丐世专丅丘世丏万(ZombieGameView 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丐丗业丛丁与丂丐丑(EventHandler 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	protected 丘丌丑专七专七世丈 丑丁下东且一丌丂丐() { }

	[CompilerGenerated]
	internal static ZombieGameView 专丅丌下丆丑丛丆丙() { }

	private void 丗丈丝东丞丕丐丗丙(GameEventScrollView 丐下丝丁丁丏丆万丁) { }

	protected void 且丙万上万丈且且世() { }

	[CompilerGenerated]
	private void 丕丅丛丐丆专丙专丑(float 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丘丝丒丑三丅丌上丝(bool 丞丟丟上七丗不下丐) { }

	private void 业万丑丑东丞下丗丞() { }

	[CompilerGenerated]
	protected void 东下丅丂丅与且七丅(丘丌丑专七专七世丈 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丝丄丗丌专丁丄不丈(EventHandler 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丝专专一丁丝丂丁东(EventHandler 丞丟丟上七丗不下丐) { }

}
