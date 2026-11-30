namespace Org.BouncyCastle.Crypto.Tls;

public class SupplementalDataEntry
{
	protected readonly int mDataType; //Field offset: 0x10
	protected readonly Byte[] mData; //Field offset: 0x18

	public override Byte[] Data
	{
		 get { } //Length: 5
	}

	public override int DataType
	{
		 get { } //Length: 4
	}

	public SupplementalDataEntry(int dataType, Byte[] data) { }

	public override Byte[] get_Data() { }

	public override int get_DataType() { }

}
