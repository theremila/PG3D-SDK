namespace Org.BouncyCastle.Asn1;

public abstract class DerStringBase : Asn1Object, IAsn1String
{

	protected DerStringBase() { }

	protected virtual int Asn1GetHashCode() { }

	public abstract string GetString() { }

	public virtual string ToString() { }

}
