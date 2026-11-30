namespace Org.BouncyCastle.Crypto.Operators;

public class Asn1VerifierFactoryProvider : IVerifierFactoryProvider
{
	private readonly AsymmetricKeyParameter publicKey; //Field offset: 0x10

	public IEnumerable SignatureAlgNames
	{
		 get { } //Length: 64
	}

	public Asn1VerifierFactoryProvider(AsymmetricKeyParameter publicKey) { }

	public override IVerifierFactory CreateVerifierFactory(object algorithmDetails) { }

	public IEnumerable get_SignatureAlgNames() { }

}
