//Type is in global namespace

internal sealed class FortDefenceLinkController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 东丟丒七丑丌万与一 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 东丟丒七丑丌万与一(int <>1__state) { }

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

	internal static FortDefenceLinkController 下万丝丛业丁一丕丁; //Field offset: 0x0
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
	private int 丏丛七专三丕丆世一; //Field offset: 0x98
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
	private List<Single> 丞三丏丈丟七丛丗丏; //Field offset: 0xF8
	private List<HitBox> 丈丟丂丘丛丁且丟丄; //Field offset: 0x100
	[SerializeField]
	private List<BonuseWithWeight> _listBonuseWithWeight; //Field offset: 0x108
	internal Dictionary<丛丈丐万丄丝丟七上, Single> 丘丐与七且丈丑丛下; //Field offset: 0x110
	public float lifeTimeBonuse; //Field offset: 0x118
	public float percentSpawnBonuse; //Field offset: 0x11C

	public FortDefenceLinkController() { }

	private void Awake() { }

	public FortPortalForPlayerController GetTeleport() { }

	[IteratorStateMachine(typeof(东丟丒七丑丌万与一))]
	private IEnumerator Start() { }

	private void Update() { }

	internal 东与一丈丄丅丒丟丁 丁业丄丏不丛丏丛万() { }

	internal List<丌三丗世丞三丆丒丘> 丆七丏且丟丈不下丝(世丄丂三下且丁丑丞 丟丄丞下丄业业丝东) { }

	private void 下与丐丛丛丌丝丁丙() { }

	internal void 丑丄世万万上三丕丌(DamageableObject 丏专专丏丌丒丑丗业) { }

	internal HitBox 丝一专一丞丟丑业世() { }

}
