namespace Org.BouncyCastle.Crypto.Parameters;

public abstract class Gost3410KeyParameters : AsymmetricKeyParameter
{
	private readonly Gost3410Parameters parameters; //Field offset: 0x18
	private readonly DerObjectIdentifier publicKeyParamSet; //Field offset: 0x20

	public Gost3410Parameters Parameters
	{
		 get { } //Length: 5
	}

	public DerObjectIdentifier PublicKeyParamSet
	{
		 get { } //Length: 5
	}

	protected Gost3410KeyParameters(bool isPrivate, Gost3410Parameters parameters) { }

	protected Gost3410KeyParameters(bool isPrivate, DerObjectIdentifier publicKeyParamSet) { }

	public Gost3410Parameters get_Parameters() { }

	public DerObjectIdentifier get_PublicKeyParamSet() { }

	private static Gost3410Parameters LookupParameters(DerObjectIdentifier publicKeyParamSet) { }

}
