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

		internal int 丕丁世上丟丂不丁世(SettingsSpawnMobWave x) { }

	}

	internal struct SettingsMob
	{
		public float delaySpawnMob; //Field offset: 0x0
		public int numberPoint; //Field offset: 0x4
		public string name; //Field offset: 0x8
		public 丟三丗丝一七丆丐丆 Strength; //Field offset: 0x10
		public 丞三三世丗丒丈丕且 ModuleType; //Field offset: 0x14

	}

	internal class WaveSettingsMob
	{
		public int countMob; //Field offset: 0x10
		public List<SettingsMob> listMobSettings; //Field offset: 0x18

		public WaveSettingsMob() { }

	}

	public struct 丗世丛丂东丒丛丅丒
	{
		internal float 七丞丘丏丆丛丂三丟; //Field offset: 0x0
		internal float 三七丅万世下丈丒且; //Field offset: 0x4
		internal float 丞丑丐丅且丐丝东一; //Field offset: 0x8
		internal float 且丁丞业上且且丑下; //Field offset: 0xC

	}

	private const int 丞丌上丁不不丟七下; //Field offset: 0x0
	public List<Single> listTimeDelayWave; //Field offset: 0x30
	public float timeToStartGame; //Field offset: 0x38
	public int countWave; //Field offset: 0x3C
	public float damagePercent; //Field offset: 0x40
	public float healthPercent; //Field offset: 0x44
	private FortMobWavesController 丘丝丏下丌丐丅且丂; //Field offset: 0x48
	[SerializeField]
	private List<SettingsSpawnMobWave> _listPointSpawn; //Field offset: 0x50
	private List<WaveSettingsMob> 丒丒丒丙丑业丌丂业; //Field offset: 0x58
	private List<丗世丛丂东丒丛丅丒> 丑三丞丅丅丈东丁丂; //Field offset: 0x60

	internal List<WaveSettingsMob> 丝丂丛上七丒丞丁丄
	{
		internal get { } //Length: 5
	}

	public WaveSettingsConttroller() { }

	public void ConvertWaveSettings(List<丐东丘丈丁东丏丞世> 丂三上丅丛丁丂且丏) { }

	public int GetCountMobs() { }

	public int GetCountMobsInWave(int 丅一一丑丌三丐丝丛) { }

	public int GetLastWave() { }

	public void Initialize(FortMobWavesController 一丝下丟万下下丕专) { }

	private void OnDestroy() { }

	public void Parse(Dictionary<String, Object> 丄丞丂丕三丕丅东丞) { }

	public void SetPointSpawn(List<SettingsSpawnMobWave> 丟不丐三且丒且丙丕) { }

	internal int 一丘与丈丅丞丗丛丏(int 丕不一丝下丅丆丒丈) { }

	internal List<WaveSettingsMob> 万丏业业三不丄丐丂() { }

	internal void 丈丛上丛丑丘一丄丑(List<丆上丞丌世丘世三业> 丂三上丅丛丁丂且丏) { }

	private static int 三丈业东丅丙丈丂世(SettingsMob 丁丁专丆丏丐丟七丆, SettingsMob 下专不与上下丝丝下) { }

	internal ValueTuple<Single, Int32> 丌丂三丌丞丐丗丛丏(int 丕不一丝下丅丆丒丈, int 万三丛丘丘丞丏丁丏, float 丛丌且上丛丒业东丕) { }

	internal int 丗丏丕丈丘下上与丐(int 丕不一丝下丅丆丒丈, int 万三丛丘丘丞丏丁丏) { }

	internal Nullable<丗世丛丂东丒丛丅丒> 且丞丘丌丟丂世丟丕(int 丏丛七专三丕丆世一) { }

	internal void 丘丆丙丘丄丄丝且丄(int 丕不一丝下丅丆丒丈, int 万三丛丘丘丞丏丁丏) { }

	internal float 丝丟东丒东丄东丆丏(int 丕不一丝下丅丆丒丈, int 万三丛丘丘丞丏丁丏) { }

}
