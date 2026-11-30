namespace Org.BouncyCastle.Crypto.Parameters;

public abstract class ECKeyParameters : AsymmetricKeyParameter
{
	private static readonly String[] algorithms; //Field offset: 0x0
	private readonly string algorithm; //Field offset: 0x18
	private readonly ECDomainParameters parameters; //Field offset: 0x20
	private readonly DerObjectIdentifier publicKeyParamSet; //Field offset: 0x28

	public string AlgorithmName
	{
		 get { } //Length: 5
	}

	public ECDomainParameters Parameters
	{
		 get { } //Length: 5
	}

	public DerObjectIdentifier PublicKeyParamSet
	{
		 get { } //Length: 5
	}

	private static ECKeyParameters() { }

	protected ECKeyParameters(string algorithm, bool isPrivate, ECDomainParameters parameters) { }

	protected ECKeyParameters(string algorithm, bool isPrivate, DerObjectIdentifier publicKeyParamSet) { }

	internal ECKeyGenerationParameters CreateKeyGenerationParameters(SecureRandom random) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(ECKeyParameters other) { }

	public string get_AlgorithmName() { }

	public ECDomainParameters get_Parameters() { }

	public DerObjectIdentifier get_PublicKeyParamSet() { }

	public virtual int GetHashCode() { }

	internal static ECDomainParameters LookupParameters(DerObjectIdentifier publicKeyParamSet) { }

	internal static string VerifyAlgorithmName(string algorithm) { }

}
