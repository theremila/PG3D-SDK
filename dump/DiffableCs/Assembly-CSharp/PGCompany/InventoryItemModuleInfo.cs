namespace PGCompany;

internal class InventoryItemModuleInfo : InventoryItemInfo
{
	private 且丑一丄丄丁丌丆丕 丕丌东丐七与丆丕专; //Field offset: 0x50
	[SerializeField]
	private PropertiesLayout propertiesLayout; //Field offset: 0x58
	[SerializeField]
	public GameObject _upgradeButton; //Field offset: 0x60
	[SerializeField]
	private CurrencyUI _upgradePriceUI; //Field offset: 0x68
	[SerializeField]
	private UISprite _propertySprite; //Field offset: 0x70
	[SerializeField]
	public GameObject _insertButtonL; //Field offset: 0x78
	[SerializeField]
	public GameObject _insertButtonR; //Field offset: 0x80

	public InventoryItemModuleInfo() { }

	public virtual void Setup(丆东丛万七一丗与七 丁与丆丞且丄七下与) { }

	protected virtual void UpdateView() { }

	public void UpgradeModule() { }

}
