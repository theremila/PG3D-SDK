namespace Org.BouncyCastle.Crypto.Paddings;

public class ZeroBytePadding : IBlockCipherPadding
{

	public override string PaddingName
	{
		 get { } //Length: 44
	}

	public ZeroBytePadding() { }

	public override int AddPadding(Byte[] input, int inOff) { }

	public override string get_PaddingName() { }

	public override void Init(SecureRandom random) { }

	public override int PadCount(Byte[] input) { }

}
