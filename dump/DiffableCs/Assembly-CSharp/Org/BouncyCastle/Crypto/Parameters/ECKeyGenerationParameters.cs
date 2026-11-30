namespace Org.BouncyCastle.Crypto.Parameters;

public class ECKeyGenerationParameters : KeyGenerationParameters
{
	private readonly ECDomainParameters domainParams; //Field offset: 0x20
	private readonly DerObjectIdentifier publicKeyParamSet; //Field offset: 0x28

	public ECDomainParameters DomainParameters
	{
		 get { } //Length: 5
	}

	public DerObjectIdentifier PublicKeyParamSet
	{
		 get { } //Length: 5
	}

	public ECKeyGenerationParameters(ECDomainParameters domainParameters, SecureRandom random) { }

	public ECKeyGenerationParameters(DerObjectIdentifier publicKeyParamSet, SecureRandom random) { }

	public ECDomainParameters get_DomainParameters() { }

	public DerObjectIdentifier get_PublicKeyParamSet() { }

}
