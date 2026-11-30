namespace Modes.PumpkinHunting;

internal sealed class MobSpawnZonesSettings : MonoBehaviour, 三上丏丆东丙下丂丐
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

	private static MobSpawnZonesSettings 丑丝丈下下下丁丗丒; //Field offset: 0x0
	[SerializeField]
	private List<MobSpawnZoneInfo> _listSpawnZones; //Field offset: 0x28
	private bool 一一丆丁一丞丗与丗; //Field offset: 0x30

	internal static MobSpawnZonesSettings 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 54
	}

	public MobSpawnZonesSettings() { }

	private void Awake() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void Start() { }

	internal static MobSpawnZonesSettings 丑下与丕一丈丅丁丛() { }

	private void 丘丙上丌下丕丙万丙() { }

	internal bool 丘丝专且下专与万丙(string 万丒丄丕七丆丏丅丑, out Vector3 丐丈丗丗丟丟三丅丌) { }

}
