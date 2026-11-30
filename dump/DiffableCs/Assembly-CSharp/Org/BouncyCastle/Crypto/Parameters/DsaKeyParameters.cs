namespace Org.BouncyCastle.Crypto.Parameters;

public abstract class DsaKeyParameters : AsymmetricKeyParameter
{
	private readonly DsaParameters parameters; //Field offset: 0x18

	public DsaParameters Parameters
	{
		 get { } //Length: 5
	}

	protected DsaKeyParameters(bool isPrivate, DsaParameters parameters) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(DsaKeyParameters other) { }

	public DsaParameters get_Parameters() { }

	public virtual int GetHashCode() { }

}
