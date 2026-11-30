namespace Org.BouncyCastle.Asn1.Pkcs;

public class RsassaPssParameters : Asn1Encodable
{
	public static readonly AlgorithmIdentifier DefaultHashAlgorithm; //Field offset: 0x0
	public static readonly AlgorithmIdentifier DefaultMaskGenFunction; //Field offset: 0x8
	public static readonly DerInteger DefaultSaltLength; //Field offset: 0x10
	public static readonly DerInteger DefaultTrailerField; //Field offset: 0x18
	private AlgorithmIdentifier hashAlgorithm; //Field offset: 0x10
	private AlgorithmIdentifier maskGenAlgorithm; //Field offset: 0x18
	private DerInteger saltLength; //Field offset: 0x20
	private DerInteger trailerField; //Field offset: 0x28

	public AlgorithmIdentifier HashAlgorithm
	{
		 get { } //Length: 5
	}

	public AlgorithmIdentifier MaskGenAlgorithm
	{
		 get { } //Length: 5
	}

	public DerInteger SaltLength
	{
		 get { } //Length: 5
	}

	public DerInteger TrailerField
	{
		 get { } //Length: 5
	}

	private static RsassaPssParameters() { }

	public RsassaPssParameters() { }

	public RsassaPssParameters(AlgorithmIdentifier hashAlgorithm, AlgorithmIdentifier maskGenAlgorithm, DerInteger saltLength, DerInteger trailerField) { }

	public RsassaPssParameters(Asn1Sequence seq) { }

	public AlgorithmIdentifier get_HashAlgorithm() { }

	public AlgorithmIdentifier get_MaskGenAlgorithm() { }

	public DerInteger get_SaltLength() { }

	public DerInteger get_TrailerField() { }

	public static RsassaPssParameters GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
