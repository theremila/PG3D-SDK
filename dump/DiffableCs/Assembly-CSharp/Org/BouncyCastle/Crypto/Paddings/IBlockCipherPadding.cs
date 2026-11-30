namespace Org.BouncyCastle.Crypto.Paddings;

public interface IBlockCipherPadding
{

	public string PaddingName
	{
		 get { } //Length: 0
	}

	public int AddPadding(Byte[] input, int inOff) { }

	public string get_PaddingName() { }

	public void Init(SecureRandom random) { }

	public int PadCount(Byte[] input) { }

}
