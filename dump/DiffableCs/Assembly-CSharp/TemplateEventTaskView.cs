//Type is in global namespace

internal sealed class TemplateEventTaskView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丑丆下丑丞丝丗丆丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TemplateEventTaskView <>4__this; //Field offset: 0x20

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
		public 丑丆下丑丞丝丗丆丞(int <>1__state) { }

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

	[SerializeField]
	private GameTaskView taskView; //Field offset: 0x50
	[SerializeField]
	private GameObject taskDevUI; //Field offset: 0x58
	[SerializeField]
	private RewardParticlesSource particlesSource; //Field offset: 0x60
	[SerializeField]
	private bool showUniversalRewardView; //Field offset: 0x68
	[SerializeField]
	private UISprite taskSprite; //Field offset: 0x70
	[SerializeField]
	private UILabel refreshTimer; //Field offset: 0x78
	[SerializeField]
	private GameObject taskContentHolder; //Field offset: 0x80
	[SerializeField]
	private GameObject state_Empty; //Field offset: 0x88
	[SerializeField]
	private GameObject state_LockedByProgress; //Field offset: 0x90
	[SerializeField]
	private GameObject state_LockedByPremium; //Field offset: 0x98
	[SerializeField]
	private GameObject state_LockedByPremiumAndProgress; //Field offset: 0xA0
	[SerializeField]
	private GameObject state_CanGiveReward; //Field offset: 0xA8
	[SerializeField]
	private GameObject state_Rewarded; //Field offset: 0xB0
	[SerializeField]
	private GameObject state_Cooldown; //Field offset: 0xB8
	[SerializeField]
	private List<GameObject> enableIfDefault; //Field offset: 0xC0
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0xC8
	[SerializeField]
	private TemplateEventViewComponentRefreshTasksByGroup _taskRefresher; //Field offset: 0xD0
	[SerializeField]
	private bool isLunarEvent; //Field offset: 0xD8
	internal ItemFromInventoryAnimatedUI 丐且上且上丕下上一; //Field offset: 0xE0
	internal RewardParticlesReceiver 丕且丄三且丟丙世丂; //Field offset: 0xE8
	internal Settings 七丐丕丕丁丏东丂与; //Field offset: 0xF0
	private 一七丘丄与丆三七一 丝不丌业东三且丏丕; //Field offset: 0xF8
	internal bool 且丅世丈丐一业丘丂; //Field offset: 0x100
	private Action<一七丘丄与丆三七一> 世丞东专丄丆丆丁丛; //Field offset: 0x108
	private bool 万丑丘丈丁万丐三丄; //Field offset: 0x110
	private bool 丐丟丗且东丗丙丒上; //Field offset: 0x111
	private string 丞丝丒万丄上丒丅丑; //Field offset: 0x118
	private Coroutine 丝丑丘丐丕丁丘丁万; //Field offset: 0x120

	internal 一七丘丄与丆三七一 丗丟与丞业一上万丁
	{
		internal get { } //Length: 8
	}

	public TemplateEventTaskView() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_OnClck() { }

	public void U_SetCompleteTask() { }

	public void U_Transition() { }

	[IteratorStateMachine(typeof(丑丆下丑丞丝丗丆丞))]
	private IEnumerator 丁丅丞上丘丑下丌丈() { }

	internal 一七丘丄与丆三七一 丂丅业且东丆与丑丘() { }

	private void 丅一丌丈丅丗一业丏(一七丘丄与丆三七一 一专丂丏丝丞与不丐) { }

	private void 丅丐业丒上丆东丅丅(RewardParticlesSource 丕丟丏丅且丆七丁丄) { }

	private void 丅丟丝丘丄丗不丞丟(一七丘丄与丆三七一 一专丂丏丝丞与不丐) { }

	private void 丈丟丅丘丐上下下且(RewardParticlesSource 丕丟丏丅且丆七丁丄) { }

	internal void 三丄丕丟丕三业丞丝() { }

	private void 上丗上丅业丙一丐下(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三) { }

	private void 丌丅丆丘万丈七丞三(一七丘丄与丆三七一 一专丂丏丝丞与不丐) { }

	private void 丒万丒丒东丟专丄七(RewardParticlesSource 丕丟丏丅且丆七丁丄) { }

	internal void 丙一丈丞上万丑业丝(一七丘丄与丆三七一 一专丂丏丝丞与不丐, Action<一七丘丄与丆三七一> 丂丂丁丛丆丂一丅丘 = null) { }

}
