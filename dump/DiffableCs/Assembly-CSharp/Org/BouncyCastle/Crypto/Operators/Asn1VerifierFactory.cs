namespace Org.BouncyCastle.Crypto.Operators;

public class Asn1VerifierFactory : IVerifierFactory
{
	private readonly AlgorithmIdentifier algID; //Field offset: 0x10
	private readonly AsymmetricKeyParameter publicKey; //Field offset: 0x18

	public override object AlgorithmDetails
	{
		 get { } //Length: 5
	}

	public Asn1VerifierFactory(string algorithm, AsymmetricKeyParameter publicKey) { }

	public Asn1VerifierFactory(AlgorithmIdentifier algorithm, AsymmetricKeyParameter publicKey) { }

	public override IStreamCalculator CreateCalculator() { }

	public override object get_AlgorithmDetails() { }

}
