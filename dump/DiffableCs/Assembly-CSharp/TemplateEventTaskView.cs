//Type is in global namespace

internal sealed class TemplateEventTaskView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 一丐丌丆丐丙一与丈 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 一丐丌丆丐丙一与丈(int <>1__state) { }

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
	internal ItemFromInventoryAnimatedUI 丝三丑且万东世丒且; //Field offset: 0xE0
	internal RewardParticlesReceiver 不七丟丏且且三丏丌; //Field offset: 0xE8
	internal Settings 丘东三下丘丞东下丛; //Field offset: 0xF0
	private 丐丂丅丝东丙丘丒万 丒丙丁世丈一不世专; //Field offset: 0xF8
	internal bool 丈丘上专丙七丒丏丕; //Field offset: 0x100
	private Action<丐丂丅丝东丙丘丒万> 丅一七丄丁三上丄万; //Field offset: 0x108
	private bool 丆丞丞丐丌丞世七一; //Field offset: 0x110
	private bool 丌与下业世业丑丑三; //Field offset: 0x111
	private string 丁丑上丌下专丈一丆; //Field offset: 0x118
	private Coroutine 万专丈上七与丆丒丗; //Field offset: 0x120

	internal 丐丂丅丝东丙丘丒万 下丛与丝丈与丑丅丙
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

	private void 丁万丁丁丈不丘七专(丐丂丅丝东丙丘丒万 丒丘丙丘丏丒丕丒丐) { }

	[IteratorStateMachine(typeof(一丐丌丆丐丙一与丈))]
	private IEnumerator 丂丆丑东丂丂业专万() { }

	private void 丆丄丛丆丝丆专丅丆(RewardParticlesSource 丈万丕上东丘上不丞) { }

	private void 丈丌七三丈丞丆丑丏(RewardParticlesSource 丈万丕上东丘上不丞) { }

	private void 上丑世七七丑上丙专(RewardParticlesSource 丈万丕上东丘上不丞) { }

	internal void 丒丁万丄与丕一专丆() { }

	internal 丐丂丅丝东丙丘丒万 专下东丝东万与丏丂() { }

	private void 专丙业与业且业丁不(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆) { }

	private void 且丆丐丄丙丟丄且丟(丐丂丅丝东丙丘丒万 丒丘丙丘丏丒丕丒丐) { }

	internal void 世丅专与且万丌丗七(丐丂丅丝东丙丘丒万 丒丘丙丘丏丒丕丒丐, Action<丐丂丅丝东丙丘丒万> 下丘丗丄丈丁丐不丑 = null) { }

	private void 世丆丑丛丗丒丅丁三(丐丂丅丝东丙丘丒万 丒丘丙丘丏丒丕丒丐) { }

}
