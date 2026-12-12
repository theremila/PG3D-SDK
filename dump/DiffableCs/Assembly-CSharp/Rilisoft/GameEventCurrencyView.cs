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
	private USPViewComponentTopUpMark 丐丝下丘丙七三一丛; //Field offset: 0x70
	[CompilerGenerated]
	private GameCurrencyData <专丑上丟丝丝丗丝万>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Action<GameEventCurrencyView> 丄专丏万丅丙七七且; //Field offset: 0x80

	public event Action<GameEventCurrencyView> 丄专丏万丅丙七七且
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public private GameCurrencyData 丏丟丗一丙业丛丁丈
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventCurrencyView() { }

	[CompilerGenerated]
	public void add_Click(Action<GameEventCurrencyView> 丞丟丙丅下万丒丙七) { }

	private void Awake() { }

	[CompilerGenerated]
	public GameCurrencyData get_CurrencyData() { }

	private void OnClick() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_Click(Action<GameEventCurrencyView> 丞丟丙丅下万丒丙七) { }

	public void Set(GameCurrencyData 丙丌丟丙且丙下丟丆) { }

	public void SetAsFree(int 丞丁丏且丕丕东三丐) { }

	public void SetAsFree(int 丞丁丏且丕丕东三丐, string 丗三丌丄业下丄丑不) { }

	public void SetAsFreeNoCount() { }

	public void U_Click() { }

	[CompilerGenerated]
	private void 与丐丐业丝三丂与丏(GameCurrencyData 丞丟丙丅下万丒丙七) { }

	private void 丛三世一下且丘且丏() { }

	private void 丝丂丝专丏丏丕丒丒(GameCurrencyData 丙丌丟丙且丙下丟丆) { }

}
