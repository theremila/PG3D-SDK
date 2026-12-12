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
	private Color 丗丕世不丞下世丌与; //Field offset: 0x5C
	private Color 丏丈七丐丑丌丅专丝; //Field offset: 0x6C
	private Color 东丅丄丅且丝世丅万; //Field offset: 0x7C
	internal float 丅不七丛丁丒丗丄丅; //Field offset: 0x8C

	public PlayerCheckpoint() { }

	private void Awake() { }

	private void OnTriggerEnter(Collider 丙丅丝一一丈丝上下) { }

	private void OnTriggerExit(Collider 丙丅丝一一丈丝上下) { }

	public void SetCheckpointSaved(bool 七丗七七丘丁丅丗一, bool 业世丟东且世丐下丗) { }

}
