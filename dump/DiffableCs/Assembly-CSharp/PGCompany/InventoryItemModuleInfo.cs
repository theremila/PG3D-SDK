namespace PGCompany;

internal class InventoryItemModuleInfo : InventoryItemInfo
{
	private 丞丙丄不东丘下丕丆 丝丄丒东丕东丐丈丙; //Field offset: 0x50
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

	public virtual void Setup(丟七世丄一世一丘上 丁丝七丟丅丑丁丛丌) { }

	protected virtual void UpdateView() { }

	public void UpgradeModule() { }

}
