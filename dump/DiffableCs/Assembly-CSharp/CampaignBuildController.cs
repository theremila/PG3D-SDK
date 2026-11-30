//Type is in global namespace

public class CampaignBuildController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CampaignBuildArea, Boolean> <>9__24_1; //Field offset: 0x8
		public static Action <>9__27_0; //Field offset: 0x10
		public static Func<CampaignBuildArea, Boolean> <>9__31_0; //Field offset: 0x18
		public static Func<CampaignBuildArea, Boolean> <>9__32_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 丁一下丈一丝且丟丑(CampaignBuildArea x) { }

		internal void 三七丅专世专丁丛丄() { }

		internal bool 丏万七丂丛丒且丙丌(CampaignBuildArea x) { }

		internal bool 丛丆上且丗丒丅丕丕(CampaignBuildArea x) { }

	}

	[CompilerGenerated]
	private sealed class 丂丂与不丞丑丏七丑
	{
		public CampaignBuildArea buildArea; //Field offset: 0x10
		public BuildingUI label; //Field offset: 0x18

		public 丂丂与不丞丑丏七丑() { }

		internal void 万与丗丞丑丗万丘丈(string text) { }

	}

	[CompilerGenerated]
	private sealed class 丆丏上丑下丅世丒不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildController <>4__this; //Field offset: 0x20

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
		public 丆丏上丑下丅世丒不(int <>1__state) { }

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
	private sealed class 世丝业丕不万不丕不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildController <>4__this; //Field offset: 0x20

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
		public 世丝业丕不万不丕不(int <>1__state) { }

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

	private const string 丂丂丕丁丆丈上丘与; //Field offset: 0x0
	[SerializeField]
	private CampaignBuildSettings _campaignBuildSettings; //Field offset: 0x50
	[SerializeField]
	private CampaignBase _campaignBase; //Field offset: 0x58
	[SerializeField]
	private BossController _bossController; //Field offset: 0x60
	[SerializeField]
	private Transform _bossTargetTransform; //Field offset: 0x68
	[SerializeField]
	private float _fireRate; //Field offset: 0x70
	[SerializeField]
	private GameObject _enemyCreationZones1; //Field offset: 0x78
	[SerializeField]
	private GameObject _enemyCreationZones2; //Field offset: 0x80
	[SerializeField]
	private AudioSource _startBossAttackSound; //Field offset: 0x88
	[SerializeField]
	private BackgroundAudioSwitcher _backgroundAudioSwitcher; //Field offset: 0x90
	[SerializeField]
	private int _resourceCountToInvoke; //Field offset: 0x98
	[SerializeField]
	private List<Behaviour> _objectsToActivate; //Field offset: 0xA0
	[CompilerGenerated]
	private int <与丂三七丗丄丛丗丄>k__BackingField; //Field offset: 0xA8
	public List<CampaignBuildArea> BuildAreas; //Field offset: 0xB0
	private StringBuilder 丝丛七世下丞丏丅与; //Field offset: 0xB8
	private KeyValuePair<Int32, String> 丂丆东与丒与丛三与; //Field offset: 0xC0
	private float 丗丗丗万丒丙上丈丝; //Field offset: 0xD0
	private int 丏丒且丟世丙与丆丟; //Field offset: 0xD4
	private Coroutine 下丒且上丒丕专丛下; //Field offset: 0xD8
	private bool 丙与丌丞丘丗丌世丒; //Field offset: 0xE0

	public private int 业丄丄一丌丗丄丌丐
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private InGameGUIPart_Campaign_debug_campaign5 丟丟丐丛万丑丁丏丘
	{
		private get { } //Length: 95
	}

	public CampaignBuildController() { }

	public void DestroyNotification(string 七丗不下丒七七业丐) { }

	[CompilerGenerated]
	public int get_PlayerResourceCount() { }

	public int GetShieldCount() { }

	public int GetUncompletedTurretCount() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void OnPickup() { }

	public void SetResourceCount(int 丟业东丈丑一三丞丂) { }

	[IteratorStateMachine(typeof(世丝业丕不万不丕不))]
	private IEnumerator Start() { }

	private void Update() { }

	public void UpdateHeathView(丗丂丝丛丕七丐不上 丑丅丒丂丘万丟上业, float 丙世上丂业万丅丝丛) { }

	private void 丅丁上丗世丅下丕专(string 丞丝丒万丄上丒丅丑) { }

	[IteratorStateMachine(typeof(丆丏上丑下丅世丒不))]
	private IEnumerator 丅丏丈丒业三下丒丆() { }

	[CompilerGenerated]
	private bool 万七丏丟丘不丒丟丒() { }

	private void 丈丄丑下七三与丄丅() { }

	[CompilerGenerated]
	private void 三下世丄与丆丝丒丕(int 丞丟丟上七丗不下丐) { }

	private void 丑丗丞丙七丒丕丘且() { }

	private void 专世丄丂丒丐业下丙(CampaignBase 七丟丟三丏一丅丗丟) { }

	private void 丗上七丐万丝丞万丌(int 丞且丞丈世专丕专丝) { }

	[CompilerGenerated]
	private BuildingUI 丙一丐一下与世丗业(int 丟丝万丏丟丑丈丗业, 丗丂丝丛丕七丐不上 与世业不东丟且丌下) { }

	private void 丙丒东丌丗与业丛一(丗丂丝丛丕七丐不上 丑丅丒丂丘万丟上业, int 七丘世丙丗丑丟东丛) { }

	private string 丛且丄丅丁丝丗丅丟(int 七丒丁丗东东东丆丒) { }

	[CompilerGenerated]
	private void 丛丟丝丁丂丗丈丞丝() { }

	private InGameGUIPart_Campaign_debug_campaign5 东且丕丟丅丂丂万一() { }

}
