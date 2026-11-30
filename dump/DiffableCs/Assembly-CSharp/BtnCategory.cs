//Type is in global namespace

public class BtnCategory : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丂丐丒专丗不丛不不, Boolean> <>9__57_0; //Field offset: 0x8
		public static Func<丂丐丒专丗不丛不不, Boolean> <>9__58_0; //Field offset: 0x10
		public static Func<丂丐丒专丗不丛不不, Boolean> <>9__59_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丙万丅且丝丘丘东丕(丂丐丒专丗不丛不不 x) { }

		internal bool 丛丆丑七丏三丗丑丗(丂丐丒专丗不丛不不 x) { }

		internal bool 东万丏三丟一丂丈丏(丂丐丒专丗不丛不不 x) { }

	}

	[CompilerGenerated]
	private sealed class 丕丒丘三且三且丐丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BtnCategory <>4__this; //Field offset: 0x20
		public bool isButtonPressed; //Field offset: 0x28
		public bool instant; //Field offset: 0x29
		private float <animationTimer>5__2; //Field offset: 0x2C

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
		public 丕丒丘三且三且丐丐(int <>1__state) { }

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

	private bool 丁丛丐丕丄东丘丞丌; //Field offset: 0x20
	public Transform[] holdScale; //Field offset: 0x28
	public GameObject lockSprite; //Field offset: 0x30
	public UISprite normalState; //Field offset: 0x38
	public bool UsePressedStateColorFromGui; //Field offset: 0x40
	public UISprite pressedState; //Field offset: 0x48
	public UITweener btnAnimation; //Field offset: 0x50
	public GameObject mapEvent; //Field offset: 0x58
	public GameObject mapTournamentEvent; //Field offset: 0x60
	public CategoryButtonsController btnController; //Field offset: 0x68
	public bool isPressed; //Field offset: 0x70
	public bool isDefault; //Field offset: 0x71
	private Color 丞东丂丆丌七不丄丝; //Field offset: 0x74
	private Color 丁丑丈七丕丐不丏且; //Field offset: 0x84
	private Color 丂丞丙丙业丒一丒丐; //Field offset: 0x94
	[HideInInspector]
	public float animTime; //Field offset: 0xA4
	public string btnName; //Field offset: 0xA8
	[HideInInspector]
	public bool wasPressed; //Field offset: 0xB0
	private bool 丌丘万不丏专且丞丅; //Field offset: 0xB1
	[CompilerGenerated]
	private EventHandler 丁丝丟下丐丅丐上丕; //Field offset: 0xB8
	[SerializeField]
	public List<BtnCategoryDependent> _dependents; //Field offset: 0xC0
	[SerializeField]
	public GameObject _silverShield; //Field offset: 0xC8
	[SerializeField]
	public GameObject _goldenShield; //Field offset: 0xD0
	[SerializeField]
	private UILabel[] _doubleRewardLabels; //Field offset: 0xD8
	[SerializeField]
	private 业与东丞七丛万且丝 _gameMode; //Field offset: 0xE0
	[SerializeField]
	internal UIGrid gridIndicators; //Field offset: 0xE8
	[SerializeField]
	internal GameModeUnlocks unlocksController; //Field offset: 0xF0
	[SerializeField]
	private CategoryHint hint; //Field offset: 0xF8
	private NewDayWatcher 万丏丟丅丙丒与丐与; //Field offset: 0x100

	public event EventHandler 丁丝丟下丐丅丐上丕
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public bool 丈丛丂下世不丈世业
	{
		 get { } //Length: 8
	}

	public bool 丐丘丗三七与世丁一
	{
		 get { } //Length: 5
		 set { } //Length: 130
	}

	private NewDayWatcher 且丘业丅丕丒丂丈世
	{
		private get { } //Length: 317
	}

	internal 业与东丞七丛万且丝 业与东丞七丛万且丝
	{
		internal get { } //Length: 7
	}

	public BtnCategory() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丞丟丟上七丗不下丐) { }

	public bool get_IsAnimationPlayed() { }

	public bool get_isEnable() { }

	public void OnClick() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(bool 丏不七丁丑丞东丁下) { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丞丟丟上七丗不下丐) { }

	public void set_isEnable(bool 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丕丒丘三且三且丐丐))]
	public IEnumerator SetButtonPressed(bool 业丑丘丞七丅丐丝丗, bool 丒丝上丌丌东丞万万 = false) { }

	private void Start() { }

	internal void 一七丙世丁丕丆丌且() { }

	private void 丂一丝丗与丌丛下丗() { }

	private bool 丆丛东丘与东丘丂七() { }

	private void 万丐丂且丘丁丝业丂(float 东丛丑丅丟一丆丁专) { }

	internal void 丈东丄世三丏丆三丞() { }

	private NewDayWatcher 三丘丂丅丘丑且丛三() { }

	internal 业与东丞七丛万且丝 三丟丁丝不七世丂三() { }

	internal bool 专世丌丛丙丘七丞万() { }

	private void 丗丐万东丆丑丐丘丂(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丕丂业与丈丕丝上不(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal void 丘丂丏丒丗丕丘丕丁() { }

	private void 业丘丅且一丗丄丑一() { }

	private void 丛丑丌丏且三丛东业(业与东丞七丛万且丝[] 且且丕丄丛丆丆且业) { }

	private void 丞上万专上与丛三万(业与东丞七丛万且丝[] 且且丕丄丛丆丆且业) { }

	private void 丟丞丁丆上丑丌世世() { }

}
