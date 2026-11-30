//Type is in global namespace

internal class BaseAttackTurretRocket : PGBehaviour
{
	[SerializeField]
	protected bool hasLifeTime; //Field offset: 0x50
	[SerializeField]
	private float lifetime; //Field offset: 0x54
	public float splashRadius; //Field offset: 0x58
	internal bool 丂丗丝专丏世东丙丒; //Field offset: 0x5C
	internal bool 丛丏丙下丑丅万丝三; //Field offset: 0x5D
	internal FortEquipObject 丙且七丟上丆丕丑不; //Field offset: 0x60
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
	public 丞丗丄丛七丘世世丕 typeDead; //Field offset: 0x8C
	[HideInInspector]
	internal 丒世丐丟丄且丝丙丛 七上下上丞东不三丛; //Field offset: 0x90
	[HideInInspector]
	public float poisonDamageMultipier; //Field offset: 0x94
	[HideInInspector]
	public int poisonHitsCount; //Field offset: 0x98
	[HideInInspector]
	public float poisonHitsDelay; //Field offset: 0x9C
	[HideInInspector]
	internal 丒世丐丟丄且丝丙丛 丒上丁丈丕下丁丕东; //Field offset: 0xA0
	[HideInInspector]
	public float poisonAreaDamageMultipier; //Field offset: 0xA4
	[HideInInspector]
	public float poisonAreaHitsDelay; //Field offset: 0xA8
	protected float 业丛业专丛丐丆丂丗; //Field offset: 0xAC

	protected float 不业且丝且丏丙丛丑
	{
		 get { } //Length: 133
	}

	public BaseAttackTurretRocket() { }

	private void OnCollisionEnter(Collision 丁丛东不丁丙下丞丝) { }

	private void OnTriggerEnter(Collider 东丙丘丘万七且专丗) { }

	private void Update() { }

	internal void 一丆丙丕丕东丝东与(丒世丐丟丄且丝丙丛 七上下上丞东不三丛, float 丁丑丑丐万东丞世一) { }

	protected float 丁丏丗丐业丟丄丙世() { }

	internal override void 丄丒丄三丕丅万丐世(float 丝丆七万丕丞且丂丆) { }

	internal void 万丒七七与下不丅与(float 丁丁丘与丐丐丌丅丛) { }

	private void 三下上世业丛上不丐() { }

	protected override void 不丑丘丝丙丅不丘丕(Collider 东丙丘丘万七且专丗) { }

	protected override void 丏丗丒丌业丞丕丒丆(Collision 丁丛东不丁丙下丞丝) { }

	protected override void 丏丕东丏一丗丒与专(Vector3 三三丟丝丕丝上丕专) { }

	internal override void 丐一一丞丅一东丑下(FortEquipObject 东丌丕丞业丘丐七三, bool 东丄丑丕丆下不丟不, bool 丂丗丝专丏世东丙丒, bool 丛丏丙下丑丅万丝三) { }

	internal override bool 丐一丑丒丐丌世丂丑(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	internal void 丒丗七丞且丝丑丐丐(丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, 丒世丐丟丄且丝丙丛 七上下上丞东不三丛, int 万丘丟丛丄不且丄丞, float 万下丛与丗丐东三丛, float 丒丝丐世万丛下东丝) { }

}
