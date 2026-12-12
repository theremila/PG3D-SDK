//Type is in global namespace

public sealed class PlayerDeadController : MonoBehaviour
{
	internal class DeathTypeSettingsParam
	{
		public 下业丏丗丅丁丞丁丂 deathType; //Field offset: 0x10
		public Color burnColor; //Field offset: 0x14

		public DeathTypeSettingsParam(下业丏丗丅丁丞丁丂 丐丄丈业丆七丆不丕, Color 丌丝丅丈丛丑下丕丐, bool 丟丗丈丝丛一不丟下 = true) { }

	}

	private float 丏东一丒丒丗东且世; //Field offset: 0x20
	[SerializeField]
	private float maxliveTime; //Field offset: 0x24
	public bool isInUse; //Field offset: 0x28
	private Transform 丙业丝业专丂且与一; //Field offset: 0x30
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
	private bool 一丝丘业上丌丌丗业; //Field offset: 0x92
	internal RoyaleAvatar 丞丟丙与丛丙世丗三; //Field offset: 0x98
	public DeathTypeSettingsParam[] deathTypeSettings; //Field offset: 0xA0

	public PlayerDeadController() { }

	private void Awake() { }

	public void StartShow(Vector3 丌丅与丙丈三丟不三, Vector3 丙丟丙三丁丈七丁丆, Vector3 丘丑七东东世一丞丛, Quaternion 下上丑丝丘丌且丈不, int 丘丟丗丌丄丁丕丂丒, bool 丏万不丙丕丈不丅三, Texture 三丙三与下丄丐丐下, string 一丐丅世丑丑丙丞且, RoyaleAvatar 世丁业世与丆丒万专 = null) { }

	private void Update() { }

	private void 一专丌业丄专世丒丝(Vector3 丌丅与丙丈三丟不三, Quaternion 下上丑丝丘丌且丈不, int 丘丟丗丌丄丁丕丂丒, bool 丏万不丙丕丈不丅三, Texture 三丙三与下丄丐丐下, RoyaleAvatar 世丁业世与丆丒万专 = null) { }

	private void 丅业且且上不丌专丌(Vector3 丌丅与丙丈三丟不三, Vector3 丙丟丙三丁丈七丁丆, Vector3 丘丑七东东世一丞丛, Quaternion 下上丑丝丘丌且丈不, int 丘丟丗丌丄丁丕丂丒, bool 丏万不丙丕丈不丅三, Texture 三丙三与下丄丐丐下, string 一丐丅世丑丑丙丞且, RoyaleAvatar 世丁业世与丆丒万专 = null) { }

	internal void 丛丑丙丗丅丝丞丑一(bool 丞丟丙丅下万丒丙七, int 丕与丒七万丛下丕丐 = -1) { }

	internal Vector3 东丐丘丘丙丑丆丏上() { }

	private void 丝丞丄下丝且丞丙丒() { }

}
