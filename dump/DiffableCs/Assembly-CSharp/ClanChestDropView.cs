//Type is in global namespace

public class ClanChestDropView : MonoBehaviour, 丝丆专丄丂七一丆丟, 丛丘不丐丑丆丒专下
{
	[SerializeField]
	private Camera _3dCamera; //Field offset: 0x20
	private Coroutine 业丅万万丑丌丈丐丏; //Field offset: 0x28
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x30
	private 上丈七丟与丛丘丛专 世丛上丛丙丝丛上丙; //Field offset: 0x38
	private Animator 丂下万丏丅且丐丞东; //Field offset: 0x40
	[SerializeField]
	private GameObject _chestsHolder; //Field offset: 0x48
	[SerializeField]
	private UIBasicSprite _chestTexture; //Field offset: 0x50
	[SerializeField]
	private GameEventMultyDrop _fakeDropView; //Field offset: 0x58
	private Coroutine 丈且丅丞丁丙丏不丟; //Field offset: 0x60
	private List<ClanItem> 丂丟丛与万丌丛丑东; //Field offset: 0x68
	[SerializeField]
	private UIGrid _grid; //Field offset: 0x70
	[SerializeField]
	private GameObject _gridObject; //Field offset: 0x78
	[SerializeField]
	private List<ClanItemView> _gridViews; //Field offset: 0x80
	[SerializeField]
	private AudioClip _itemShowClip; //Field offset: 0x88
	private float 丙丆业丞丑不丆丙丐; //Field offset: 0x90
	[SerializeField]
	private AudioClip _openChestClip; //Field offset: 0x98
	[SerializeField]
	private PositionHolder _posHolder; //Field offset: 0xA0
	[SerializeField]
	private ReelController _reelController; //Field offset: 0xA8
	private List<ClanItem> 上丝丙且七丙丘丅丑; //Field offset: 0xB0
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0xB8
	[Header(">>> Scroll bindings <<<")]
	[SerializeField]
	private GameObject _scrollObject; //Field offset: 0xC0
	[SerializeField]
	private ClanItemView _scrollViewPrototype; //Field offset: 0xC8
	[SerializeField]
	private UILabel[] _windowHeader; //Field offset: 0xD0
	private bool 丌丞丏丕业丏丂上上; //Field offset: 0xD8
	[CompilerGenerated]
	private Action 丕与下丏丛丛丆一丁; //Field offset: 0xE0

	public event Action 丕与下丏丛丛丆一丁
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	private UIBasicSprite 三丗丘丟三丅丝且丕
	{
		private get { } //Length: 107
	}

	public override bool 丝丈丌丞一丆下丄丑
	{
		 get { } //Length: 35
	}

	public ClanChestDropView() { }

	[CompilerGenerated]
	public void add_OnClose(Action 丞丟丙丅下万丒丙七) { }

	private void Awake() { }

	public override bool get___InterfaceEnabled() { }

	public void Hide() { }

	public override void HideWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClose(Action 丞丟丙丅下万丒丙七) { }

	public void Show(上丈七丟与丛丘丛专 丑且丁世丙下七丏丝, List<ClanItem> 丗丂下丐东下一三丅) { }

	public override void ShowWindow() { }

	public void U_HideRequest() { }

	private string 一不丗与上不丒七丗(ClanItem 万丙且丕丑丛丕下下) { }

	private UIBasicSprite 一与丈丒丈专丅丐专() { }

}
