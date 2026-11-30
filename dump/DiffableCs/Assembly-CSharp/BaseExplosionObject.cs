//Type is in global namespace

internal class BaseExplosionObject : MonoBehaviour, 三上丏丆东丙下丂丐
{
	private const string 一丌三丏丏与下丗不; //Field offset: 0x0
	private ExplosionObjectRespawnController 下丗丘东丏丅与丑下; //Field offset: 0x20
	public float damagePercent; //Field offset: 0x28
	[Header("Common Effect settings")]
	public GameObject explosionEffect; //Field offset: 0x30
	[Header("Common Settings")]
	public GameObject explosionObject; //Field offset: 0x38
	protected bool 丛与丏且三七丁且丑; //Field offset: 0x40
	public bool isPoisoning; //Field offset: 0x41
	public bool isSlowdown; //Field offset: 0x42
	protected PhotonView 丞万下且丄与上且丙; //Field offset: 0x48
	public int poisonCount; //Field offset: 0x50
	public float poisonDamageMultiplier; //Field offset: 0x54
	public float poisonTime; //Field offset: 0x58
	public bool isIgnoreIgnoreDamage; //Field offset: 0x5C
	[SerializeField]
	internal 丒世丐丟丄且丝丙丛 poisonType; //Field offset: 0x60
	[Header("Common Damage settings")]
	public float radiusExplosion; //Field offset: 0x64
	[Header("Common Damage settings")]
	public float radiusMaxExplosion; //Field offset: 0x68
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0x6C
	public float slowdownTime; //Field offset: 0x70
	[CompilerGenerated]
	private Transform <三丈丐丒上丒丕不丅>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Collider <丑丌丑且丕丘丌七丈>k__BackingField; //Field offset: 0x80

	internal Collider 丄东丅业丘丗丞丂丟
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	internal Transform 丝丕专丆丁且丆丛万
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BaseExplosionObject() { }

	private void Awake() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void RunExplosion() { }

	private void Start() { }

	private void 丂丐丒丏世丟丒世丘(东与一丈丄丅丒丟丁 丛三丏一丙丗东且丆) { }

	[CompilerGenerated]
	private void 丈专丗不世专丙业丂(Collider 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 上丑丐丛世万丕不丛(Transform 丞丟丟上七丗不下丐) { }

	internal void 丌与丛万世不丁东丆(东与一丈丄丅丒丟丁 丛三丏一丙丗东且丆) { }

	[CompilerGenerated]
	internal Collider 丒丄与丌丅丑丙与丌() { }

	private void 丒丏万丆丝丞业丞丛() { }

	private void 丒丙丘与丗丙三且丂(Transform 下丑丞丛丛丏世丐丆, float 与丐丂不万世丌丅丌, float 丛丞丙一丌不下丄丏, float 业丐丙丛丂丕丅三丐, 东与一丈丄丅丒丟丁 丛三丏一丙丗东且丆 = null) { }

	protected bool 专东丌丁丗三丂丝上(Transform 丄下丐丆下下丗三丗) { }

	private void 专东丛东丗丛且下丁() { }

	internal void 且丅丟丅丞丌丙不丌() { }

	[CompilerGenerated]
	internal Transform 丘丐且丈丈丅上丌七() { }

	protected override void 丛丏上且丝东下丕丑() { }

	private void 丝三丞丁业丒上丏丄() { }

	internal void 丞丆丆下丄丟与丗丈() { }

	internal void 丟东丝丆业下东丌七() { }

}
