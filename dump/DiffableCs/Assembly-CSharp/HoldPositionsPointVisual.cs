//Type is in global namespace

internal sealed class HoldPositionsPointVisual : MonoBehaviour
{
	private enum 丘丐丄丙一七且一丟 : int
	{
		NoOwner = 0,
		RedOwner = 1,
		BlueOwner = 2,
		UnderDispute = 3,
	}

	private enum 东丘丐丙万丗三丈丒 : int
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

	private const float 丁丙丆丘丛丂丕三与; //Field offset: 0x0
	private const float 上丆丗丙丐丘丅丄丈; //Field offset: 0x0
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
	private string 丁丞业丄丐下丙丑七; //Field offset: 0xC0
	private string 世万丒丂丗丐丞丆丕; //Field offset: 0xC8
	private string 丐丑丟丞丕丈丙东丆; //Field offset: 0xD0
	private string 丄丕丄丆专丐东业七; //Field offset: 0xD8
	private string 东丅万丐丌七丟丂丁; //Field offset: 0xE0
	private float 与丒丘一丌不万万丘; //Field offset: 0xE8
	private 东丘丐丙万丗三丈丒 丅丅且丈万丟丘与一; //Field offset: 0xEC
	private Renderer 万丙丕丕丟丟丁丘世; //Field offset: 0xF0
	private bool 丂丕丘丆一丏丑东七; //Field offset: 0xF8
	private int 丐丄专丑丂丌世三东; //Field offset: 0xFC
	private float 丗世丈丒丄丈丌丛丂; //Field offset: 0x100
	private float 业丒丌不与万丈下且; //Field offset: 0x104
	[SerializeField]
	private GameObject lockIcon; //Field offset: 0x108
	private float 丈丑不丆万不业丒丐; //Field offset: 0x110
	private float 丝丄上世丑专丁业丆; //Field offset: 0x114
	private float 丅不一丁专业丆丑不; //Field offset: 0x118
	public float circleAlphaAdditionalCoeff; //Field offset: 0x11C
	private string 丑且不世丒丈丏丄丕; //Field offset: 0x120
	private bool 业东丟下丘与丗丒丞; //Field offset: 0x128
	private bool 业七世且丗丒专丆丒; //Field offset: 0x129
	[SerializeField]
	private List<Renderer> interRenderers; //Field offset: 0x130
	[SerializeField]
	private List<TextMeshOutline> interOutlines; //Field offset: 0x138
	private List<Material> 丙丂东下丒三丞丙三; //Field offset: 0x140

	private bool 丂丌专三东丛丟丂丐
	{
		private get { } //Length: 23
	}

	public HoldPositionsPointVisual() { }

	private void Awake() { }

	public void SetCircleActive(bool 丈丞丗丞丞丂世丆丒) { }

	public void SetLocked(bool 丅丛丝不且丛丞丄丑) { }

	private void Start() { }

	private void Update() { }

	private void 一丒下与上与丈一专(float 丛一丑三一下丌世与) { }

	private void 七不丒丈三丆丐一下() { }

	private void 丈丂世东丌丗丗世东(Color 下三东上丆三丘丟丈) { }

	private void 丈丂世东丌丗丗世东(Color 下三东上丆三丘丟丈, Material 丒丐丘丞七丅丁丙丛) { }

	private void 丈丙丒丟丘丂丞丛不() { }

	private bool 丈丛丘丄一且丄东丑() { }

	internal void 与不丙丙丁丑东丏丏() { }

	internal void 丐丂专丘丆专业七三() { }

	internal void 丐丞丘丗丐丆丑丐丂(bool 丆丝丕丒下丑丒下专, bool 下一丐丐专丈世丟丆, bool 七丕丏东专丑丁丞一, bool 不一七万丁与丙专丗, bool 丆专丐不业七丛丄丆, bool 丞七丐丅丕丈丒丂丄 = false) { }

	internal void 丑丟世丂丟且业丂丏(float 丛一丑三一下丌世与) { }

	internal void 丒不丅上丞丟一上七(float 丛一丑三一下丌世与) { }

	internal void 且三东上丄且一三世(string 丞丟丟上七丗不下丐) { }

	internal void 且不丆丈丄不丁且丗(bool 专下丄丈上丙丑东丏, bool 万不丂专丛三专丈上, bool 不丙丛与七与丕丐东, bool 丆不丂丗东下与与丐, bool 丐与三丄丏丄丐丗丏, bool 丕下丏丒丈不一世丝, float 丌丏不丕东专一丅丅, bool 丒丛与下丕丆下丄一 = false) { }

	internal void 丕下丂不丒丄业丟丘(float 丛一丑三一下丌世与) { }

	private void 世丑且丛丞丅东丗丄(ParticleSystem 丕业不丙丄丙业丁一, float 丈丟丌丞丕丛东丛丄) { }

	private void 东丞与且七三丑七丁() { }

	internal void 丝丞与丐上且且丆一() { }

	private void 丞丕东业东丞丆一丞(丘丐丄丙一七且一丟 丅东专丏三下丐东丄) { }

	internal void 丞丛丅丞与三丝丈上(float 丞丟丟上七丗不下丐) { }

	private void 丟丂丁三一丟丌丁丙() { }

}
