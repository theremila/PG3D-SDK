namespace Xsolla.Core;

public class PurchaseParams
{
	public string currency; //Field offset: 0x10
	public string locale; //Field offset: 0x18
	public Nullable<Int32> quantity; //Field offset: 0x20
	public string external_id; //Field offset: 0x28
	public Dictionary<String, Object> custom_parameters; //Field offset: 0x30
	public ShippingData shipping_data; //Field offset: 0x38
	public Dictionary<String, Object> shipping_method; //Field offset: 0x40

	public PurchaseParams() { }

}
