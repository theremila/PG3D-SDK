namespace Org.BouncyCastle.Asn1.X9;

public class DHValidationParms : Asn1Encodable
{
	private readonly DerBitString seed; //Field offset: 0x10
	private readonly DerInteger pgenCounter; //Field offset: 0x18

	public DerInteger PgenCounter
	{
		 get { } //Length: 5
	}

	public DerBitString Seed
	{
		 get { } //Length: 5
	}

	public DHValidationParms(DerBitString seed, DerInteger pgenCounter) { }

	private DHValidationParms(Asn1Sequence seq) { }

	public DerInteger get_PgenCounter() { }

	public DerBitString get_Seed() { }

	public static DHValidationParms GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public static DHValidationParms GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
