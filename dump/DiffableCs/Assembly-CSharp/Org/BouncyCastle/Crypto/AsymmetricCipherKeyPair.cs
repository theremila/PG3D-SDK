namespace Org.BouncyCastle.Crypto;

public class AsymmetricCipherKeyPair
{
	private readonly AsymmetricKeyParameter publicParameter; //Field offset: 0x10
	private readonly AsymmetricKeyParameter privateParameter; //Field offset: 0x18

	public AsymmetricKeyParameter Private
	{
		 get { } //Length: 5
	}

	public AsymmetricKeyParameter Public
	{
		 get { } //Length: 5
	}

	public AsymmetricCipherKeyPair(AsymmetricKeyParameter publicParameter, AsymmetricKeyParameter privateParameter) { }

	public AsymmetricKeyParameter get_Private() { }

	public AsymmetricKeyParameter get_Public() { }

}
