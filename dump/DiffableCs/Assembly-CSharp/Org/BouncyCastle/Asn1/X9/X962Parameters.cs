namespace Org.BouncyCastle.Asn1.X9;

public class X962Parameters : Asn1Encodable, IAsn1Choice
{
	private readonly Asn1Object _params; //Field offset: 0x10

	public bool IsImplicitlyCA
	{
		 get { } //Length: 117
	}

	public bool IsNamedCurve
	{
		 get { } //Length: 117
	}

	public Asn1Object Parameters
	{
		 get { } //Length: 5
	}

	public X962Parameters(X9ECParameters ecParameters) { }

	public X962Parameters(DerObjectIdentifier namedCurve) { }

	public X962Parameters(Asn1Object obj) { }

	public bool get_IsImplicitlyCA() { }

	public bool get_IsNamedCurve() { }

	public Asn1Object get_Parameters() { }

	public static X962Parameters GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
