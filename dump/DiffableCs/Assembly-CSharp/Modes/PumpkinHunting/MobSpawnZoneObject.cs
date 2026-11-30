namespace Modes.PumpkinHunting;

internal sealed class MobSpawnZoneObject : MonoBehaviour
{
	[SerializeField]
	internal List<MobSpawnZoneArea> areas; //Field offset: 0x20

	public MobSpawnZoneObject() { }

}
