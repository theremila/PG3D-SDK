namespace Xsolla.Core;

public class ShippingData
{
	public string country; //Field offset: 0x10
	public string first_name; //Field offset: 0x18
	public string last_name; //Field offset: 0x20
	public string state; //Field offset: 0x28
	public string region; //Field offset: 0x30
	public string city; //Field offset: 0x38
	public string postal_code; //Field offset: 0x40
	public string address1; //Field offset: 0x48
	public string address2; //Field offset: 0x50
	public string address3; //Field offset: 0x58
	public string comment; //Field offset: 0x60
	public string phone; //Field offset: 0x68
	public string email; //Field offset: 0x70

	public ShippingData() { }

}
