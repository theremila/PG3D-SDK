//Type is in global namespace

internal sealed class ExtractionMobsSpawnSettings : VTableHolder, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<东丄丘丐上丝丈丅丅, Int16> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal short 万丝世丁一丟丄丘世(东丄丘丐上丝丈丅丅 mob) { }

	}

	public class EMSpawnPointSettings
	{
		[SerializeField]
		internal List<AreaInfo> chaseListArea; //Field offset: 0x10
		[SerializeField]
		internal List<AreaInfo> patrolListArea; //Field offset: 0x18
		[SerializeField]
		internal Vector3 centerPoint; //Field offset: 0x20
		[SerializeField]
		internal String[] nameMobs; //Field offset: 0x30
		[SerializeField]
		internal int numMobs; //Field offset: 0x38
		[SerializeField]
		internal int spawnTime; //Field offset: 0x3C

		public EMSpawnPointSettings() { }

	}

	public class EMZoneSettings
	{
		[SerializeField]
		internal string nameZone; //Field offset: 0x10
		[SerializeField]
		internal Vector3 centerPoint; //Field offset: 0x18
		[SerializeField]
		internal List<EMSpawnPointSettings> listPointSpawnDungeonMob; //Field offset: 0x28

		public EMZoneSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丕与一丑东丐业业万
	{
		public Int16[] spawnedIds; //Field offset: 0x10

		public 丕与一丑东丐业业万() { }

		internal bool 丄丁丒丕不不丒世丈(东丄丘丐上丝丈丅丅 mob) { }

	}

	private static readonly string 一丛丂丑不丏上丅且; //Field offset: 0x0
	private const short 丌丘下世丝专丄丆一; //Field offset: 0x0
	private const string 丙三上丘不丌不丟丂; //Field offset: 0x0
	private static ExtractionMobsSpawnSettings 丛丗丝丌丒专丘丏丂; //Field offset: 0x8
	[SerializeField]
	private List<EMZoneSettings> _listSpawnZone; //Field offset: 0x30
	[SerializeField]
	private List<EMSpawnPointSettings> _bossSpawnPoint; //Field offset: 0x38
	internal ControllerChangePhotonOwnerAndActivateBotMesh 万丂丌丙丁丆且丗七; //Field offset: 0x40
	[CompilerGenerated]
	private BaseBot <东丏丛专丏丝与丅丑>k__BackingField; //Field offset: 0x48
	private bool 丝丆下丆丑丘且下丟; //Field offset: 0x50
	private List<东丄丘丐上丝丈丅丅> 丕万业业下与丅丁丘; //Field offset: 0x58
	private List<东丄丘丐上丝丈丅丅> 丏丄上丏丈七不与一; //Field offset: 0x60
	private List<东丄丘丐上丝丈丅丅> 不丟世东下丌下丈丏; //Field offset: 0x68
	private 东丄丘丐上丝丈丅丅 丛丙丟业丆上丟丅丒; //Field offset: 0x70
	private int 丁丘万七丙丗丏丟世; //Field offset: 0x78
	private bool 丕丑丂丞丗一万下丄; //Field offset: 0x7C

	internal static ExtractionMobsSpawnSettings 丑一三丏不丞上丅万
	{
		internal get { } //Length: 79
	}

	internal BaseBot 丒一丆丒三丒丅丄丁
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static ExtractionMobsSpawnSettings() { }

	internal ExtractionMobsSpawnSettings() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnMasterClientSwitched(丐下丏丘三丙上三三 丒上丑丁丞一世丛下) { }

	private void Update() { }

	private void 丁一丟丛七三丛丒丙(Hashtable 丕世上丌丆丌丑丆且) { }

	private void 丂丞下丒丐丆三丐东(int 一丅与下丂世丞与丘) { }

	[CompilerGenerated]
	private void 七丁丂世万丒丗丛与(BaseBot 丞丟丙丅下万丒丙七) { }

	private void 七下一业丟一丒丁丐(BotAiController 丗上丟丙丏且七丒万) { }

	internal static ExtractionMobsSpawnSettings 丌丗丆丌不丑丝世下() { }

	private string 与丏丞丕丌业丘丝丕(EMSpawnPointSettings 丘上世丟万且丙丝万, Random 丄且丂不上丁丛丛上) { }

	private void 且丌丙丄丌不丄不丌() { }

	[CompilerGenerated]
	internal BaseBot 世丑三丁业与丞不业() { }

	private void 世业专丒一丘一丞下() { }

	private void 业上业世丛下丅丝丌(short 世丗且丁专丕丂丌丘, string 丅丞丂丙丂三业丟与) { }

	private void 丝业丑丐丂三下丒丞() { }

	private void 丟丗丗不万丛丏丅丐(Object[] 丕世上丌丆丌丑丆且) { }

}
