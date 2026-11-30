namespace Org.BouncyCastle.Crypto.Parameters;

public class IesParameters : ICipherParameters
{
	private Byte[] derivation; //Field offset: 0x10
	private Byte[] encoding; //Field offset: 0x18
	private int macKeySize; //Field offset: 0x20

	public int MacKeySize
	{
		 get { } //Length: 4
	}

	public IesParameters(Byte[] derivation, Byte[] encoding, int macKeySize) { }

	public int get_MacKeySize() { }

	public Byte[] GetDerivationV() { }

	public Byte[] GetEncodingV() { }

}
