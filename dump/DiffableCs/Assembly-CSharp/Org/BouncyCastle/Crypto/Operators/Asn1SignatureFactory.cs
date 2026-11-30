namespace Org.BouncyCastle.Crypto.Operators;

public class Asn1SignatureFactory : ISignatureFactory
{
	private readonly AlgorithmIdentifier algID; //Field offset: 0x10
	private readonly string algorithm; //Field offset: 0x18
	private readonly AsymmetricKeyParameter privateKey; //Field offset: 0x20
	private readonly SecureRandom random; //Field offset: 0x28

	public override object AlgorithmDetails
	{
		 get { } //Length: 5
	}

	public static IEnumerable SignatureAlgNames
	{
		 get { } //Length: 64
	}

	public Asn1SignatureFactory(string algorithm, AsymmetricKeyParameter privateKey) { }

	public Asn1SignatureFactory(string algorithm, AsymmetricKeyParameter privateKey, SecureRandom random) { }

	public override IStreamCalculator CreateCalculator() { }

	public override object get_AlgorithmDetails() { }

	public static IEnumerable get_SignatureAlgNames() { }

}
