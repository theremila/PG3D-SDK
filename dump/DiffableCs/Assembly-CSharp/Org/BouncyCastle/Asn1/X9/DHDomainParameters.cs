namespace Org.BouncyCastle.Asn1.X9;

public class DHDomainParameters : Asn1Encodable
{
	private readonly DerInteger p; //Field offset: 0x10
	private readonly DerInteger g; //Field offset: 0x18
	private readonly DerInteger q; //Field offset: 0x20
	private readonly DerInteger j; //Field offset: 0x28
	private readonly DHValidationParms validationParms; //Field offset: 0x30

	public DerInteger G
	{
		 get { } //Length: 5
	}

	public DerInteger J
	{
		 get { } //Length: 5
	}

	public DerInteger P
	{
		 get { } //Length: 5
	}

	public DerInteger Q
	{
		 get { } //Length: 5
	}

	public DHValidationParms ValidationParms
	{
		 get { } //Length: 5
	}

	public DHDomainParameters(DerInteger p, DerInteger g, DerInteger q, DerInteger j, DHValidationParms validationParms) { }

	private DHDomainParameters(Asn1Sequence seq) { }

	public DerInteger get_G() { }

	public DerInteger get_J() { }

	public DerInteger get_P() { }

	public DerInteger get_Q() { }

	public DHValidationParms get_ValidationParms() { }

	public static DHDomainParameters GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public static DHDomainParameters GetInstance(object obj) { }

	private static Asn1Encodable GetNext(IEnumerator e) { }

	public virtual Asn1Object ToAsn1Object() { }

}
