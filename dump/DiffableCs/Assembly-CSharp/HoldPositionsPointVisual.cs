//Type is in global namespace

internal sealed class HoldPositionsPointVisual : MonoBehaviour
{
	private enum 万万万且丆丙丌丆丙 : int
	{
		NoOwner = 0,
		RedOwner = 1,
		BlueOwner = 2,
		UnderDispute = 3,
	}

	private enum 三丁三不丝业上丅且 : int
	{
		NoOwner = 0,
		RedOwner = 1,
		BlueOwner = 2,
		RedCapture = 3,
		BlueCapture = 4,
		RolloutCapture = 5,
		RedOwnerEmptySpot = 6,
		BlueOwnerEmptySpot = 7,
	}

	private const float 七丝丕丏丒且丏丘丈; //Field offset: 0x0
	private const float 丆丒丂上丌万丟丗丗; //Field offset: 0x0
	[SerializeField]
	private ParticleSystem GlowColumn; //Field offset: 0x20
	[SerializeField]
	private ParticleSystem OutterCircle; //Field offset: 0x28
	[SerializeField]
	private ParticleSystem InnerCircle; //Field offset: 0x30
	[SerializeField]
	private bool YellowIdleLighting; //Field offset: 0x38
	[Header("Glow materials")]
	[SerializeField]
	private Material BlueGlowMaterial; //Field offset: 0x40
	[SerializeField]
	private Material RedGlowMaterial; //Field offset: 0x48
	[SerializeField]
	private Material WhiteGlowMaterial; //Field offset: 0x50
	[SerializeField]
	private Material YellowGlowMaterial; //Field offset: 0x58
	[Header("indication circle")]
	[SerializeField]
	private TextMeshBounds NameText; //Field offset: 0x60
	[SerializeField]
	private TextMesh NameTextOutline; //Field offset: 0x68
	[SerializeField]
	private GameObject RedCircle; //Field offset: 0x70
	[SerializeField]
	private GameObject BlueCircle; //Field offset: 0x78
	[SerializeField]
	private GameObject GrayCircle; //Field offset: 0x80
	[SerializeField]
	private GameObject RedBlueCircle; //Field offset: 0x88
	[SerializeField]
	private GameObject CircleObject; //Field offset: 0x90
	[Header("progress indicators")]
	[SerializeField]
	private ParticleSystem redProgressBar; //Field offset: 0x98
	[SerializeField]
	private ParticleSystem blueProgressBar; //Field offset: 0xA0
	[Header("distance indicators")]
	[SerializeField]
	private GameObject[] distanceObjects; //Field offset: 0xA8
	[SerializeField]
	private TextMesh distanceLabel; //Field offset: 0xB0
	[Header("condition indicators")]
	[SerializeField]
	private TextMesh conditionLabel; //Field offset: 0xB8
	private string 丏不丘丒下丛上丈丟; //Field offset: 0xC0
	private string 丑丘东丒东丐与丒一; //Field offset: 0xC8
	private string 一下丒丅不丞丞丙丌; //Field offset: 0xD0
	private string 与丝上丅丟丌丞一丙; //Field offset: 0xD8
	private string 丙丐丟下丐丗丞万丞; //Field offset: 0xE0
	private float 丏一丒上丛丝丏三丌; //Field offset: 0xE8
	private 三丁三不丝业上丅且 丌丄专丅丟丄万丕丁; //Field offset: 0xEC
	private Renderer 丑三七丒丙专世丑丘; //Field offset: 0xF0
	private bool 世万丂三丕万万丙丏; //Field offset: 0xF8
	private int 与丗丟丑七世丄丟丅; //Field offset: 0xFC
	private float 与丆丘丌业丝业且丝; //Field offset: 0x100
	private float 丌一与与丞丒三专丛; //Field offset: 0x104
	[SerializeField]
	private GameObject lockIcon; //Field offset: 0x108
	private float 丅三丒丐且丁专丙丏; //Field offset: 0x110
	private float 丆丅丗上不丐东东丄; //Field offset: 0x114
	private float 丟丏下专不丛下丟丅; //Field offset: 0x118
	public float circleAlphaAdditionalCoeff; //Field offset: 0x11C
	private string 下丟世万世一丞业丐; //Field offset: 0x120
	private bool 丘且且不一且专丐一; //Field offset: 0x128
	private bool 三世丑东业专丆东不; //Field offset: 0x129
	[SerializeField]
	private List<Renderer> interRenderers; //Field offset: 0x130
	[SerializeField]
	private List<TextMeshOutline> interOutlines; //Field offset: 0x138
	private List<Material> 业且世丘丅丏下丏丛; //Field offset: 0x140

	private bool 丙丐丑世七一丗上下
	{
		private get { } //Length: 23
	}

	public HoldPositionsPointVisual() { }

	private void Awake() { }

	public void SetCircleActive(bool 丛丟丆丅丆丞丟丗丁) { }

	public void SetLocked(bool 且专丂与下丑丆丅专) { }

	private void Start() { }

	private void Update() { }

	private void 丁丙丗上丏丝丐不且(ParticleSystem 丙丑丐不万丞不万丛, float 丈丞上万丈丁东专丐) { }

	internal void 七丘丈丏丑丕丕丏丝(float 专丈且七世丐不三丕) { }

	private bool 丄世下不丆丙丟丟丈() { }

	internal void 丄丟专业上丙七丄丕(bool 专丗万丄丝世世与丞, bool 丗七三东丆丞丒世下, bool 万业丘丂丝丞与丆七, bool 丆业丁丑丙上丑丑东, bool 丙丗下东丙专万七丙, bool 且丘丝丘丅七丙万丒, float 不业丘丑丝且丆丅丛, bool 丄七上丘东一丕丆上 = false) { }

	internal void 丄丟丘丘丛专丟万世() { }

	private void 上丌丑上七丞丕世丗() { }

	internal void 与丒丞丄丕且丅丝丕(float 专丈且七世丐不三丕) { }

	internal void 丏世丆丂专丘上且丟() { }

	private void 丑丂下一丈三专丝丑(万万万且丆丙丌丆丙 丞丐丅万丌不丝丝丈) { }

	internal void 丑丐丞丐丆丆与丙三() { }

	private void 丒不世丙专丑专专不() { }

	private void 专丏东上丗业万丏丗() { }

	internal void 且丅丁丘丅与丘丐丗(float 专丈且七世丐不三丕) { }

	internal void 世丆七丝丂七丞三业(string 丞丟丙丅下万丒丙七) { }

	private void 丘丌丈万不下三丆丝() { }

	private void 丙七专丏上东世万丕(float 专丈且七世丐不三丕) { }

	internal void 东丂丁丏丒丒不丂丗(float 丞丟丙丅下万丒丙七) { }

	private void 东丐七世丅七丅万万(Color 丘东专丑七丗丌业世) { }

	private void 东丐七世丅七丅万万(Color 丘东专丑七丗丌业世, Material 丑业三丛丞丝丑丈三) { }

	internal void 丟七丌丌丕丗丌丗上(bool 七业一下丘东三丑万, bool 一丂丐丐三东业下东, bool 丏丝万丐丘丅丛丘丞, bool 丘丑丈下丑业东丙上, bool 丌丛丗丈三丛丐丛东, bool 丒丒丅丂专丌一三下 = false) { }

}
