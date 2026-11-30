namespace Org.BouncyCastle.Asn1.X9;

public abstract class X9ECParametersHolder
{
	private X9ECParameters parameters; //Field offset: 0x10

	public X9ECParameters Parameters
	{
		 get { } //Length: 185
	}

	protected X9ECParametersHolder() { }

	protected abstract X9ECParameters CreateParameters() { }

	public X9ECParameters get_Parameters() { }

}
