namespace Modes.PumpkinHunting;

internal sealed class MobSpawnZonesSettings : MonoBehaviour, 丌三业丗丞与丕下丅
{
	public class MobSpawnZoneInfo
	{
		[SerializeField]
		internal string spawnZoneName; //Field offset: 0x10
		[SerializeField]
		internal Vector3 centerPoint; //Field offset: 0x18
		[SerializeField]
		internal List<AreaInfo> spawnAreas; //Field offset: 0x28

		public MobSpawnZoneInfo() { }

	}

	private static MobSpawnZonesSettings 丛丗丝丌丒专丘丏丂; //Field offset: 0x0
	[SerializeField]
	private List<MobSpawnZoneInfo> _listSpawnZones; //Field offset: 0x28
	private bool 三不丄东东东丁丈东; //Field offset: 0x30

	internal static MobSpawnZonesSettings 丑一三丏不丞上丅万
	{
		internal get { } //Length: 54
	}

	public MobSpawnZonesSettings() { }

	private void Awake() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void Start() { }

	internal static MobSpawnZonesSettings 丌丗丆丌不丑丝世下() { }

	internal bool 与丁下丛丟丝丑东业(string 丞丄业业丂丘丝不三, out Vector3 丛丁丐丈不下丑丈丈) { }

	private void 丑丁丗丟丂丒丁业一() { }

}
