namespace PGCompany;

public class EventBonusesController : PhotonEventBehaviour, 丌三业丗丞与丕下丅
{
	internal enum 丗专业上丛专且且下 : byte
	{
		UpdateCountInEventBonus = 0,
		UpdateBonusesInBackpack = 1,
		AddEventBonus = 3,
		AddTemplateEventBonus = 4,
		UpdateTemplateEventBonusesCollected = 5,
		InitializeTemplateEventBonusesCollected = 6,
	}

	[CompilerGenerated]
	private static EventBonusesController <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private GameObject _bonusPrefab; //Field offset: 0x30
	[CompilerGenerated]
	private Action<String, Int32, Int32> 丐三与东丂世丝业一; //Field offset: 0x38
	protected Dictionary<Int32, EventBonus> 丘上与业丆七业丌不; //Field offset: 0x40
	private Dictionary<String, Int32> 丈下东万上业丘丘万; //Field offset: 0x48

	internal event Action<String, Int32, Int32> 丐三与东丂世丝业一
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal static EventBonusesController 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public EventBonusesController() { }

	protected override void Awake() { }

	protected override void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void Start() { }

	[CompilerGenerated]
	internal void 丂丘丄丒丞三丕丟不(Action<String, Int32, Int32> 丞丟丙丅下万丒丙七) { }

	private void 丅世丝丏丛一丄业一(int 丕丐不丗世三东丄世, Vector3 上丁丄东专丅丂丏下, int 丗丟世下不不丂丄丁, double 专丕丐丂且丌丒丟丆) { }

	private void 万七丙丂业丄丄丘万() { }

	private void 万下丁与三丘三不上(int 三丄丛丛丌丂三丂丏, int 丗丟世下不不丂丄丁) { }

	internal int 万丟丑不丈上丗丛丝(string 世丏丏不一丘万下丛) { }

	[CompilerGenerated]
	internal static EventBonusesController 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	private static void 丌且丏丗且丞丐丟东(EventBonusesController 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丑丄七丌下丒丒丅三(Action<String, Int32, Int32> 丞丟丙丅下万丒丙七) { }

	private void 丗丟丕上丈东七丟专(string 世丏丏不一丘万下丛, int 丗丟世下不不丂丄丁) { }

	protected void 丕丘上丆丛丙丟一丐(EventBonus 丂丑下丌丌专东下三) { }

	internal void 世丐且不万丛万丄世() { }

}
