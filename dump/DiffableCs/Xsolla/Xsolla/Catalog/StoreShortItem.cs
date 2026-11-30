namespace Xsolla.Catalog;

public class StoreShortItem
{
	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public string description; //Field offset: 0x20
	public StoreItemGroup[] groups; //Field offset: 0x28
	public StoreItemPromotion[] promotions; //Field offset: 0x30

	public StoreShortItem() { }

}
