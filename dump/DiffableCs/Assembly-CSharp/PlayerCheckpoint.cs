//Type is in global namespace

public class PlayerCheckpoint : MonoBehaviour
{
	public PlayerCheckpoint back; //Field offset: 0x20
	public PlayerCheckpoint next; //Field offset: 0x28
	public bool isSavingCheckpoint; //Field offset: 0x30
	public GameObject checkPointRespawnPoint; //Field offset: 0x38
	public PlayerSpawnPoint spawnPoint; //Field offset: 0x40
	public GameObject canSaveParticle; //Field offset: 0x48
	public GameObject savedParticle; //Field offset: 0x50
	[HideInInspector]
	public bool savedInCheckpoint; //Field offset: 0x58
	public bool startPoint; //Field offset: 0x59
	public bool autoSave; //Field offset: 0x5A
	private Color 丞东丂丆丌七不丄丝; //Field offset: 0x5C
	private Color 与三世丏丘丗三丛丈; //Field offset: 0x6C
	private Color 万丒丒上丗丞下三世; //Field offset: 0x7C
	internal float 丑丏丗丙丄丏丁不且; //Field offset: 0x8C

	public PlayerCheckpoint() { }

	private void Awake() { }

	private void OnTriggerEnter(Collider 丕丈丞丝丝丞丆丌且) { }

	private void OnTriggerExit(Collider 丕丈丞丝丝丞丆丌且) { }

	public void SetCheckpointSaved(bool 丒业与三不上丐与东, bool 专丅丒七一丘上下万) { }

}
