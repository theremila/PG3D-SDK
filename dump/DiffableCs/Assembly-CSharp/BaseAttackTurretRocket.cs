//Type is in global namespace

internal class BaseAttackTurretRocket : PGBehaviour
{
	[SerializeField]
	protected bool hasLifeTime; //Field offset: 0x50
	[SerializeField]
	private float lifetime; //Field offset: 0x54
	public float splashRadius; //Field offset: 0x58
	internal bool 丅丙三万万丏丆丞上; //Field offset: 0x5C
	internal bool 一丘丂丅丆丅丕丑不; //Field offset: 0x5D
	internal FortEquipObject 丁且万丌下丙丗不丒; //Field offset: 0x60
	[Header("Использовать точечное нанесение урона или по зоне")]
	public bool usePointDamage; //Field offset: 0x68
	[Header("Использовать ли эффект взрыва")]
	public bool useExplosionEffect; //Field offset: 0x69
	[SerializeField]
	protected string explosionName; //Field offset: 0x70
	[HideInInspector]
	public string fortObjectName; //Field offset: 0x78
	[Header("Настройки поствзрыва")]
	public GameObject objectAfterDestroy; //Field offset: 0x80
	public float objectAfterDestroyLifetime; //Field offset: 0x88
	[Header("Настройки эффектов")]
	[HideInInspector]
	public 下业丏丗丅丁丞丁丂 typeDead; //Field offset: 0x8C
	[HideInInspector]
	internal 丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅; //Field offset: 0x90
	[HideInInspector]
	public float poisonDamageMultipier; //Field offset: 0x94
	[HideInInspector]
	public int poisonHitsCount; //Field offset: 0x98
	[HideInInspector]
	public float poisonHitsDelay; //Field offset: 0x9C
	[HideInInspector]
	internal 丁不丕三丈下上丏丒 丑丂丄上丆世丌七丐; //Field offset: 0xA0
	[HideInInspector]
	public float poisonAreaDamageMultipier; //Field offset: 0xA4
	[HideInInspector]
	public float poisonAreaHitsDelay; //Field offset: 0xA8
	protected float 丅七丏丁丒世与丅不; //Field offset: 0xAC

	protected float 丝不丑丆丝丕丝丄丄
	{
		 get { } //Length: 133
	}

	public BaseAttackTurretRocket() { }

	private void OnCollisionEnter(Collision 丞丒丅丞三丝丅丆与) { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	private void Update() { }

	protected override void 丄丝丅丈与丟丏丘丘(Vector3 上丁丄东专丅丂丏下) { }

	internal void 丈万丑三丕东丞丙丙(float 丝丆丏世丆丅丐业丏) { }

	internal override bool 下丈丘丁丒丐丝丂万(Player_move_c 一丐丈世丐世丙丙一) { }

	private void 不世丙丌世下丘丗丆() { }

	protected override void 不丟且三专业业丗丝(Collider 丙丁不下下丅东丄三) { }

	protected float 丒三丟东上丛丅丞丐() { }

	internal void 专丂上丘与专且七丕(丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅, float 世一业丆丌丌上丈与) { }

	internal override void 丗丅一丕且丐丘世丕(FortEquipObject 丆丅丗不丏且丛丈专, bool 丅丑三丛丐丟七三丞, bool 丅丙三万万丏丆丞上, bool 一丘丂丅丆丅丕丑不) { }

	protected override void 丗丞东世世世丏丌丞(Collision 丞丒丅丞三丝丅丆与) { }

	internal override void 世丁万丘下丐丟丞丝(float 一丑丞丘丘丗业且丕) { }

	internal void 丞七丂丐且万三丙丟(下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, 丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅, int 丐丐丂业专世丞丅丟, float 丗丙三丛东下丒丏一, float 丕丌世丏业丗丄丑丁) { }

}
