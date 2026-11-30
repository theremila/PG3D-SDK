namespace Org.BouncyCastle.Crypto.Parameters;

public class AeadParameters : ICipherParameters
{
	private readonly Byte[] associatedText; //Field offset: 0x10
	private readonly Byte[] nonce; //Field offset: 0x18
	private readonly KeyParameter key; //Field offset: 0x20
	private readonly int macSize; //Field offset: 0x28

	public override KeyParameter Key
	{
		 get { } //Length: 5
	}

	public override int MacSize
	{
		 get { } //Length: 4
	}

	public AeadParameters(KeyParameter key, int macSize, Byte[] nonce) { }

	public AeadParameters(KeyParameter key, int macSize, Byte[] nonce, Byte[] associatedText) { }

	public override KeyParameter get_Key() { }

	public override int get_MacSize() { }

	public override Byte[] GetAssociatedText() { }

	public override Byte[] GetNonce() { }

}
