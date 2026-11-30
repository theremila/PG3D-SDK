namespace Xsolla.Catalog;

public class BundleItem
{
	internal class Content
	{
		public string sku; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string type; //Field offset: 0x20
		public string description; //Field offset: 0x28
		public string image_url; //Field offset: 0x30
		public int quantity; //Field offset: 0x38
		public Price price; //Field offset: 0x40
		public VirtualPrice[] virtual_prices; //Field offset: 0x48

		public Content() { }

	}

	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public StoreItemGroup[] groups; //Field offset: 0x20
	public string description; //Field offset: 0x28
	public StoreItemAttribute[] attributes; //Field offset: 0x30
	public string type; //Field offset: 0x38
	public string bundle_type; //Field offset: 0x40
	public string image_url; //Field offset: 0x48
	public bool is_free; //Field offset: 0x50
	public Price price; //Field offset: 0x58
	public Price total_content_price; //Field offset: 0x60
	public VirtualPrice[] virtual_prices; //Field offset: 0x68
	public Content[] content; //Field offset: 0x70
	public StoreItemPromotion[] promotions; //Field offset: 0x78
	public StoreItemLimits limits; //Field offset: 0x80

	public BundleItem() { }

}
