namespace Rilisoft;

public class GameEventCurrencyView : MonoBehaviour
{
	[SerializeField]
	private UILabel _count; //Field offset: 0x20
	[SerializeField]
	private UILabel _freeCount; //Field offset: 0x28
	[SerializeField]
	private GameObject _freeObject; //Field offset: 0x30
	[SerializeField]
	private UILabel _price; //Field offset: 0x38
	[SerializeField]
	private GameObject _priceObject; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite _eventCurrencyTexture; //Field offset: 0x48
	[SerializeField]
	private bool _holdEventCurrencyTexture; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _gemsTexture; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite _coinsTexture; //Field offset: 0x60
	[SerializeField]
	private InventoryItemView _extendedRewardView; //Field offset: 0x68
	private USPViewComponentTopUpMark 东且丆丕丆丄丅专丂; //Field offset: 0x70
	[CompilerGenerated]
	private GameCurrencyData <七丂业丂丝与丘万上>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Action<GameEventCurrencyView> 丏丐丆专丗丄丅丌丕; //Field offset: 0x80

	public event Action<GameEventCurrencyView> 丏丐丆专丗丄丅丌丕
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public private GameCurrencyData 丕丕丒丝丄丄三三万
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventCurrencyView() { }

	[CompilerGenerated]
	public void add_Click(Action<GameEventCurrencyView> 丞丟丟上七丗不下丐) { }

	private void Awake() { }

	[CompilerGenerated]
	public GameCurrencyData get_CurrencyData() { }

	private void OnClick() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_Click(Action<GameEventCurrencyView> 丞丟丟上七丗不下丐) { }

	public void Set(GameCurrencyData 三丘下三丕丐七东丆) { }

	public void SetAsFree(int 丕丝丒七丌丘丐丅七) { }

	public void SetAsFree(int 丕丝丒七丌丘丐丅七, string 与丞上丑一上丅且下) { }

	public void SetAsFreeNoCount() { }

	public void U_Click() { }

	private void 下丈丆丂与丗丆丒丞() { }

	[CompilerGenerated]
	private void 下业丁丒三丝七丏上(GameCurrencyData 丞丟丟上七丗不下丐) { }

	private void 丌且世丄丅丁不丈世(GameCurrencyData 三丘下三丕丐七东丆) { }

}
