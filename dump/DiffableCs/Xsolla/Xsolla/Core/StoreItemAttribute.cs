namespace Xsolla.Core;

public class StoreItemAttribute
{
	internal class ValuePair
	{
		public string external_id; //Field offset: 0x10
		public string value; //Field offset: 0x18

		public ValuePair() { }

	}

	public string external_id; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public ValuePair[] values; //Field offset: 0x20

	public StoreItemAttribute() { }

}
