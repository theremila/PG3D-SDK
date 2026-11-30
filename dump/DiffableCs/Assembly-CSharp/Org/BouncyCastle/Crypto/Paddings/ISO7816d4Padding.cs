namespace Org.BouncyCastle.Crypto.Paddings;

public class ISO7816d4Padding : IBlockCipherPadding
{

	public override string PaddingName
	{
		 get { } //Length: 44
	}

	public ISO7816d4Padding() { }

	public override int AddPadding(Byte[] input, int inOff) { }

	public override string get_PaddingName() { }

	public override void Init(SecureRandom random) { }

	public override int PadCount(Byte[] input) { }

}
