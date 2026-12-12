//Type is in global namespace

public class TurretRocketControllerScene : MonoBehaviour
{
	[SerializeField]
	private bool rotateToMoveDirection; //Field offset: 0x20
	private float 丐专与丌一丁下丆三; //Field offset: 0x24
	private Rigidbody 丘丘丗丁世丟丞下七; //Field offset: 0x28
	public float splashRadius; //Field offset: 0x30
	internal bool 丅丙三万万丏丆丞上; //Field offset: 0x34
	internal bool 一丘丂丅丆丅丕丑不; //Field offset: 0x35
	internal FortEquipObject 丁且万丌下丙丗不丒; //Field offset: 0x38
	[Header("Использовать точечное нанесение урона или по зоне")]
	public bool usePointDamage; //Field offset: 0x40
	[Header("Использовать ли эффект взрыва")]
	public bool useExplosionEffect; //Field offset: 0x41
	[SerializeField]
	private string explosionName; //Field offset: 0x48
	[HideInInspector]
	public string fortObjectName; //Field offset: 0x50
	[Header("Настройки поствзрыва")]
	public GameObject objectAfterDestroy; //Field offset: 0x58
	public float objectAfterDestroyLifetime; //Field offset: 0x60
	[Header("Настройки эффектов")]
	[HideInInspector]
	public 下业丏丗丅丁丞丁丂 typeDead; //Field offset: 0x64
	[HideInInspector]
	internal 丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅; //Field offset: 0x68
	[HideInInspector]
	public float poisonDamageMultipier; //Field offset: 0x6C
	[HideInInspector]
	public int poisonHitsCount; //Field offset: 0x70
	[HideInInspector]
	public float poisonHitsDelay; //Field offset: 0x74
	[HideInInspector]
	internal 丁不丕三丈下上丏丒 丑丂丄上丆世丌七丐; //Field offset: 0x78
	[HideInInspector]
	public float poisonAreaDamageMultipier; //Field offset: 0x7C
	[HideInInspector]
	public float poisonAreaHitsDelay; //Field offset: 0x80
	private AutoAimTurretRocket 丒一丂丞下丐专上丝; //Field offset: 0x88
	private Transform 上丅丌丘丟不一东丈; //Field offset: 0x90
	private float 丈三丙丑丏丈丏丂下; //Field offset: 0x98
	private float 丅七丏丁丒世与丅不; //Field offset: 0x9C

	private float 丛东丁业丅一东七丐
	{
		private get { } //Length: 133
	}

	public TurretRocketControllerScene() { }

	private void Awake() { }

	private void OnCollisionEnter(Collision 丞丒丅丞三丝丅丆与) { }

	internal void SetTarget(Transform 上世业且丁丝且丆丘) { }

	private void Update() { }

	private void 七丞专万丛与丅丌丕(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

	private void 丄丝丅丈与丟丏丘丘(Vector3 上丁丄东专丅丂丏下) { }

	internal void 丈万丑三丕东丞丙丙(float 丝丆丏世丆丅丐业丏) { }

	internal override bool 下丈丘丁丒丐丝丂万(Player_move_c 一丐丈世丐世丙丙一) { }

	internal void 专丂上丘与专且七丕(丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅, float 世一业丆丌丌上丈与) { }

	private float 专丌丆丟世三三不丈() { }

	internal void 丕东丈专七丂丑上丗(float 万一丏三丕业三下丙) { }

}
