namespace Rilisoft;

public class GameEventItemScrollRewardGui : GameEventItemGui
{
	[SerializeField]
	private GameObject _curencyObject; //Field offset: 0x40
	[SerializeField]
	private GameObject _itemNameObject; //Field offset: 0x48
	[SerializeField]
	private UILabel _currencyCountLabel; //Field offset: 0x50
	[Header("Currency indicators")]
	[SerializeField]
	private GameObject _coinsObj; //Field offset: 0x58
	[SerializeField]
	private GameObject _gemsObj; //Field offset: 0x60
	[SerializeField]
	private GameObject _eventObj; //Field offset: 0x68
	[SerializeField]
	private GameObject _partsObj; //Field offset: 0x70
	[SerializeField]
	private GameObject _petsObj; //Field offset: 0x78
	[SerializeField]
	private GameObject _ppcObj; //Field offset: 0x80
	[SerializeField]
	private GameObject _modulesObj; //Field offset: 0x88
	[SerializeField]
	private GameObject _clanSilverObj; //Field offset: 0x90
	[SerializeField]
	public bool HideItemNameIfPossible; //Field offset: 0x98
	public bool ShowCountWithItemName; //Field offset: 0x99
	private Vector3 上丝丈丁丘丝与万丙; //Field offset: 0x9C

	public GameEventItemScrollRewardGui() { }

	public virtual void FillItem(GameEventItemData 丗不专下丒丗丞丝丄) { }

	private void OnEnable() { }

	private void 丌丐丒丈且丘丝丛丈() { }

}
