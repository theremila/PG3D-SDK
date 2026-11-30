//Type is in global namespace

internal sealed class FortFieldGateUtility : PGBehaviour
{
	[SerializeField]
	private TriggerOpenDungeonDoor triggerOpenDungeonDoor; //Field offset: 0x50
	[SerializeField]
	private OpenDoorAtDestroy openDoorAtDestroy; //Field offset: 0x58
	[SerializeField]
	private HealthBarDamageableObject healthBarDamageableObject; //Field offset: 0x60
	[SerializeField]
	private BotChangeDamageMaterial botChangerMaterial; //Field offset: 0x68
	[SerializeField]
	private List<BotChangeDamageMaterial> listBotChangerMaterials; //Field offset: 0x70

	public FortFieldGateUtility() { }

	private void Start() { }

}
