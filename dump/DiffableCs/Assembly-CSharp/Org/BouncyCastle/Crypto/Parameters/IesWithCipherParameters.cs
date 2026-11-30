namespace Org.BouncyCastle.Crypto.Parameters;

public class IesWithCipherParameters : IesParameters
{
	private int cipherKeySize; //Field offset: 0x28

	public int CipherKeySize
	{
		 get { } //Length: 4
	}

	public IesWithCipherParameters(Byte[] derivation, Byte[] encoding, int macKeySize, int cipherKeySize) { }

	public int get_CipherKeySize() { }

}
