//Type is in global namespace

public class ImpactReceiver : MonoBehaviour
{
	[SerializeField]
	private bool useNewSchemeConsole; //Field offset: 0x20
	[SerializeField]
	private bool useNewSchemePrefab; //Field offset: 0x21
	[Range(10, 150)]
	[SerializeField]
	internal float maxImpactMagnitude; //Field offset: 0x24
	private bool 丙丅一下丈上丏丑丛; //Field offset: 0x28
	[Range(0.2, 1)]
	[SerializeField]
	internal float impulsePerFrameMultiplier; //Field offset: 0x2C
	private CharacterController 丁丟世三丒且东丛世; //Field offset: 0x30
	private Vector3 丐东专丙丐丄丝世丏; //Field offset: 0x38
	private float 专丑丐不丕丟丕上丘; //Field offset: 0x44
	private float 丅丐丘下丛一七丐丒; //Field offset: 0x48
	private float 丙业丟不一丆丗世丝; //Field offset: 0x4C
	private Vector3 丅一丅与丗丒业丞丕; //Field offset: 0x50
	[CompilerGenerated]
	private 丝一丝丂丒丞丏丁一 <丆与一世丏丞与业万>k__BackingField; //Field offset: 0x5C
	private Transform 上专七万丂丅丑七丙; //Field offset: 0x60
	private FirstPersonControlSharp 七丈一丐丟丏业丛丕; //Field offset: 0x68
	private Vector3 三丑丆丘丛丂丙七东; //Field offset: 0x70
	private Func<WeaponSounds, Collider, Vector3, Boolean> 上专一世丟丐丈丄世; //Field offset: 0x80
	private WeaponSounds 万丛丗七丂万丘丞下; //Field offset: 0x88
	private Vector3 东丐丙丌七丄丝世丄; //Field offset: 0x90
	private HashSet<Collider> 世丁丞三丘丆三丅丗; //Field offset: 0xA0
	[CompilerGenerated]
	private Action 三丗世且丏且丌世丆; //Field offset: 0xA8
	[CompilerGenerated]
	private Action 世丞丞七丙丘下丈专; //Field offset: 0xB0
	private float 丂与三世丏丞丈丞丒; //Field offset: 0xB8
	private bool 丕专东丈丏与丂一丞; //Field offset: 0xBC
	private bool 丕丐丑丝且世东丑世; //Field offset: 0xBD

	public event Action 三丗世且丏且丌世丆
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action 世丞丞七丙丘下丈专
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal bool 丂丒丏丕丛丆丑丅下
	{
		internal get { } //Length: 450
	}

	internal 丝一丝丂丒丞丏丁一 上且七万东上丁丌丕
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private bool 丌七不丟丞丈丝世一
	{
		private get { } //Length: 126
	}

	public ImpactReceiver() { }

	[CompilerGenerated]
	public void add_OnImpactEndedAction(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OnImpactFinishedAction(Action 丞丟丙丅下万丒丙七) { }

	public void AddImpact(丝一丝丂丒丞丏丁一 且世丆丞丕丕丘不丘, Vector3 丐丒丕丟丞业丘丝七, float 丛丝丄丄丅万一不与, float 丆丙丙丗丛丈丏丏丂 = 5, float 丈世丏丞丐丘丙专专 = 0.2, WeaponSounds 丙一下丒丗万一三丐 = null, Func<WeaponSounds, Collider, Vector3, Boolean> 上三且丛东丞业丅丂 = null) { }

	private void Awake() { }

	[CompilerGenerated]
	public void remove_OnImpactEndedAction(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OnImpactFinishedAction(Action 丞丟丙丅下万丒丙七) { }

	private void Update() { }

	private void 丁业丁上丐丏丅丆上() { }

	[CompilerGenerated]
	private void 七三世丞丒丘丂且三(丝一丝丂丒丞丏丁一 丞丟丙丅下万丒丙七) { }

	internal void 七丐丂下丄丛丅丝丅() { }

	internal void 万丗丆丂丒一丂丗且() { }

	internal void 丌万丂一丁下一丝不(Vector3 不丌万丟业丕丆丂丅) { }

	private void 丑专丅三一下丛丁上() { }

	private void 丒丆丘丄不一万且东() { }

	[CompilerGenerated]
	internal 丝一丝丂丒丞丏丁一 丒万丏上业丝丄丟丁() { }

	private void 专丂丅世三与与专丒() { }

	private void 专丞专丘不一丁丏与() { }

	internal void 丕上万三不丘不丛丛() { }

	private bool 丙丕七丏丐业丘丄丌() { }

	private void 业丆东一与丒丝丕丗() { }

	internal bool 丝不丛丆丛丄丌与业() { }

}
