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

		internal bool 丈上丈不丕世七三业(CampaignBuildArea x) { }

		internal bool 丈丌且丗三丟丒且丗(CampaignBuildArea x) { }

		internal bool 下上七业一丟且丒七(CampaignBuildArea x) { }

		internal void 丟丒丄东上世丞丏丟() { }

	}

	[CompilerGenerated]
	private sealed class 万丙丗丕下丟丛一丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 万丙丗丕下丟丛一丝(int <>1__state) { }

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
	private sealed class 世丆丌与丈丞丏与丂 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世丆丌与丈丞丏与丂(int <>1__state) { }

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
	private sealed class 业丐丅上丂丙丁丈三
	{
		public CampaignBuildArea buildArea; //Field offset: 0x10
		public BuildingUI label; //Field offset: 0x18

		public 业丐丅上丂丙丁丈三() { }

		internal void 丒业且丂七世丐丅丒(string text) { }

	}

	private const string 专丙一丞万丑世上东; //Field offset: 0x0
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
	private int <丕丝丞不东丟世业丁>k__BackingField; //Field offset: 0xA8
	public List<CampaignBuildArea> BuildAreas; //Field offset: 0xB0
	private StringBuilder 七世丄七丄业丞丟丘; //Field offset: 0xB8
	private KeyValuePair<Int32, String> 丘丘与七丒且丛丂与; //Field offset: 0xC0
	private float 世丈丆一丁丑不丞世; //Field offset: 0xD0
	private int 世一丗丒专丑丙丂业; //Field offset: 0xD4
	private Coroutine 丕三不丟万丙不丞丄; //Field offset: 0xD8
	private bool 世三丁与丂丐万丐一; //Field offset: 0xE0

	private InGameGUIPart_Campaign_debug_campaign5 丁丏下上东丏一丕丟
	{
		private get { } //Length: 95
	}

	public private int 下不世丒丕丄丟丙丏
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public CampaignBuildController() { }

	public void DestroyNotification(string 丟东东丟丗丛丝世丐) { }

	[CompilerGenerated]
	public int get_PlayerResourceCount() { }

	public int GetShieldCount() { }

	public int GetUncompletedTurretCount() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void OnPickup() { }

	public void SetResourceCount(int 丒万专专丞丞丆丌专) { }

	[IteratorStateMachine(typeof(世丆丌与丈丞丏与丂))]
	private IEnumerator Start() { }

	private void Update() { }

	public void UpdateHeathView(上下丘业且丙丛丟丂 世万丞丌东丑丄丂丏, float 丛东丁业丅一东七丐) { }

	private void 三与丞七世下丞一与(CampaignBase 不丆七丁七丂丏丞丏) { }

	[CompilerGenerated]
	private void 下丘丏与万专丁丏专() { }

	[IteratorStateMachine(typeof(万丙丗丕下丟丛一丝))]
	private IEnumerator 丌与丞且且丄丟丈丌() { }

	[CompilerGenerated]
	private bool 丏丅丟丗丏丒丆丛丈() { }

	private void 丑丁丙丑丛丞丅丅丕(string 丁丑上丌下专丈一丆) { }

	[CompilerGenerated]
	private BuildingUI 丗一三丛丟专丄专丈(int 三丄丛丛丌丂三丂丏, 上下丘业且丙丛丟丂 一丐专三丛万丟上丁) { }

	private void 且丈丑丂丄丙丄丑丌() { }

	private void 且丝丑不丙世不丙丑(int 丟丙万丑丈丑丞丂丝) { }

	private void 丘丞丅三丌东丂上且(上下丘业且丙丛丟丂 世万丞丌东丑丄丂丏, int 丟丂丞业业下丅东不) { }

	[CompilerGenerated]
	private void 丙丅丟丂丕丞丟业与(int 丞丟丙丅下万丒丙七) { }

	private InGameGUIPart_Campaign_debug_campaign5 业丅丑丆三丑丝丈丏() { }

	private string 丝丙丛丂丐万丐丐丑(int 不丙丏下世丞上丐丟) { }

	private void 丞丄丙东世丐且丞丘() { }

}
