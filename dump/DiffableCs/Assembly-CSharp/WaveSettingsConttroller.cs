//Type is in global namespace

internal sealed class WaveSettingsConttroller : VTableHolder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SettingsSpawnMobWave, Int32> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丆丘世丂专丂丌丌丌(SettingsSpawnMobWave x) { }

	}

	internal struct SettingsMob
	{
		public float delaySpawnMob; //Field offset: 0x0
		public int numberPoint; //Field offset: 0x4
		public string name; //Field offset: 0x8
		public 不丝丈丐丝丗丌专丏 Strength; //Field offset: 0x10
		public 丛七丘丁丕且丕丁丘 ModuleType; //Field offset: 0x14

	}

	internal class WaveSettingsMob
	{
		public int countMob; //Field offset: 0x10
		public List<SettingsMob> listMobSettings; //Field offset: 0x18

		public WaveSettingsMob() { }

	}

	public struct 丒丙世丕一专丕三丕
	{
		internal float 三丐且丒丞丙业丁丆; //Field offset: 0x0
		internal float 丂一丆丛丆丆丌丐世; //Field offset: 0x4
		internal float 丟丁世下丑且丏丂下; //Field offset: 0x8
		internal float 上丂七上丘丅丘丟三; //Field offset: 0xC

	}

	private const int 丁丆专丅七丟丑东丛; //Field offset: 0x0
	public List<Single> listTimeDelayWave; //Field offset: 0x30
	public float timeToStartGame; //Field offset: 0x38
	public int countWave; //Field offset: 0x3C
	public float damagePercent; //Field offset: 0x40
	public float healthPercent; //Field offset: 0x44
	private FortMobWavesController 丑业丆丅丑丕不丈丏; //Field offset: 0x48
	[SerializeField]
	private List<SettingsSpawnMobWave> _listPointSpawn; //Field offset: 0x50
	private List<WaveSettingsMob> 丒丂丒三丐丏丏丂世; //Field offset: 0x58
	private List<丒丙世丕一专丕三丕> 东丛丑且丗万一丘丅; //Field offset: 0x60

	internal List<WaveSettingsMob> 丙丆丞上丗丑与丂丁
	{
		internal get { } //Length: 5
	}

	public WaveSettingsConttroller() { }

	public void ConvertWaveSettings(List<专丛丑丛丂一丒上三> 丘上世丟万且丙丝万) { }

	public int GetCountMobs() { }

	public int GetCountMobsInWave(int 万一丝丞丐专丅丒丛) { }

	public int GetLastWave() { }

	public void Initialize(FortMobWavesController 万丙丗丂专七上且丝) { }

	private void OnDestroy() { }

	public void Parse(Dictionary<String, Object> 丅丅丏丆丁与丝上丕) { }

	public void SetPointSpawn(List<SettingsSpawnMobWave> 上丅丟丂丌东丛下丝) { }

	internal int 一丛丐丐丒丛丙丄丏(int 丟一丐丙丛世专丅丄, int 丆三丞下丌丙丑丞丌) { }

	internal int 丄丙与万丆丅丄一一(int 丟一丐丙丛世专丅丄) { }

	internal void 丈下一丑三丆丟上一(int 丟一丐丙丛世专丅丄, int 丆三丞下丌丙丑丞丌) { }

	internal void 下且丙上丄上丝世丝(List<丅万丐丐丆业丝丁三> 丘上世丟万且丙丝万) { }

	internal float 下业且东丈丑丟丕丐(int 丟一丐丙丛世专丅丄, int 丆三丞下丌丙丑丞丌) { }

	internal ValueTuple<Single, Int32> 不丑三丞一丛三不丕(int 丟一丐丙丛世专丅丄, int 丆三丞下丌丙丑丞丌, float 丅丆丟丐业丒丗丛丈) { }

	internal List<WaveSettingsMob> 丙丕丘不上上上丞丞() { }

	private static int 丝丛丘七丈丙下丆与(SettingsMob 丒丒丏丒丏三丅丁丝, SettingsMob 世万丈丅丙丏丘三丈) { }

	internal Nullable<丒丙世丕一专丕三丕> 丞丙一丑且下丌不丐(int 东三丑丗丟丟丑丘与) { }

}
