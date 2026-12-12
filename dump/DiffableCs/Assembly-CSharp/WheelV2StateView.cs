//Type is in global namespace

internal sealed class WheelV2StateView : TemplateEventProgressViewComonentBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WheelProgressCellView, Int32> <>9__40_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 世与上丄丁东一一上(WheelProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 丈万丒丅与一不专业
	{
		public 上丕丂业丈丐七丆上 price; //Field offset: 0x10

		public 丈万丒丅与一不专业() { }

		internal string 丏世上丕丌丄上丙丙(int real) { }

	}

	[CompilerGenerated]
	private sealed class 丝丐丅专专丗七丆世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelV2StateView <>4__this; //Field offset: 0x20
		public WheelProgressView progressView; //Field offset: 0x28
		public 丈丌三丏丂上丟东丒 spun; //Field offset: 0x30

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
		public 丝丐丅专专丗七丆世(int <>1__state) { }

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

	private static readonly Dictionary<Int32, Int32> 丌且业丑丝下丁丆三; //Field offset: 0x0
	private const float 上世丈丒丟丞一万丟; //Field offset: 0x0
	[SerializeField]
	private UILabel hintLabel; //Field offset: 0x58
	[SerializeField]
	private UILabel descriptionLabel; //Field offset: 0x60
	[SerializeField]
	private UILabel battlesCounterLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject battlesCounterRoot; //Field offset: 0x70
	[SerializeField]
	private TimerUI timer; //Field offset: 0x78
	[SerializeField]
	private TimerUI claimedTimer; //Field offset: 0x80
	[SerializeField]
	private GameObject claimedRoot; //Field offset: 0x88
	[SerializeField]
	[Space]
	private GameObject spinButton; //Field offset: 0x90
	[SerializeField]
	private UILabel spinButtonLabel; //Field offset: 0x98
	[SerializeField]
	private GameObject toBattleButton; //Field offset: 0xA0
	[SerializeField]
	private GameObject payResourceButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject payInAppButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject priceBar; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private GameObject bronzeVisual; //Field offset: 0xC0
	[SerializeField]
	private GameObject silverVisual; //Field offset: 0xC8
	[SerializeField]
	private GameObject goldVisual; //Field offset: 0xD0
	[SerializeField]
	private Animator wheelChangeAnimator; //Field offset: 0xD8
	[SerializeField]
	private string wheelChangeTrigger; //Field offset: 0xE0
	[SerializeField]
	private AudioClip wheelChangeSound; //Field offset: 0xE8
	[SerializeField]
	private WheelProgressView wheelProgressView; //Field offset: 0xF0
	[SerializeField]
	[Space]
	private LootBoxDropInfoView chancesBanner; //Field offset: 0xF8
	[SerializeField]
	private GameObject howItWorksWindow; //Field offset: 0x100
	private readonly 与丐丒丙上丐万丑世 丙丑且丕丞丄丞专丗; //Field offset: 0x108
	private 丈丌三丏丂上丟东丒 丄万一丌丅丗一东丈; //Field offset: 0x110
	private UIKitPriceBadgeApplier 丛七三丘丅世丘丄且; //Field offset: 0x118
	private GameObject 丙专一丐丕丄丏丕丄; //Field offset: 0x120
	private Coroutine 丘专不三东丘七丑丟; //Field offset: 0x128
	private 丆下丆七丈下万丟上 不丘上丈七丌丂上丌; //Field offset: 0x130
	private Coroutine 丑专丈丅上且丕丆丏; //Field offset: 0x138

	private static WheelV2StateView() { }

	public WheelV2StateView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_BuyPaidSpin() { }

	public void U_CloseChances() { }

	public void U_CloseHowItWorks() { }

	public void U_ShowChances() { }

	public void U_ShowHowItWorks() { }

	private void 一丈丈东丌三丈下东(TimerUI 上世业且丁丝且丆丘, 东下丏丟丕下一一下 丒丕三丗七且丑丄且, bool 七丗丌上七三业七丂) { }

	private bool 七七丞丏丞丛丒丞上(WheelProgressView 丟丏业三专丆七业丌, 丈丌三丏丂上丟东丒 丏丒万东丟一东丅上) { }

	private void 丄上丈丏丁丅丟丝丕(WheelProgressView 丟丏业三专丆七业丌, GameObject 丅一丏丑丛丟丝丅与) { }

	private void 三万下东上丂丕丞丟(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, int 丆丝三丐万丂丟七七, 万丝丑丒丘丁专丟丁 丅一丏丑丛丟丝丅与) { }

	[IteratorStateMachine(typeof(丝丐丅专专丗七丆世))]
	private IEnumerator 上丒丕丙丐丄下丂丅(WheelProgressView 丟丏业三专丆七业丌, 丈丌三丏丂上丟东丒 丏丒万东丟一东丅上) { }

	private GameObject 不丅丘业丑丝业丈世(万丝丑丒丘丁专丟丁 丅一丏丑丛丟丝丅与) { }

	private void 与丌丆三东上东丅丆(bool 七丗丌上七三业七丂) { }

	private bool 丑丐业丘丆丌丁丂丛(GameObject 丅一丏丑丛丟丝丅与) { }

	private void 丒丁万丄与丕一专丆() { }

	private bool 丒丐与丞下业丒丙三(丈丌三丏丂上丟东丒 丏丒万东丟一东丅上) { }

	internal virtual void 世丅专与且万丌丗七(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	private void 丙丏上丏上丄丟万与(与万丒丆丟丏丂丘万 丈丞上万丈丁东专丐) { }

	private static int 业世丛上丑三丌丅丆(string 与丑且丆丌丗丑丗丈) { }

	private static string 丛不丕丐丑丛丄丆三(东下丏丟丕下一一下 丒丕三丗七且丑丄且) { }

	private void 东丗上丞丞丌丘丞业() { }

	private WheelProgressView 丞东一东万专丏东丄() { }

	private string 丟丑丈一丘丁丛万丂() { }

}
