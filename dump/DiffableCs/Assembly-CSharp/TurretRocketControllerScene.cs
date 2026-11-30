//Type is in global namespace

public class TurretRocketControllerScene : MonoBehaviour
{
	[SerializeField]
	private bool rotateToMoveDirection; //Field offset: 0x20
	private float 丐丒丑丑丒丏专丞丆; //Field offset: 0x24
	private Rigidbody 丅专丐丑世万丄丗万; //Field offset: 0x28
	public float splashRadius; //Field offset: 0x30
	internal bool 丂丗丝专丏世东丙丒; //Field offset: 0x34
	internal bool 丛丏丙下丑丅万丝三; //Field offset: 0x35
	internal FortEquipObject 丙且七丟上丆丕丑不; //Field offset: 0x38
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
	public 丞丗丄丛七丘世世丕 typeDead; //Field offset: 0x64
	[HideInInspector]
	internal 丒世丐丟丄且丝丙丛 七上下上丞东不三丛; //Field offset: 0x68
	[HideInInspector]
	public float poisonDamageMultipier; //Field offset: 0x6C
	[HideInInspector]
	public int poisonHitsCount; //Field offset: 0x70
	[HideInInspector]
	public float poisonHitsDelay; //Field offset: 0x74
	[HideInInspector]
	internal 丒世丐丟丄且丝丙丛 丒上丁丈丕下丁丕东; //Field offset: 0x78
	[HideInInspector]
	public float poisonAreaDamageMultipier; //Field offset: 0x7C
	[HideInInspector]
	public float poisonAreaHitsDelay; //Field offset: 0x80
	private AutoAimTurretRocket 一丘丌万丈世丛业万; //Field offset: 0x88
	private Transform 东丕与丏丆东万下丌; //Field offset: 0x90
	private float 丕丐丞东丈丙丛丄一; //Field offset: 0x98
	private float 业丛业专丛丐丆丂丗; //Field offset: 0x9C

	private float 丙世上丂业万丅丝丛
	{
		private get { } //Length: 133
	}

	public TurretRocketControllerScene() { }

	private void Awake() { }

	private void OnCollisionEnter(Collision 丁丛东不丁丙下丞丝) { }

	internal void SetTarget(Transform 下丑丞丛丛丏世丐丆) { }

	private void Update() { }

	internal void 一丆丙丕丕东丝东与(丒世丐丟丄且丝丙丛 七上下上丞东不三丛, float 丁丑丑丐万东丞世一) { }

	internal void 万丒七七与下不丅与(float 丁丁丘与丐丐丌丅丛) { }

	private void 丏丕东丏一丗丒与专(Vector3 三三丟丝丕丝上丕专) { }

	internal override bool 丐一丑丒丐丌世丂丑(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private float 且专丙丆丟丈丄丗丗() { }

	internal void 丛丁万丏丆丑丈丝一(float 丑丛丘丌上丑丕丘丄) { }

	private void 丛且一丒不丐且丐丌(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

}
