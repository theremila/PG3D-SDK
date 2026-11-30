namespace Xsolla.Catalog;

public class VirtualCurrencyPackage : StoreItem
{
	internal class Content
	{
		public string sku; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string type; //Field offset: 0x20
		public string description; //Field offset: 0x28
		public string image_url; //Field offset: 0x30
		public int quantity; //Field offset: 0x38
		public InventoryOptions inventory_options; //Field offset: 0x40

		public Content() { }

	}

	public string bundle_type; //Field offset: 0x98
	public List<Content> content; //Field offset: 0xA0

	public VirtualCurrencyPackage() { }

}
