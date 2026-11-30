namespace Org.BouncyCastle.Crypto;

public abstract class AsymmetricKeyParameter : ICipherParameters
{
	private readonly bool privateKey; //Field offset: 0x10

	public bool IsPrivate
	{
		 get { } //Length: 5
	}

	protected AsymmetricKeyParameter(bool privateKey) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(AsymmetricKeyParameter other) { }

	public bool get_IsPrivate() { }

	public virtual int GetHashCode() { }

}
