//Type is in global namespace

internal class BaseExplosionObject : MonoBehaviour, 丌三业丗丞与丕下丅
{
	private const string 下丝丘下下丑丒一丑; //Field offset: 0x0
	private ExplosionObjectRespawnController 丕丏丁丆与上下业东; //Field offset: 0x20
	public float damagePercent; //Field offset: 0x28
	[Header("Common Effect settings")]
	public GameObject explosionEffect; //Field offset: 0x30
	[Header("Common Settings")]
	public GameObject explosionObject; //Field offset: 0x38
	protected bool 三丕不丄上丟丌三丕; //Field offset: 0x40
	public bool isPoisoning; //Field offset: 0x41
	public bool isSlowdown; //Field offset: 0x42
	protected PhotonView 世丄与丛丌丑且世业; //Field offset: 0x48
	public int poisonCount; //Field offset: 0x50
	public float poisonDamageMultiplier; //Field offset: 0x54
	public float poisonTime; //Field offset: 0x58
	public bool isIgnoreIgnoreDamage; //Field offset: 0x5C
	[SerializeField]
	internal 丁不丕三丈下上丏丒 poisonType; //Field offset: 0x60
	[Header("Common Damage settings")]
	public float radiusExplosion; //Field offset: 0x64
	[Header("Common Damage settings")]
	public float radiusMaxExplosion; //Field offset: 0x68
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0x6C
	public float slowdownTime; //Field offset: 0x70
	[CompilerGenerated]
	private Transform <丙丏丂丑丏且丗七且>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Collider <万丙不丟丘万丏七下>k__BackingField; //Field offset: 0x80

	internal Transform 丅世世丐三万世三三
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal Collider 丕丅丛丆不专丝丟丌
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public BaseExplosionObject() { }

	private void Awake() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void RunExplosion() { }

	private void Start() { }

	[CompilerGenerated]
	private void 一丐丄丆三丐丁不业(Collider 丞丟丙丅下万丒丙七) { }

	private void 丁万下丒且上业丐世() { }

	internal void 丁丏丑丑且与丅丆不(世一世丝三丅丗东丏 丁三丒丆不业丒丁业) { }

	private void 丂丝三丁上下丞与世() { }

	[CompilerGenerated]
	private void 丄东丅丝一三丁丘丅(Transform 丞丟丙丅下万丒丙七) { }

	private void 丅丗不且丈丝不丌丁(世一世丝三丅丗东丏 丁三丒丆不业丒丁业) { }

	internal void 丌丄世丏下且丙丞丟() { }

	[CompilerGenerated]
	internal Transform 与丕世且丞丄丝七丗() { }

	internal void 丏丏丂三丂三世丄且() { }

	internal void 丐丄世丏与业丏与与() { }

	protected override void 世丆与世丑丕下万丟() { }

	[CompilerGenerated]
	internal Collider 丛不丞丛丏丁东东不() { }

	private void 丛丗且丒业丄丒七丕() { }

	protected bool 东且专业丟下丈丕丆(Transform 丆丕丞万丁丗东且丝) { }

	private void 丞三万丁丈丄丛丕丄(Transform 上世业且丁丝且丆丘, float 丗专业且下丈丕丈丄, float 丒丟七专丐丘丕丗东, float 丝丟丈七丄丞与丅丒, 世一世丝三丅丗东丏 丁三丒丆不业丒丁业 = null) { }

}
