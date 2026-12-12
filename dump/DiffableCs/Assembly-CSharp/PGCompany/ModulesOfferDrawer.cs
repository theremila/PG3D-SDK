namespace PGCompany;

internal class ModulesOfferDrawer : BaseOfferPackDrawer, 丂丑且丅业丁不丅丁
{
	private Dictionary<String, String> 丟且丂丝不下丂丑丐; //Field offset: 0x150
	private ItemViewer 三万三与丄丆丄丈丝; //Field offset: 0x158
	[SerializeField]
	private UIGrid _itemGrid; //Field offset: 0x160
	[SerializeField]
	private InventoryItemView _itemViewExample; //Field offset: 0x168
	[SerializeField]
	private UILabel _moduleDescription; //Field offset: 0x170

	public virtual int 丂不丅与丒三丐业丒
	{
		 get { } //Length: 6
	}

	public ModulesOfferDrawer() { }

	public virtual int get_Id() { }

	protected virtual void OnDisable() { }

	public virtual bool Show(丈丌不丟丟万丌上世 丌丈上丈不丛丁丕一, BonusData 丄丝丁业且丙丛丈丐) { }

	public void U_ItemView(InventoryItemView 且丈丅丕丐上丅丟万) { }

	private string 丂丐下丞丞丟丝丛万() { }

	private string 丕丟丙世丈与丁丒丑() { }

}
