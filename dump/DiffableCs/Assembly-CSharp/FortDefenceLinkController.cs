//Type is in global namespace

internal sealed class FortDefenceLinkController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 下丛丄一丗丌丟丛三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortDefenceLinkController <>4__this; //Field offset: 0x20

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
		public 下丛丄一丗丌丟丛三(int <>1__state) { }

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

	internal static FortDefenceLinkController 上业三三专丝世业世; //Field offset: 0x0
	public DamageableObject damageDoor; //Field offset: 0x50
	public DamageableObject damageChest; //Field offset: 0x58
	[SerializeField]
	private List<DamageableObject> _listTargets; //Field offset: 0x60
	[SerializeField]
	private List<TargetSettigsType> _listTargetSettings; //Field offset: 0x68
	public List<SettingsSpawnMobWave> listPointSpawn; //Field offset: 0x70
	public float timeForShowNextWaveLable; //Field offset: 0x78
	public float damageBotFromTurretsCoeff; //Field offset: 0x7C
	public FortDamageableGenerator baseGenerator; //Field offset: 0x80
	[SerializeField]
	private List<FortPortalForPlayerController> _listTeleports; //Field offset: 0x88
	public AltarePoint point; //Field offset: 0x90
	private int 东三丑丗丟丟丑丘与; //Field offset: 0x98
	public DamageableObjectTopRoundInfo damageableTopRoundInfo; //Field offset: 0xA0
	public WaveTopRoundInfo waveTopRoundInfo; //Field offset: 0xA8
	public ScoreTopRoundInfo scoreTopRoundInfo; //Field offset: 0xB0
	public PlaceTopRoundInfo placeTopRoundInfo; //Field offset: 0xB8
	public string icon_chest; //Field offset: 0xC0
	public string icon_door; //Field offset: 0xC8
	public string key_chest; //Field offset: 0xD0
	public string key_doors; //Field offset: 0xD8
	public string key_Start_Wave; //Field offset: 0xE0
	public string key_Start_Game; //Field offset: 0xE8
	public string key_Start_Next_Wave; //Field offset: 0xF0
	private List<Single> 丞世且一不万世丂丂; //Field offset: 0xF8
	private List<HitBox> 不七丟不丟丕丘丒与; //Field offset: 0x100
	[SerializeField]
	private List<BonuseWithWeight> _listBonuseWithWeight; //Field offset: 0x108
	internal Dictionary<且丂丄且丈丂丂丆丒, Single> 万丐七丆业一丅七专; //Field offset: 0x110
	public float lifeTimeBonuse; //Field offset: 0x118
	public float percentSpawnBonuse; //Field offset: 0x11C

	public FortDefenceLinkController() { }

	private void Awake() { }

	public FortPortalForPlayerController GetTeleport() { }

	[IteratorStateMachine(typeof(下丛丄一丗丌丟丛三))]
	private IEnumerator Start() { }

	private void Update() { }

	internal HitBox 丁丂丌上丝不三丆丌() { }

	private void 丏丅丅丕东丝上三丗() { }

	internal 世一世丝三丅丗东丏 丗丂业丗丑万不丘一() { }

	internal void 世丞丟世三丅上东丄(DamageableObject 上下专七丆丙丞丄与) { }

	internal List<万丙丑丞不丞与丗丝> 丟丒东丕不丝丂三丆(丝丐不丈下丂且专丑 丑丟丂丈丕丛丕丙世) { }

}
