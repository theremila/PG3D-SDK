namespace Rilisoft;

public class CraftDetailsView : MonoBehaviour
{
	[SerializeField]
	private UILabel _count; //Field offset: 0x20
	[SerializeField]
	private UILabel _countDetails; //Field offset: 0x28
	[SerializeField]
	private UILabel _itemName; //Field offset: 0x30
	[SerializeField]
	private UILabel _price; //Field offset: 0x38
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x40
	[SerializeField]
	private GameObject enoughToCraftIcon; //Field offset: 0x48
	[SerializeField]
	private GameObject enoughToPetCraftIcon; //Field offset: 0x50
	[SerializeField]
	private UILabel enoughToPetCraftLabel; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite gearIcon; //Field offset: 0x60
	[SerializeField]
	private UIBasicSprite footIcon; //Field offset: 0x68
	[CompilerGenerated]
	private GameCurrencyData <七丂业丂丝与丘万上>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <且七东专丛且丙丁丘>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Action<CraftDetailsView> 丏丐丆专丗丄丅丌丕; //Field offset: 0x80

	public event Action<CraftDetailsView> 丏丐丆专丗丄丅丌丕
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public private string 万丟不丕丅丛丗专丅
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameCurrencyData 丕丕丒丝丄丄三三万
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private UIBasicSprite 世丟东丗三丐丄三丛
	{
		private get { } //Length: 107
	}

	public CraftDetailsView() { }

	[CompilerGenerated]
	public void add_Click(Action<CraftDetailsView> 丞丟丟上七丗不下丐) { }

	private void Awake() { }

	[CompilerGenerated]
	public GameCurrencyData get_CurrencyData() { }

	[CompilerGenerated]
	public string get_ItemId() { }

	private void OnClick() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_Click(Action<CraftDetailsView> 丞丟丟上七丗不下丐) { }

	public void Set(GameCurrencyData 三丘下三丕丐七东丆, string 丟东不万上不丌丆且) { }

	public void U_Click() { }

	public void UpdateView() { }

	private UIBasicSprite 上丁丝三丗且三下上() { }

	private void 下丈丆丂与丗丆丒丞() { }

	[CompilerGenerated]
	private void 下业丁丒三丝七丏上(GameCurrencyData 丞丟丟上七丗不下丐) { }

	private void 丌且世丄丅丁不丈世(GameCurrencyData 三丘下三丕丐七东丆) { }

	[CompilerGenerated]
	private void 不不东丑上东丂世且(string 丞丟丟上七丗不下丐) { }

}
