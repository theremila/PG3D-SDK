//Type is in global namespace

internal sealed class VeteranChestBanner : GameEventOpenChestBase
{
	public class StateSpec
	{
		[SerializeField]
		internal 丝丑且丈丛三世七七 State; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> EnabledObjects; //Field offset: 0x18

		public StateSpec() { }

	}

	[CompilerGenerated]
	private sealed class 下丅东丕丟丈丁丘丒
	{
		public 丝丑且丈丛三世七七 newState; //Field offset: 0x10

		public 下丅东丕丟丈丁丘丒() { }

		internal bool 丆下丄丒万丞丘丑一(StateSpec s) { }

	}

	[CompilerGenerated]
	private sealed class 丙丐丙丝上丁丝与丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VeteranChestBanner <>4__this; //Field offset: 0x20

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
		public 丙丐丙丝上丁丝与丙(int <>1__state) { }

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

	public enum 丝丑且丈丛三世七七 : int
	{
		Unknown = 0,
		Main = 1,
		MainChestUnavailable = 2,
		Info = 3,
		NoChestsEvent = 4,
		Spin = 5,
	}

	[CompilerGenerated]
	private static bool <丂丅万丗丘丌一丈丘>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private List<StateSpec> _stateSpecs; //Field offset: 0x208
	[SerializeField]
	private GameObject _chestOpenTweener; //Field offset: 0x210
	[SerializeField]
	private float _startSpinDelay; //Field offset: 0x218
	[SerializeField]
	private GameObject _progressBarObject; //Field offset: 0x220
	[SerializeField]
	private AudioClip _mainStateActiveClip; //Field offset: 0x228
	[SerializeField]
	private AudioClip _infoStateActiveClip; //Field offset: 0x230
	private 丝丑且丈丛三世七七 丈不专丝专丈丕丅三; //Field offset: 0x238
	private Coroutine 丄业专丘丗丌万丟丝; //Field offset: 0x240

	internal static bool 丈丛丟丗七丑丏丐丘
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public VeteranChestBanner() { }

	public virtual void Back() { }

	public virtual void Hide() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_Back() { }

	public void U_Spin() { }

	public void U_ToInfoState() { }

	public void U_ToMainState() { }

	protected virtual void 一丗丛专下世业丑丐() { }

	[IteratorStateMachine(typeof(丙丐丙丝上丁丝与丙))]
	private IEnumerator 丁三丒丕世且丕丗丞() { }

	private void 丅丂不丁丁且三丕丞() { }

	private void 丅丛丘专专丟世业丕(GameEventItem 世丅丐丆丘业丂丒丂) { }

	protected virtual void 三专丝丗丄丘丑下业(bool 三丗万丅且专丑丆且) { }

	internal static void 丑丕丝丘丐丗丈丞丗(BankBannersHolder 世丆七丆丐丝丗七丁 = null, Action<BannerWindow> 丝丟丙下丗专上丘丕 = null, Action 丐业丙丐万与且丘丁 = null) { }

	[CompilerGenerated]
	internal static bool 丒三丌丌丈一丏丂不() { }

	protected virtual void 丕下丟上下三万丒丁() { }

	private void 世丄世丆丒专丝丛丅() { }

	[CompilerGenerated]
	private static void 丘丌丅丞丝上与丌丌(bool 丞丟丟上七丗不下丐) { }

	private void 丙丕丂丐丒丞丆东下(丝丑且丈丛三世七七 三丌丌丗丅万与万且) { }

	protected virtual void 东不丞东丂不丄不丕() { }

}
