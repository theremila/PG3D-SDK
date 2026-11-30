namespace PGCompany;

public class EventBonusesController : PhotonEventBehaviour, 三上丏丆东丙下丂丐
{
	internal enum 丁上且丏丕东丆丟不 : byte
	{
		UpdateCountInEventBonus = 0,
		UpdateBonusesInBackpack = 1,
		AddEventBonus = 3,
		AddTemplateEventBonus = 4,
		UpdateTemplateEventBonusesCollected = 5,
		InitializeTemplateEventBonusesCollected = 6,
	}

	[CompilerGenerated]
	private static EventBonusesController <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private GameObject _bonusPrefab; //Field offset: 0x30
	[CompilerGenerated]
	private Action<String, Int32, Int32> 丝丛丏万东三丂丙业; //Field offset: 0x38
	protected Dictionary<Int32, EventBonus> 丒丗东丁下丘七丑一; //Field offset: 0x40
	private Dictionary<String, Int32> 上丙丈上丈丛丒一三; //Field offset: 0x48

	internal event Action<String, Int32, Int32> 丝丛丏万东三丂丙业
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal static EventBonusesController 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public EventBonusesController() { }

	protected override void Awake() { }

	protected override void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void Start() { }

	private void 丆丗丌且丟与丅一丆(string 一与不丞丐下丌上丌, int 且丌丑丟丟一世不丙) { }

	private void 丈丙丂丅与丕一丐丘(int 丘且丛丈一丑一上专, Vector3 三三丟丝丕丝上丕专, int 且丌丑丟丟一世不丙, double 专丐丄丐丏不丏丘七) { }

	protected void 三一万丁丐丙丅东丘(EventBonus 丈丏丁万世与上丁丁) { }

	internal void 不不丐万丌丅且丕丏() { }

	[CompilerGenerated]
	internal static EventBonusesController 丑下与丕一丈丅丁丛() { }

	private void 丗丐一七三丞世且丌(int 丟丝万丏丟丑丈丗业, int 且丌丑丟丟一世不丙) { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(EventBonusesController 丞丟丟上七丗不下丐) { }

	internal int 丕世丐丐丛丑丈专万(string 一与不丞丐下丌上丌) { }

	[CompilerGenerated]
	internal void 丘丏世丝世业下上丘(Action<String, Int32, Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 东丒业丈世三丗东不(Action<String, Int32, Int32> 丞丟丟上七丗不下丐) { }

	private void 丟上丕与万七一丈丛() { }

}
