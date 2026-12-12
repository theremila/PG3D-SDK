//Type is in global namespace

internal sealed class VeteranChestBanner : GameEventOpenChestBase
{
	public class StateSpec
	{
		[SerializeField]
		internal 丒三业一丄世丙丙下 State; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> EnabledObjects; //Field offset: 0x18

		public StateSpec() { }

	}

	[CompilerGenerated]
	private sealed class 丏下不与与丝丄丌万
	{
		public 丒三业一丄世丙丙下 newState; //Field offset: 0x10

		public 丏下不与与丝丄丌万() { }

		internal bool 丌丕且不丒丁丁三丏(StateSpec s) { }

	}

	public enum 丒三业一丄世丙丙下 : int
	{
		Unknown = 0,
		Main = 1,
		MainChestUnavailable = 2,
		Info = 3,
		NoChestsEvent = 4,
		Spin = 5,
	}

	[CompilerGenerated]
	private sealed class 世丙丘丅不丘丈丕丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世丙丘丅不丘丈丕丛(int <>1__state) { }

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
	private static bool <业世东丄丒丐丞三丆>k__BackingField; //Field offset: 0x0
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
	private 丒三业一丄世丙丙下 业丑专丛三世丈丞丟; //Field offset: 0x238
	private Coroutine 丟丁丄丑世丈不且丏; //Field offset: 0x240

	internal static bool 下丌丅东丑丁东世与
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

	private void 七丅万丌专丙丒丕丈(GameEventItem 万丙且丕丑丛丕下下) { }

	protected virtual void 丅丑丞万丟丑丒万丌(bool 丟一三丘丛专丛丂不) { }

	private void 万丗丌丟丗七专丘不() { }

	[CompilerGenerated]
	private static void 丈丏丒丂丙不一丆下(bool 丞丟丙丅下万丒丙七) { }

	protected virtual void 三丘七丛东且丕丈世() { }

	protected virtual void 上世丟丐丈丘丛丝丝() { }

	private void 下丂丕丁丁下不专丏() { }

	private void 丌丛不丒丝丏丄丂丙(丒三业一丄世丙丙下 上丕丆世丁三世丘丙) { }

	[IteratorStateMachine(typeof(世丙丘丅不丘丈丕丛))]
	private IEnumerator 丒丒东世丟丒不丞且() { }

	[CompilerGenerated]
	internal static bool 丘丏丗与业丂丞丈丟() { }

	internal static void 丘东丙丒万丒专专丁(BankBannersHolder 下丑丆丘专丙丌与丆 = null, Action<BannerWindow> 丗丝丁下下东一七下 = null, Action 业丛丙丅丗不丕丞上 = null) { }

	protected virtual void 丝丞丄下丝且丞丙丒() { }

}
