//Type is in global namespace

internal class ObjectsToActivateByBossHealth
{
	public float HealthPercent; //Field offset: 0x10
	public List<GameObject> ObjectsToActivate; //Field offset: 0x18
	[FormerlySerializedAs("stageEffect")]
	public GameObject effectPrefab; //Field offset: 0x20

	public ObjectsToActivateByBossHealth() { }

}
