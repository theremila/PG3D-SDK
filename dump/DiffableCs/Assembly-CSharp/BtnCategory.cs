//Type is in global namespace

public class BtnCategory : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<世不上丒丈丅三丄丛, Boolean> <>9__57_0; //Field offset: 0x8
		public static Func<世不上丒丈丅三丄丛, Boolean> <>9__58_0; //Field offset: 0x10
		public static Func<世不上丒丈丅三丄丛, Boolean> <>9__59_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丄三七丌丁万丕丈丕(世不上丒丈丅三丄丛 x) { }

		internal bool 丌丞丂三丁且丐丈丟(世不上丒丈丅三丄丛 x) { }

		internal bool 丞丁丕丒且下丌丄一(世不上丒丈丅三丄丛 x) { }

	}

	[CompilerGenerated]
	private sealed class 丐上丆丈一丟丅世上 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丐上丆丈一丟丅世上(int <>1__state) { }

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

	private bool 丛丗万丅世不丗七业; //Field offset: 0x20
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
	private Color 丗丕世不丞下世丌与; //Field offset: 0x74
	private Color 丞七丏丈丞丑丄丁丁; //Field offset: 0x84
	private Color 丏与万丙丘万丐丂世; //Field offset: 0x94
	[HideInInspector]
	public float animTime; //Field offset: 0xA4
	public string btnName; //Field offset: 0xA8
	[HideInInspector]
	public bool wasPressed; //Field offset: 0xB0
	private bool 与丐世三丈下丗上三; //Field offset: 0xB1
	[CompilerGenerated]
	private EventHandler 丑丌七丅丝上万下东; //Field offset: 0xB8
	[SerializeField]
	public List<BtnCategoryDependent> _dependents; //Field offset: 0xC0
	[SerializeField]
	public GameObject _silverShield; //Field offset: 0xC8
	[SerializeField]
	public GameObject _goldenShield; //Field offset: 0xD0
	[SerializeField]
	private UILabel[] _doubleRewardLabels; //Field offset: 0xD8
	[SerializeField]
	private 与丁东一丛丕不丄丞 _gameMode; //Field offset: 0xE0
	[SerializeField]
	internal UIGrid gridIndicators; //Field offset: 0xE8
	[SerializeField]
	internal GameModeUnlocks unlocksController; //Field offset: 0xF0
	[SerializeField]
	private CategoryHint hint; //Field offset: 0xF8
	private NewDayWatcher 丕丕丕丁万七丛丕世; //Field offset: 0x100

	public event EventHandler 丑丌七丅丝上万下东
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public bool 不不且丗丐与不万业
	{
		 get { } //Length: 5
		 set { } //Length: 130
	}

	internal 与丁东一丛丕不丄丞 与丁东一丛丕不丄丞
	{
		internal get { } //Length: 7
	}

	private NewDayWatcher 丘万上下与一丒且且
	{
		private get { } //Length: 317
	}

	public bool 业不丈与丁专丐丙丛
	{
		 get { } //Length: 8
	}

	public BtnCategory() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丞丟丙丅下万丒丙七) { }

	public bool get_IsAnimationPlayed() { }

	public bool get_isEnable() { }

	public void OnClick() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(bool 上丝上丏丟丑万丘丂) { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丞丟丙丅下万丒丙七) { }

	public void set_isEnable(bool 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丐上丆丈一丟丅世上))]
	public IEnumerator SetButtonPressed(bool 业一丄三丒七丐一七, bool 丐丆丗下丙世东业丅 = false) { }

	private void Start() { }

	private void 丁丌业与丄且不丞丕(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal void 丆丌不与丈丈丌丗丌() { }

	internal 与丁东一丛丕不丄丞 万丑丑丙丄三七与丅() { }

	internal void 丈丑一一东丛与丒丄() { }

	private void 上丐丑与丟东东万丝(float 丒不丑丁丘业万丛丗) { }

	private bool 下丁丁丟丙丅丁丗七() { }

	internal bool 不丈丘下东丞丝丟丌() { }

	private void 与丁丄丒万世丕丝上() { }

	private void 丒丁丄丌丐万丛且丝(与丁东一丛丕不丄丞[] 三下专下丞丏丂万七) { }

	private NewDayWatcher 丗世下万丄丈丄上丅() { }

	private void 丘丟业与世丌丐丐与(与丁东一丛丕不丄丞[] 三下专下丞丏丂万七) { }

	private void 业丑世丆下丝丒丄丁() { }

	private void 丛丄丗丞丁丂丁丒丅(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丝丝丌丆丘丒丁丝丛() { }

	internal void 丞万丌丆丙丝丟丄专() { }

}
