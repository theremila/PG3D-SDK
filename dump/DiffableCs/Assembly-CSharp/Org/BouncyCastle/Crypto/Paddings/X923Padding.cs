namespace Org.BouncyCastle.Crypto.Paddings;

public class X923Padding : IBlockCipherPadding
{
	private SecureRandom random; //Field offset: 0x10

	public override string PaddingName
	{
		 get { } //Length: 44
	}

	public X923Padding() { }

	public override int AddPadding(Byte[] input, int inOff) { }

	public override string get_PaddingName() { }

	public override void Init(SecureRandom random) { }

	public override int PadCount(Byte[] input) { }

}
