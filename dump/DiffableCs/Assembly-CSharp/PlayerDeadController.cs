//Type is in global namespace

public sealed class PlayerDeadController : MonoBehaviour
{
	internal class DeathTypeSettingsParam
	{
		public 丞丗丄丛七丘世世丕 deathType; //Field offset: 0x10
		public Color burnColor; //Field offset: 0x14

		public DeathTypeSettingsParam(丞丗丄丛七丘世世丕 专万丁丌且丌万丟丘, Color 一东上上丐与丘丐东, bool 下与丘丗世丞丕丕丙 = true) { }

	}

	private float 丐丅一丒七丐丄丛丌; //Field offset: 0x20
	[SerializeField]
	private float maxliveTime; //Field offset: 0x24
	public bool isInUse; //Field offset: 0x28
	private Transform 上万业丄业丝万丐丈; //Field offset: 0x30
	public GameObject playerDeadGameObject; //Field offset: 0x38
	public GameObject playerDeadExplosionGameObject; //Field offset: 0x40
	public GameObject playerDeadCartoonGameObject; //Field offset: 0x48
	public GameObject playerDeadHypnoGameObject; //Field offset: 0x50
	public DeadRagdollController deadRagdoll; //Field offset: 0x58
	public DeadRagdollController deadExplosionRagdoll; //Field offset: 0x60
	public DeadRagdollController deadCartoonRagdoll; //Field offset: 0x68
	public DeadRagdollController deadHypnoRagdoll; //Field offset: 0x70
	public GameObject[] playerDeads; //Field offset: 0x78
	public DeadEnergyController deadEnergyController; //Field offset: 0x80
	public DeadExplosionController deadExplosionController; //Field offset: 0x88
	public bool isLow; //Field offset: 0x90
	public bool isImposter; //Field offset: 0x91
	private bool 丝丈万丙丞丒丁丙与; //Field offset: 0x92
	internal RoyaleAvatar 东丛万丌专丟下丘一; //Field offset: 0x98
	public DeathTypeSettingsParam[] deathTypeSettings; //Field offset: 0xA0

	public PlayerDeadController() { }

	private void Awake() { }

	public void StartShow(Vector3 丝不丗丙丏丌万丌丂, Vector3 丗业丞专丂丕丘三丆, Vector3 丕丂丕专丟与世丄丗, Quaternion 丒七丂专东丝丄丛与, int 丌东三丁丟丏丙下丙, bool 一东丙丙丛东上丝丗, Texture 丞丂丏世世丅丕丄丘, string 丄万上丆与丘且一丆, RoyaleAvatar 丗丙丟丏一丂丙七三 = null) { }

	private void Update() { }

	internal Vector3 七专丏丅丁东丞丏三() { }

	private void 不丂丅丟丗上丕丛下(Vector3 丝不丗丙丏丌万丌丂, Vector3 丗业丞专丂丕丘三丆, Vector3 丕丂丕专丟与世丄丗, Quaternion 丒七丂专东丝丄丛与, int 丌东三丁丟丏丙下丙, bool 一东丙丙丛东上丝丗, Texture 丞丂丏世世丅丕丄丘, string 丄万上丆与丘且一丆, RoyaleAvatar 丗丙丟丏一丂丙七三 = null) { }

	private void 丙上丐一丟且丂丕丁(Vector3 丝不丗丙丏丌万丌丂, Quaternion 丒七丂专东丝丄丛与, int 丌东三丁丟丏丙下丙, bool 一东丙丙丛东上丝丗, Texture 丞丂丏世世丅丕丄丘, RoyaleAvatar 丗丙丟丏一丂丙七三 = null) { }

	internal void 业丁丄丘丆丝七丂丑(bool 丞丟丟上七丗不下丐, int 一丟丙丂丂丈丁丑丙 = -1) { }

	private void 东不丞东丂不丄不丕() { }

}
